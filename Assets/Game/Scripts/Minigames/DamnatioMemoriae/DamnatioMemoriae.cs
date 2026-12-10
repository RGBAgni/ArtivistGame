using UnityEngine;

namespace Game.Minigames.DamnatioMemoriae
{
    public class DamnatioMemoriae : MonoBehaviour, IMinigame
    {
        // Stores references for each MemoryCard instance
        [SerializeField] private MemoryCard[] cards;
        private void Start()
        {
            StartGame();
        }

        public void StartGame()
        {
            // Subscribes the method OnCardClicked to each card's selection event (CardClicked) 
            // += is an operator to subscribe to an event
            foreach (MemoryCard card in cards)
            {
                card.CardClicked += OnCardClicked;
            }
            
            Debug.Log("DamnatioMemoriae game started");
        }
        
        // Event handler method; responds to card selection
        private void OnCardClicked(MemoryCard card)
        {
            card.RevealCard();
        }

        public void CompleteGame()
        {
            Debug.Log("DamnatioMemoriae game completed");
        }
    }
}