using UnityEngine;
using UnityEngine.UI;

namespace Game.Minigames.DamnatioMemoriae
{
    // Defines memory card behaviour
    public class MemoryCard : MonoBehaviour, IInteractable
    {
        [SerializeField] private Image cardImage;
        [SerializeField] private Sprite frontSprite;
        [SerializeField] private Sprite backSprite;
        [SerializeField] private int cardID;

        // Allows other classes to read the proeprty but not write
        public bool IsFlipped { get; private set; }

        private void Start()
        {
            HideCard();
        }

        // Handles interactions with cards
        public void Interact()
        {
            if (IsFlipped)
                HideCard();
            else
                RevealCard();
        }

        // Reveals the card
        public void RevealCard()
        {
            IsFlipped = true;
            // Displays individual images on front of card
            cardImage.sprite = frontSprite;
        }

        // Hides the card
        public void HideCard()
        {
            IsFlipped = false;
            // Displays the generic back of card image
            cardImage.sprite = backSprite;
        }
    }
}