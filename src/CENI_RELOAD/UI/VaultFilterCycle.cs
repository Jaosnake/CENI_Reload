using System;
using System.Collections.Generic;

namespace Jaosnake.CeniReload.UI
{
    /// <summary>Order of the Vault filter button: every survivor with saves, then multiplayer, then all.</summary>
    public static class VaultFilterCycle
    {
        // Same numeric values as CeniReloadVaultController.VaultFilterMode.
        public const int Survivor = 0;
        public const int Multiplayer = 1;
        public const int All = 2;

        public struct Entry
        {
            public int Mode;
            public string Bucket;
        }

        public static List<Entry> Build(string preferredBucket, IEnumerable<string> savedBuckets, bool hasMultiplayer, string multiplayerBucket)
        {
            var others = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var bucket in savedBuckets)
            {
                if (!string.IsNullOrEmpty(bucket) &&
                    !string.Equals(bucket, multiplayerBucket, StringComparison.OrdinalIgnoreCase))
                {
                    others.Add(bucket);
                }
            }

            var entries = new List<Entry>();
            if (!string.IsNullOrEmpty(preferredBucket))
            {
                others.Remove(preferredBucket);
                entries.Add(new Entry { Mode = Survivor, Bucket = preferredBucket });
            }
            foreach (var bucket in others) entries.Add(new Entry { Mode = Survivor, Bucket = bucket });
            if (hasMultiplayer) entries.Add(new Entry { Mode = Multiplayer });
            entries.Add(new Entry { Mode = All });
            return entries;
        }

        public static Entry Next(List<Entry> entries, int mode, string bucket)
        {
            int current = entries.FindIndex(e => e.Mode == mode &&
                (mode != Survivor || string.Equals(e.Bucket, bucket, StringComparison.OrdinalIgnoreCase)));
            return entries[(current + 1) % entries.Count];
        }
    }
}
