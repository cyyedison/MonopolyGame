using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace Monopoly
{
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button loadGameButton;
        [SerializeField] private Button settingsButton;

        [Header("Settings Panel")]
        [SerializeField] private GameObject   settingsPanel;
        [SerializeField] private TMP_Dropdown aiPersonalityDropdown;
        [SerializeField] private TMP_InputField playerNameInput;
        [SerializeField] private Button         settingsCloseButton;

        [Header("Continue Banner")]
        [SerializeField] private GameObject continueBanner;

        private void Start()
        {
            bool hasSave = SaveManager.HasSave();
            if (loadGameButton != null) loadGameButton.interactable = hasSave;
            if (continueBanner != null) continueBanner.SetActive(hasSave);

            newGameButton?.onClick.AddListener(OnNewGame);
            loadGameButton?.onClick.AddListener(OnLoadGame);
            settingsButton?.onClick.AddListener(() => settingsPanel?.SetActive(true));
            settingsCloseButton?.onClick.AddListener(() => settingsPanel?.SetActive(false));

            settingsPanel?.SetActive(false);
        }

        private void OnNewGame()
        {
            SaveManager.DeleteSave();
            SceneManager.LoadScene(MonopolyConstants.GAME_SCENE);
        }

        private void OnLoadGame()
        {
            SceneManager.LoadScene(MonopolyConstants.GAME_SCENE);
        }
    }
}
