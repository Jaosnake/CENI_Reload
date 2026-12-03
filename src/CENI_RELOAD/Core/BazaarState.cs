using System;
using System.Collections;
using System.Reflection;
using BepInEx.Bootstrap;
using Jaosnake.CeniReload.Model;
using RoR2;

namespace Jaosnake.CeniReload.Core
{
    // Intermissions get a checkpoint with the stage that follows them (see SaveableScenes).
    // Gold can be spent in the Bazaar (BiggerBazaar carries the previous stage's gold into it), so unlike a stage
    // the saved gold has to come back there.
    internal static class BazaarState
    {
        private const string SceneName = "bazaar";
        private const string BiggerBazaarGuid = "com.MagnusMagnuson.BiggerBazaar";
        private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        public static bool IsBazaar(string sceneName) => string.Equals(sceneName, SceneName, StringComparison.Ordinal);
        public static bool IsBazaar(CheckpointSnapshot snapshot) => snapshot != null && IsBazaar(snapshot.stageSceneName);

        public static void Capture(Run run, CheckpointSnapshot snapshot)
        {
            if (snapshot == null || !SaveableScenes.IsSavedIntermission(snapshot.stageSceneName)) return;
            snapshot.nextStageSceneName = run.nextStageScene != null ? run.nextStageScene.cachedName : string.Empty;
            if (!IsBazaar(snapshot)) return;
            WithBiggerBazaar(shop => snapshot.bazaarPriceCoefficient =
                (float)shop.GetType().GetProperty("CurrentDifficultyCoefficient", Members).GetValue(shop));
        }

        // Runs after Run.Start asked for the Bazaar scene and before that scene loads.
        public static void AfterRunStart(Run run, CheckpointSnapshot snapshot)
        {
            if (run == null || snapshot == null || !SaveableScenes.IsSavedIntermission(snapshot.stageSceneName)) return;

            // Without this the exit of a reloaded intermission would lead back to the same scene.
            var next = SnapshotRestore.ResolveStageScene(snapshot.nextStageSceneName, snapshot);
            if (next != null) run.nextStageScene = next;
            else CeniReloadPlugin.Log?.LogError($"No stage found to follow '{snapshot.stageSceneName}' (saved: '{snapshot.nextStageSceneName}').");
            if (!IsBazaar(snapshot)) return;

            // BiggerBazaar prices come from the stage before the Bazaar, which a reload never plays.
            WithBiggerBazaar(shop =>
            {
                Buyers(shop).Clear();
                if (snapshot.bazaarPriceCoefficient > 0f)
                    shop.GetType().GetProperty("CurrentDifficultyCoefficient", Members).SetValue(shop, snapshot.bazaarPriceCoefficient);
                else shop.GetType().GetMethod("CalcDifficultyCoefficient", Members).Invoke(shop, null);
            });
        }

        // BiggerBazaar lists its buyers when a stage is left for the Bazaar; a reload has to list them itself.
        public static void RestoreGold(NetworkUser user, CharacterMaster master, uint money)
        {
            if (master == null) return;
            if (user != null) WithBiggerBazaar(shop =>
            {
                var buyers = Buyers(shop);
                Type buyerType = buyers.GetType().GetGenericArguments()[0];
                var owner = buyerType.GetField("networkUser", Members);
                foreach (var buyer in buyers)
                    if (ReferenceEquals(owner.GetValue(buyer), user)) return;
                buyers.Add(Activator.CreateInstance(buyerType, Members, null, new object[] { user, money }, null));
            });
            master.money = money;
        }

        private static IList Buyers(object shop) => (IList)shop.GetType().GetField("bazaarPlayers", Members).GetValue(shop);

        private static void WithBiggerBazaar(Action<object> action)
        {
            try
            {
                if (!Chainloader.PluginInfos.TryGetValue(BiggerBazaarGuid, out var info) || info.Instance == null) return;
                var shop = info.Instance.GetType().GetField("bazaar", Members).GetValue(info.Instance);
                if (shop != null) action(shop);
            }
            catch (Exception ex)
            {
                CeniReloadPlugin.Log?.LogWarning($"BiggerBazaar integration failed (mod updated?): {ex.Message}");
            }
        }
    }
}
