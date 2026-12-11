using UnityEngine.SceneManagement;
using System.Collections;
using Core.ContentInventory;
using UnityEngine;

namespace Game.Minigames.DamnatioMemoriae
{
    public class DamnatioMemoriae : MonoBehaviour, IMinigame
    {
        // Stores references for each MemoryCard instance
        [SerializeField] private MemoryCard[] cards;
        
        // The reward (will have to make it dynamic later on)
        [SerializeField] private ArchiveItem reward;
        
        // Variables storing a pair of selected cards
        // Will be used to restrict selection to 2 cards
        private MemoryCard firstCard;
        private MemoryCard secondCard;
        
        // Variables which will track checking and matching progresses
        private bool isChecking;
        private int matchedPairs;
        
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
            // Invalid selection prevention
            // If a pair of cards is being checked, this prevents further cards from being flipped
            // Or if a card is already flipped, the method returns
            // || is 'or'
            if (isChecking || card.IsFlipped)
                return;

            // If a card selection is valid, its reference is stored in firstCard, and if that's full, it's stored in secondCard. Thus the coroutine to check for a match is started
            card.RevealCard();

            if (firstCard == null)
            {
                firstCard = card;
            }
            else
            {
                secondCard = card;
                StartCoroutine(CheckMatch());
            }
        }
        
        // A coroutine ✨ checks if the selected pair of cards hold matching ID's
        private IEnumerator CheckMatch()
        {
            // While this condition is running, no other cards can be selected
            isChecking = true;

            // Checks if CardID's match
            // == operator for 2 equal values
            if (firstCard.CardID == secondCard.CardID)
            {
                // If they match, the number of matchedPairs is increased by 1
                // ++ : operator to increase a value by +1
                matchedPairs++;
            }
            
            else
            {
                // If there's no match, the coroutine continues showing the cards for 1 second and flips them over again
                yield return new WaitForSeconds(1f);

                firstCard.HideCard();
                secondCard.HideCard();
            }

            // Clears the selected card references to make way for the next pair 
            firstCard = null;
            secondCard = null;
            isChecking = false;

            // If all the cards were matched into pairs, the game is completed. cards.Length-the amount of cards (8), /2 = 4 pairs
            if (matchedPairs == cards.Length / 2)
            {
                CompleteGame();
            }
        }

        // Sends the reward to be stored in ArchiveInventory when fulfilling the winning cndition
        public void CompleteGame()
        {
            ArchiveInventory.AddItem(reward);
            
            Debug.Log("DamnatioMemoriae game completed");
            
            Debug.Log("Reward unlocked: " + reward.Title );
        }
        
        // Returns to main menu scene. Will eventually move it to IMinigame, Gamemanager or StateMachine script so all minigames cal call from it?
        public void ReturnToMainMenu()
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}