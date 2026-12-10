using UnityEngine;

namespace Game.Minigames.DamnatioMemoriae
{
    public class DamnatioMemoriae : MonoBehaviour, IMinigame
    {
        private void Start()
        {
            StartGame();
        }

        public void StartGame()
        {
            Debug.Log("DamnatioMemoriae game started");
        }

        public void CompleteGame()
        {
            Debug.Log("DamnatioMemoriae game completed");
        }
    }
}