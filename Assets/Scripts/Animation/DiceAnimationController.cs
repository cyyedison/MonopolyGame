using System.Collections;
using UnityEngine;

namespace Monopoly
{
    /// <summary>
    /// Spins 3D dice meshes and snaps to the correct face when done.
    /// Each die is a cube with face-specific normals/textures.
    /// If you prefer a simpler approach, set useSimpleAnimation=true for a UI-only spin.
    /// </summary>
    public class DiceAnimationController : MonoBehaviour
    {
        [Header("3D Dice")]
        [SerializeField] private Transform die1Transform;
        [SerializeField] private Transform die2Transform;
        [SerializeField] private bool      useSimpleAnimation = false;

        [Header("Simple UI (fallback)")]
        [SerializeField] private TMPro.TextMeshProUGUI die1Text;
        [SerializeField] private TMPro.TextMeshProUGUI die2Text;

        [Header("Animation")]
        [SerializeField] private float spinSpeed  = 720f;
        [SerializeField] private float spinTime   = 1.2f;

        // Face rotations: each rotation maps die face N to face-up position
        private static readonly Quaternion[] FaceRotations = new[]
        {
            Quaternion.Euler(  0,   0,   0),  // 1
            Quaternion.Euler(180,   0,   0),  // 2
            Quaternion.Euler( 90,   0,   0),  // 3
            Quaternion.Euler(-90,   0,   0),  // 4
            Quaternion.Euler(  0,   0,  90),  // 5
            Quaternion.Euler(  0,   0, -90),  // 6
        };

        public IEnumerator PlayRollAnimation()
        {
            if (useSimpleAnimation || (die1Transform == null))
            {
                yield return SimpleSpinAnimation();
                yield break;
            }

            yield return Spin3DDice();
        }

        public void ShowResult(int die1, int die2)
        {
            if (!useSimpleAnimation && die1Transform != null)
            {
                die1Transform.localRotation = FaceRotations[die1 - 1];
                die2Transform.localRotation = FaceRotations[die2 - 1];
            }

            if (die1Text != null) die1Text.text = die1.ToString();
            if (die2Text != null) die2Text.text = die2.ToString();
        }

        private IEnumerator Spin3DDice()
        {
            float elapsed = 0f;
            Vector3 axis1 = Random.onUnitSphere;
            Vector3 axis2 = Random.onUnitSphere;

            while (elapsed < spinTime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / spinTime;

                // Slow down toward end for satisfying deceleration
                float speedMult = Mathf.Lerp(1f, 0.1f, Mathf.SmoothStep(0, 1, t));
                float angle     = spinSpeed * speedMult * Time.deltaTime;

                if (die1Transform != null) die1Transform.Rotate(axis1, angle, Space.World);
                if (die2Transform != null) die2Transform.Rotate(axis2, angle, Space.World);

                yield return null;
            }
        }

        private IEnumerator SimpleSpinAnimation()
        {
            string[] faces = {"⚀","⚁","⚂","⚃","⚄","⚅"};
            float elapsed = 0f;
            while (elapsed < spinTime)
            {
                elapsed += Time.deltaTime;
                if (die1Text != null) die1Text.text = faces[Random.Range(0, 6)];
                if (die2Text != null) die2Text.text = faces[Random.Range(0, 6)];
                yield return new WaitForSeconds(0.08f);
            }
        }
    }
}
