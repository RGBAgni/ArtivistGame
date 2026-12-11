using UnityEngine;
using TMPro;
using Core.ContentInventory;

namespace Game.UI
{
    // Displays unlocked archival rewards in the archive/wallet
    public class ArchiveUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text archiveText;

        private void OnEnable()
        {
            DisplayItems();
        }

        private void DisplayItems()
        {
            archiveText.text = "";

            if (ArchiveInventory.Items.Count == 0)
            {
                archiveText.text = "your archive is empty. " +
                                   "play some games to unlock content :)";
                return;
            }

            foreach (ArchiveItem item in ArchiveInventory.Items)
            {
                archiveText.text += item.Title + "\n" 
                                               + item.Artist + "\n"
                                               + item.Description + "\n"
                                               + item.Url + "\n\n";
            }
        }
    }
}