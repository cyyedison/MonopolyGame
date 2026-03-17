using System.Collections;
using UnityEngine;
using Monopoly.Events;

namespace Monopoly
{
    /// <summary>
    /// Moves a 3D humanoid token along the board squares with a walking animation.
    /// Attach this to the root GameObject of each player's character model.
    /// The model should have an Animator with an "IsWalking" bool and
    /// a "Walk" / "Idle" animation state.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class TokenMovementController : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private float moveSpeed       = 3.0f;
        [SerializeField] private float stepPause       = 0.15f;
        [SerializeField] private float hoverHeight     = 0.05f;
        [SerializeField] private float rotationSpeed   = 720f;

        [Header("Animator Parameters")]
        [SerializeField] private string isWalkingParam = "IsWalking";
        [SerializeField] private string isRunningParam = "IsRunning";
        [SerializeField] private string idleTrigger    = "Idle";

        private Animator    _animator;
        private BoardManager _board;
        private bool         _isMoving;

        public int  CurrentSquare { get; private set; }
        public bool IsMoving      => _isMoving;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public void Initialise(BoardManager board, int startSquare = 0)
        {
            _board        = board;
            CurrentSquare = startSquare;
            var t = _board.GetSquareTransform(startSquare);
            if (t != null) transform.position = GetStandPosition(t);
        }

        // ─── Public API ───────────────────────────────────────────────────────

        /// <summary>Move token from its current square to targetSquare, stepping through each square.</summary>
        public void MoveTo(int targetSquare, bool passedGo, System.Action onComplete)
        {
            if (_isMoving) return;
            StartCoroutine(MoveCoroutine(targetSquare, passedGo, onComplete));
        }

        /// <summary>Instantly teleport without animation — used for GoToJail, card moves.</summary>
        public void TeleportTo(int targetSquare)
        {
            CurrentSquare = targetSquare;
            var t = _board.GetSquareTransform(targetSquare);
            if (t != null) transform.position = GetStandPosition(t);
            FaceTowardBoard();
        }

        // ─── Coroutine ────────────────────────────────────────────────────────

        private IEnumerator MoveCoroutine(int targetSquare, bool passedGo, System.Action onComplete)
        {
            _isMoving = true;
            SetWalking(true);

            int[] path = _board.GetMovePath(CurrentSquare, CalculateSteps(CurrentSquare, targetSquare));

            foreach (int sq in path)
            {
                Transform dest   = _board.GetSquareTransform(sq);
                if (dest == null) { yield return new WaitForSeconds(stepPause); continue; }

                Vector3 targetPos = GetStandPosition(dest);
                yield return StartCoroutine(WalkToPosition(targetPos, dest));

                CurrentSquare = sq;

                // Brief pause at each intermediate square
                if (sq != targetSquare)
                    yield return new WaitForSeconds(stepPause);
            }

            SetWalking(false);
            _isMoving = false;

            FaceTowardBoard();
            onComplete?.Invoke();
        }

        private IEnumerator WalkToPosition(Vector3 targetPos, Transform squareTransform)
        {
            Vector3 startPos = transform.position;
            float   distance = Vector3.Distance(startPos, targetPos);
            float   duration = distance / moveSpeed;
            float   elapsed  = 0f;

            // Face movement direction
            Vector3 dir = (targetPos - startPos);
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir.normalized);
                transform.rotation = targetRot;
            }

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                // Arc hop to simulate step
                float arc = Mathf.Sin(t * Mathf.PI) * hoverHeight;
                transform.position = Vector3.Lerp(startPos, targetPos, t) + Vector3.up * arc;

                // Smooth rotation toward target
                if (dir.sqrMagnitude > 0.001f)
                {
                    Quaternion tRot = Quaternion.LookRotation(dir.normalized);
                    transform.rotation = Quaternion.RotateTowards(
                        transform.rotation, tRot, rotationSpeed * Time.deltaTime);
                }

                yield return null;
            }

            transform.position = targetPos;
        }

        // ─── Helpers ──────────────────────────────────────────────────────────

        private Vector3 GetStandPosition(Transform squareTransform)
        {
            // Slightly above the square surface
            return squareTransform.position + Vector3.up * 0.01f;
        }

        private void FaceTowardBoard()
        {
            // Rotate token to face the center of the board
            Vector3 toBoardCenter = (Vector3.zero - transform.position);
            toBoardCenter.y = 0;
            if (toBoardCenter.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(toBoardCenter.normalized);
        }

        private void SetWalking(bool walking)
        {
            if (_animator == null) return;
            _animator.SetBool(isWalkingParam, walking);
        }

        private int CalculateSteps(int from, int to)
        {
            if (to >= from) return to - from;
            return MonopolyConstants.BOARD_SIZE - from + to;
        }
    }
}
