using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.UI
{
    // Handles main menu interactions
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject aboutPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject archivePanel;
        [SerializeField] private GameObject gameSelectionPanel;

        // Sets the initial main menu panel visibility
        private void Start()
        {
            mainMenuPanel.SetActive(true);
            aboutPanel.SetActive(false);
            settingsPanel.SetActive(false);
            archivePanel.SetActive(false);
            gameSelectionPanel.SetActive(false);
        }

        // Opens the About panel
        public void OpenAbout()
        {
            mainMenuPanel.SetActive(false);
            aboutPanel.SetActive(true);
        }

        // Returns to the main menu
        public void CloseAbout()
        {
            aboutPanel.SetActive(false);
            mainMenuPanel.SetActive(true);
        }

        // Opens the Settings panel
        public void OpenSettings()
        {
            mainMenuPanel.SetActive(false);
            settingsPanel.SetActive(true);
        }

        // Returns to the main menu
        public void CloseSettings()
        {
            settingsPanel.SetActive(false);
            mainMenuPanel.SetActive(true);
        }

        // Opens the Archive panel
        public void OpenArchive()
        {
            mainMenuPanel.SetActive(false);
            archivePanel.SetActive(true);
        }

        // Returns to the main menu
        public void CloseArchive()
        {
            archivePanel.SetActive(false);
            mainMenuPanel.SetActive(true);
        }
        
        // Opens the GameSelection panel
        public void OpenGameSelection()
        {
            mainMenuPanel.SetActive(false);
            gameSelectionPanel.SetActive(true);
        }

        // Returns to the main menu
        public void CloseGameSelection()
        {
            gameSelectionPanel.SetActive(false);
            mainMenuPanel.SetActive(true);
        }
        
        // Triggers Damnatio Memoriae game scene
        public void LoadDamnatioMemoriae()
        {
            SceneManager.LoadScene("DamnatioMemoriae");
        } 
        
        // Triggers Cop Radio game scene
        public void LoadCopRadio()
        {
            SceneManager.LoadScene("CopRadio");
        }

        // Exits the game
        public void QuitGame()
        {
            Debug.Log("Quit game requested.");
            Application.Quit();
        }
    }
}