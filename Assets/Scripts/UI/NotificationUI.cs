using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Monopoly
{
    public class NotificationUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI messageLabel;
        [SerializeField] private CanvasGroup     canvasGroup;
        [SerializeField] private float           fadeDuration = 0.3f;

        private Coroutine _currentCoroutine;

        private void Awake()
        {
            if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup != null) canvasGroup.alpha = 0;
        }

        public void Show(string message, float duration)
        {
            if (_currentCoroutine != null) StopCoroutine(_currentCoroutine);
            _currentCoroutine = StartCoroutine(ShowCoroutine(message, duration));
        }

        private IEnumerator ShowCoroutine(string message, float duration)
        {
            if (messageLabel != null) messageLabel.text = message;

            // Fade in
            yield return Fade(0f, 1f, fadeDuration);

            yield return new WaitForSeconds(duration);

            // Fade out
            yield return Fade(1f, 0f, fadeDuration);
        }

        private IEnumerator Fade(float from, float to, float dur)
        {
            if (canvasGroup == null) yield break;
            float elapsed = 0f;
            canvasGroup.alpha = from;
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / dur);
                yield return null;
            }
            canvasGroup.alpha = to;
        }
    }
}
