using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Monopoly
{
    public class CardRevealUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI cardTypeLabel;    // "CHANCE" or "COMMUNITY CHEST"
        [SerializeField] private TextMeshProUGUI descriptionLabel;
        [SerializeField] private Image           cardBackground;
        [SerializeField] private Button          dismissButton;
        [SerializeField] private CanvasGroup     canvasGroup;

        [SerializeField] private Color chanceColor         = new Color(1f, 0.85f, 0.1f);
        [SerializeField] private Color communityChestColor = new Color(0.1f, 0.5f, 0.9f);

        public void Show(CardData card, System.Action onDismiss)
        {
            gameObject.SetActive(true);
            StartCoroutine(RevealCoroutine(card, onDismiss));
        }

        private IEnumerator RevealCoroutine(CardData card, System.Action onDismiss)
        {
            // Animate card flip in
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                float elapsed = 0f;
                while (elapsed < 0.4f)
                {
                    elapsed += Time.deltaTime;
                    canvasGroup.alpha = elapsed / 0.4f;
                    transform.localScale = Vector3.Lerp(
                        new Vector3(0.5f, 0.5f, 1f), Vector3.one, elapsed / 0.4f);
                    yield return null;
                }
            }

            if (cardTypeLabel != null)
                cardTypeLabel.text = card.cardType == CardType.Chance ? "CHANCE" : "COMMUNITY CHEST";

            if (descriptionLabel != null) descriptionLabel.text = card.description;

            if (cardBackground != null)
                cardBackground.color = card.cardType == CardType.Chance
                    ? chanceColor : communityChestColor;

            bool dismissed = false;
            dismissButton?.onClick.RemoveAllListeners();
            dismissButton?.onClick.AddListener(() => dismissed = true);

            // Auto-dismiss after 4 seconds or on tap
            float wait = 0f;
            while (!dismissed && wait < 4f)
            {
                wait += Time.deltaTime;
                if (Input.touchCount > 0 || Input.GetMouseButtonDown(0)) break;
                yield return null;
            }

            Hide();
            onDismiss?.Invoke();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            transform.localScale = Vector3.one;
        }
    }
}
