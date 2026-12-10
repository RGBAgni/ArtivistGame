using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Minigames.DamnatioMemoriae
{
    // Defines memory card attributes and behaviour
    public class MemoryCard : MonoBehaviour, IInteractable
    {
        [SerializeField] private Image cardImage;
        [SerializeField] private Sprite frontSprite;
        [SerializeField] private Sprite backSprite;
        [SerializeField] private int cardID;

        // Allows other classes to read CardID but not modify 
        public int CardID => cardID;
        
        // Allows other classes to read the proeprty but not write
        public bool IsFlipped { get; private set; }
        
        // MemoryCard selection event / subscriber method
        // Notifies the subscriber class (in this case a class in DamnatioMemoriae script of the same name) of a card selection
        // Action<MemoryCard> : a delegate. Action signals a card has been clicked, and <MemoryCard> specifies which card
        // CardClicked : event name reference
        public event Action<MemoryCard> CardClicked;

        // Sets the beginning card state to 'hidden'
        private void Start()
        {
            HideCard();
        }

        // Tells event subscribers the card has been clicked in order to determine if it can be flipped
        public void Interact()
        {
            CardClicked?.Invoke(this);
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