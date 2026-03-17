using System.Collections;
using UnityEngine;

namespace Monopoly
{
    /// <summary>
    /// Follows the active player's token around the board.
    /// Uses a smooth arc-follow camera that keeps the active token and board center in frame.
    /// Compatible with Cinemachine or standalone.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform boardCenter;
        [SerializeField] private float     followHeight     = 6f;
        [SerializeField] private float     followDistance   = 5f;
        [SerializeField] private float     followSpeed      = 3f;
        [SerializeField] private float     lookAtLerpSpeed  = 4f;

        [Header("Overview")]
        [SerializeField] private float overviewHeight   = 14f;
        [SerializeField] private float overviewTiltAngle = 55f;

        [Header("Cinematic")]
        [SerializeField] private float cinematicFOV     = 50f;
        [SerializeField] private float defaultFOV       = 60f;

        private Camera    _cam;
        private Transform _target;
        private bool      _following;
        private Vector3   _desiredPos;
        private Quaternion _desiredRot;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            if (_cam == null) _cam = Camera.main;
        }

        private void LateUpdate()
        {
            if (!_following || _target == null) return;

            Vector3 targetPos   = _target.position;
            Vector3 boardPos    = boardCenter != null ? boardCenter.position : Vector3.zero;

            // Position camera behind and above the token, angled toward board
            Vector3 dirFromBoard = (targetPos - boardPos).normalized;
            _desiredPos = targetPos + dirFromBoard * followDistance + Vector3.up * followHeight;

            // Look at midpoint between token and board center
            Vector3 lookTarget = Vector3.Lerp(targetPos, boardPos, 0.4f);
            _desiredRot = Quaternion.LookRotation((lookTarget - _desiredPos).normalized);

            transform.position = Vector3.Lerp(transform.position, _desiredPos,
                Time.deltaTime * followSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, _desiredRot,
                Time.deltaTime * lookAtLerpSpeed);
        }

        // ─── Public API ───────────────────────────────────────────────────────

        public void SetFollowTarget(Transform target)
        {
            _target    = target;
            _following = target != null;
        }

        public void ShowOverview()
        {
            _following = false;
            StartCoroutine(MoveToOverview());
        }

        public void FocusOnSquare(int squareIndex, BoardManager board, float duration = 2f)
        {
            Transform sq = board.GetSquareTransform(squareIndex);
            if (sq == null) return;
            StartCoroutine(CinematicFocus(sq.position, duration));
        }

        // ─── Coroutines ───────────────────────────────────────────────────────

        private IEnumerator MoveToOverview()
        {
            Vector3   targetPos = (boardCenter != null ? boardCenter.position : Vector3.zero)
                                  + Vector3.up * overviewHeight;
            Quaternion targetRot = Quaternion.Euler(overviewTiltAngle, 0, 0);

            float elapsed = 0f;
            float duration = 1.5f;
            Vector3   startPos = transform.position;
            Quaternion startRot = transform.rotation;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0, 1, elapsed / duration);
                transform.position = Vector3.Lerp(startPos, targetPos, t);
                transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }
        }

        private IEnumerator CinematicFocus(Vector3 targetWorldPos, float duration)
        {
            bool wasFollowing = _following;
            _following = false;

            Vector3 focusPos = targetWorldPos + Vector3.up * 3f + Vector3.back * 2f;
            Quaternion focusRot = Quaternion.LookRotation((targetWorldPos - focusPos).normalized);

            Vector3   startPos = transform.position;
            Quaternion startRot = transform.rotation;
            float elapsed = 0f;

            if (_cam != null) _cam.fieldOfView = cinematicFOV;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0, 1, Mathf.Clamp01(elapsed / (duration * 0.4f)));
                transform.position = Vector3.Lerp(startPos, focusPos, t);
                transform.rotation = Quaternion.Slerp(startRot, focusRot, t);
                yield return null;
            }

            yield return new WaitForSeconds(0.5f);

            if (_cam != null) _cam.fieldOfView = defaultFOV;

            if (wasFollowing) _following = true;
        }
    }
}
