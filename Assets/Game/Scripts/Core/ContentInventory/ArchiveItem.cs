using System;
using UnityEngine;

namespace Core.ContentInventory
{
    // Structure of information contained in each archival reward piece
    // Serializable is an attribute that allows to input data (e.g. one archival piece contents) through inspector. This will have to change later through connection to a database.
    [Serializable]
    public class ArchiveItem
    {
        [SerializeField] private string title;
        [SerializeField] private string artist;
        [SerializeField] private string description;
        [SerializeField] private string url;

        // Read-only display of archival info
        public string Title => title;
        public string Artist => artist;
        public string Description => description;
        public string Url => url;
    }
}