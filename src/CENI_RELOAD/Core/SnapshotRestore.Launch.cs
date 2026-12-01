using System;
using System.Collections;
using HarmonyLib;
using Jaosnake.CeniReload.Localization;
using Jaosnake.CeniReload.Model;
using RoR2;
using UnityEngine;

namespace Jaosnake.CeniReload.Core
{
    public static partial class SnapshotRestore
    {
        public static bool WaitingForLobby { get; private set; }
        public static bool IsPrepared(CheckpointSnapshot snapshot) => WaitingForLobby && PendingSnapshot != null && snapshot != null &&
            PendingSnapshot.slotIndex == snapshot.slotIndex && PendingSnapshot.GetStorageBucket() == snapshot.GetStorageBucket();
        public static void CancelPrepared() { if (WaitingForLobby) ClearPending(); }

        public static CheckpointValidation ValidateCheckpoint(CheckpointSnapshot snapshot)
        {
            var result = CheckpointValidation.Inspect(snapshot);
            if (!result.CanLoad) return result;
            if (CheckpointRules.Restore(snapshot, result) == null)
            {
                result.Add("CENIRELOAD_VALIDATE_RULES");
                if (CheckpointRules.FindDifficulty(snapshot.difficultyDisplayToken) == null)
                    result.Add("CENIRELOAD_VALIDATE_DIFFICULTY", snapshot.difficultyName);
            }
            foreach (var player in snapshot.players)
                if (CheckpointValidation.IsRequiredPlayer(snapshot, player) && DeserializeLoadout(player.loadoutBase64) == null)
                    result.Add("CENIRELOAD_VALIDATE_LOADOUT");
            return result;
        }

        public static bool BeforeLaunch(PreGameController preGame)
        {
            if (PendingSnapshot == null) return true;
            var result = ValidateCheckpoint(PendingSnapshot);
            if (!result.CanLoad)
            {
                foreach (var issue in result.Issues) Chat.AddMessage("[CENI RELOAD] " + issue);
                WaitingForLobby = true;
                return false;
            }
            _outcome = new RestoreOutcome();
            foreach (var issue in result.Issues) _outcome.Details.Add(issue.Key, issue.Detail, issue.Blocking);
            WaitingForLobby = false;
            ApplyPreGameSettings(preGame, PendingSnapshot);
            return true;
        }
        public static bool AutoLaunchOnPreGame { get; private set; }

        private static void PrepareSnapshot(CheckpointSnapshot snapshot, bool waitingForLobby, bool autoLaunch)
        {
            ClearPending();
            PendingSnapshot = snapshot;
            WaitingForLobby = waitingForLobby;
            AutoLaunchOnPreGame = autoLaunch;
            Participants.Begin(snapshot);
        }

        public static bool BeginLoadFromLobby(CheckpointSnapshot snapshot)
        {
            if (snapshot == null) return false;
            var check = ValidateCheckpoint(snapshot);
            if (!check.CanLoad) { CeniReloadPlugin.Log?.LogWarning(check.ToString()); return false; }
            if (snapshot.isBackupPreview) return false;

            var preGame = PreGameController.instance;
            if (preGame == null)
            {
                CeniReloadPlugin.Log?.LogWarning("Cannot load checkpoint: PreGameController.instance is null.");
                return false;
            }

            try
            {
                bool alreadyPrepared = IsPrepared(snapshot);
                PrepareSnapshot(snapshot, waitingForLobby: false, autoLaunch: false);

                ApplyPreGameSettings(preGame, snapshot);

                if (snapshot.IsMultiplayer() && !alreadyPrepared)
                {
                    WaitingForLobby = true;
                    Chat.AddMessage("[CENI RELOAD] " + CeniReloadStrings.Get("CENIRELOAD_LOBBY_WAITING"));
                    return true;
                }
                CeniReloadPlugin.Log?.LogInfo($"Launching run from checkpoint Slot {snapshot.slotIndex} ({snapshot.survivorBodyName}, Stage {snapshot.stageClearCount + 1}: {snapshot.stageSceneName})");
                preGame.StartLaunch();
                return true;
            }
            catch (Exception ex)
            {
                CeniReloadPlugin.Log?.LogError($"Failed to launch checkpoint from lobby: {ex}");
                ClearPending();
                return false;
            }
        }

        public static bool BeginLoadFromMainMenu(CheckpointSnapshot snapshot)
        {
            if (snapshot == null) return false;
            var check = ValidateCheckpoint(snapshot);
            if (!check.CanLoad) { CeniReloadPlugin.Log?.LogWarning(check.ToString()); return false; }
            if (snapshot.isBackupPreview) return false;

            if (RoR2.Console.instance == null)
            {
                CeniReloadPlugin.Log?.LogWarning("Cannot load checkpoint from main menu: RoR2.Console.instance is null.");
                ClearPending();
                return false;
            }

            try
            {
                bool multiplayer = snapshot.IsMultiplayer();
                PrepareSnapshot(snapshot, waitingForLobby: multiplayer, autoLaunch: !multiplayer);

                string gm = "ClassicRun";
                if (!string.IsNullOrEmpty(snapshot.gameModeName) &&
                    GameModeCatalog.FindGameModeIndex(snapshot.gameModeName) != GameModeIndex.Invalid)
                {
                    gm = snapshot.gameModeName;
                }

                CeniReloadPlugin.Log?.LogInfo($"Transitioning from main menu to load checkpoint Slot {snapshot.slotIndex} ({snapshot.survivorBodyName}, Mode {gm}, Stage {snapshot.stageClearCount + 1}: {snapshot.stageSceneName})");
                RoR2.Console.instance.SubmitCmd((NetworkUser)null, $"transition_command \"gamemode {gm}; host {(multiplayer ? 1 : 0)};\"", false);
                return true;
            }
            catch (Exception ex)
            {
                CeniReloadPlugin.Log?.LogError($"Failed to launch checkpoint from main menu: {ex}");
                ClearPending();
                return false;
            }
        }

        public static IEnumerator TryAutoLaunchFromPreGame(PreGameController preGame)
        {
            yield return null;
            yield return null;

            if (PendingSnapshot == null || preGame == null) yield break;
            float deadline = Time.realtimeSinceStartup + 10f;
            while (NetworkUser.readOnlyInstancesList.Count == 0 && Time.realtimeSinceStartup < deadline) yield return null;
            if (PendingSnapshot == null || preGame == null) yield break;

            AutoLaunchOnPreGame = false;

            try
            {
                var snapshot = PendingSnapshot;
                if (!ValidateCheckpoint(snapshot).CanLoad)
                {
                    CeniReloadPlugin.Log?.LogWarning("Cannot auto-launch checkpoint: validation failed.");
                    WaitingForLobby = true;
                    Chat.AddMessage("[CENI RELOAD] " + ValidateCheckpoint(snapshot));
                    yield break;
                }
                ApplyPreGameSettings(preGame, snapshot);
                if (WaitingForLobby)
                {
                    Chat.AddMessage("[CENI RELOAD] " + CeniReloadStrings.Get("CENIRELOAD_LOBBY_WAITING"));
                    UI.CeniReloadVaultController.OpenPreparedLobby();
                    yield break;
                }
                CeniReloadPlugin.Log?.LogInfo($"Auto-launching run from PreGame for checkpoint Slot {snapshot.slotIndex} ({snapshot.survivorBodyName}, Stage {snapshot.stageClearCount + 1}: {snapshot.stageSceneName})");
                preGame.StartLaunch();
            }
            catch (Exception ex)
            {
                CeniReloadPlugin.Log?.LogError($"Failed to auto-launch checkpoint from PreGame: {ex}");
                ClearPending();
            }
        }

        private static void ApplyPreGameSettings(PreGameController preGame, CheckpointSnapshot snapshot)
        {
            if (!string.IsNullOrEmpty(snapshot.gameModeName))
            {
                var gmIdx = GameModeCatalog.FindGameModeIndex(snapshot.gameModeName);
                if (gmIdx != GameModeIndex.Invalid)
                {
                    preGame.gameModeIndex = gmIdx;
                }
            }

            var restoredRules = CheckpointRules.Restore(snapshot, null, preGame.readOnlyRuleBook);
            if (restoredRules == null)
            {
                // Unreadable with the current mods: keep the lobby rules, with the saved difficulty.
                restoredRules = new RuleBook();
                restoredRules.Copy(preGame.readOnlyRuleBook);
                var difficulty = CheckpointRules.FindDifficulty(snapshot.difficultyDisplayToken);
                if (difficulty != null) restoredRules.ApplyChoice(difficulty);
            }
            _preparedRules = restoredRules;
            AccessTools.Method(typeof(PreGameController), "SetRuleBook")?.Invoke(preGame, new object[] { restoredRules });
        }
    }
}
