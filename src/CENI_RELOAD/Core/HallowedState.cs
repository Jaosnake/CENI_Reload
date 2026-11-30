using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Jaosnake.CeniReload.Model;
using RoR2;
using RoR2.Items;

namespace Jaosnake.CeniReload.Core
{
    // Karma and the key item (the N'tormat) live outside the item inventory. Pages are
    // ordinary items; only the order they were collected in is kept somewhere else.
    internal static class HallowedState
    {
        private static readonly MethodInfo SetKarma = AccessTools.Method(typeof(KarmaManager), "SetKarmaServer", new[] { typeof(int) });
        private static readonly MethodInfo PageOrderOf = AccessTools.Method(typeof(CursedBookBodyBehavior), "GetOrCreateSpellAcquisitionOrder", new[] { typeof(Inventory) });

        public static void CaptureKarma(CheckpointSnapshot snapshot)
        {
            var manager = KarmaManager.instance;
            if (manager == null || !manager.IsKarmaEnabled()) return;
            snapshot.hasKarma = true;
            snapshot.karma = (int)manager.NetworkactualKarma;
        }

        // Must run after KarmaManager.Start, which resets karma to the starting rule.
        public static void RestoreKarma(CheckpointSnapshot snapshot, RestoreOutcome outcome)
        {
            if (!snapshot.hasKarma) return;
            var manager = KarmaManager.instance;
            if (manager == null || !manager.IsKarmaEnabled() || SetKarma == null)
            {
                outcome?.Warn("CENIRELOAD_RESULT_ERROR", "Karma");
                return;
            }
            SetKarma.Invoke(manager, new object[] { snapshot.karma });
        }

        public static void CapturePlayer(Inventory inventory, PlayerSnapshot player)
        {
            var index = inventory.keyItemIndex;
            if (index != KeyItemIndex.None)
            {
                var def = KeyItemCatalog.GetKeyItemDef(index);
                if (def != null) player.keyItemName = def.name;
            }

            if (PageOrderOf?.Invoke(null, new object[] { inventory }) is List<CursedBookSpellIndex> order)
            {
                foreach (var spell in order)
                {
                    var def = CursedBookSpellCatalog.GetCursedBookSpellDef(spell);
                    if (def != null) player.pageOrder.Add(def.name);
                }
            }
        }

        // Call after the items are back: the page order has to be in place before the
        // key item's behaviour builds its list from the inventory.
        public static void RestorePlayer(Inventory inventory, PlayerSnapshot player, RestoreOutcome outcome)
        {
            if (player.pageOrder != null && player.pageOrder.Count > 0 &&
                PageOrderOf?.Invoke(null, new object[] { inventory }) is List<CursedBookSpellIndex> order)
            {
                order.Clear();
                foreach (var name in player.pageOrder)
                {
                    // The catalog lookup returns index 0 for unknown names: confirm the match.
                    var spell = CursedBookSpellCatalog.FindCursedBookSpellIndex(name);
                    var def = CursedBookSpellCatalog.GetCursedBookSpellDef(spell);
                    if (def != null && def.name == name && !order.Contains(spell)) order.Add(spell);
                }
            }

            if (string.IsNullOrEmpty(player.keyItemName)) return;
            var index = KeyItemCatalog.FindKeyItemIndex(player.keyItemName);
            var keyItem = KeyItemCatalog.GetKeyItemDef(index);
            if (keyItem != null && keyItem.name == player.keyItemName) inventory.GiveKeyItem(index);
            if (keyItem == null || inventory.keyItemIndex != index)
                outcome?.Warn("CENIRELOAD_VALIDATE_ITEM", player.keyItemName);
        }
    }
}
