using UnityEngine;
using Core.Inventory;
using UnityEngine.SceneManagement;

namespace Game.Minigames.CopRadio
{
    public class CopRadio : MonoBehaviour, IMinigame
    {
        [SerializeField] private ArchiveItem reward;

        private void Start()
        {
            StartGame();
        }

        public void StartGame()
        {
            Debug.Log("CopRadio game started");
        }

        public void CompleteGame()
        {
            ArchiveInventory.AddItem(reward);

            Debug.Log("CopRadio game completed");
            Debug.Log("Reward unlocked: " + reward.Title);
        }
        
        public void ReturnToMainMenu()
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}