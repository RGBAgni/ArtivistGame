using System.Collections.Generic;

namespace Core.ContentInventory
{
    // Array to store the unlocked rewards throughout the session
    // Static class cannot be instantiated- it's like a resource to be drawn from
    // A static class retains data accross scene changes- i.e. the archival content will remain and grow in the archive inventory/wallet while playing different games
    // Communicates with individual minigame scripts to receive the rewards
    public static class ArchiveInventory
    {
        // A list that is dynamic and can scale in size
        // A list is flexible, unlike an array which is rigid
        private static List<ArchiveItem> items = new List<ArchiveItem>();

        // Allows a read-only list of inventory items to other classes
        public static IReadOnlyList<ArchiveItem> Items => items;

        // Adds archive items to the inventory
        public static void AddItem(ArchiveItem item)
        {
            items.Add(item);
        }
    }
}