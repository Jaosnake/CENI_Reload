using RoR2;

namespace Jaosnake.CeniReload.Core
{
    // Which scenes get a checkpoint: every playable scene, from the base game or from map mods.
    // Stages and intermissions (Bazaar, Alloyed Collective, Void Fields, Gilded Coast, custom hidden realms) are saved;
    // menus, cutscenes and scenes without a valid type are not.
    internal static class SaveableScenes
    {
        public static bool IsSaveable(SceneDef sceneDef) =>
            sceneDef != null && (sceneDef.sceneType == SceneType.Stage || IsIntermission(sceneDef));

        // For an intermission the next stage has to be saved too, or a reload would lead back to the same scene.
        public static bool IsSavedIntermission(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName)) return false;
            if (BazaarState.IsBazaar(sceneName)) return true;
            return IsIntermission(SceneCatalog.GetSceneDefFromSceneName(sceneName));
        }

        private static bool IsIntermission(SceneDef sceneDef) =>
            sceneDef != null && (sceneDef.sceneType == SceneType.Intermission || sceneDef.sceneType == SceneType.TimedIntermission);
    }
}
