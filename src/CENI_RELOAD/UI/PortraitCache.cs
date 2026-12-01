using System;
using System.Collections.Generic;
using System.IO;
using Path = System.IO.Path;
using BepInEx;
using RoR2;
using UnityEngine;

namespace Jaosnake.CeniReload.UI
{
    internal static class PortraitCache
    {
        private static readonly Dictionary<string, Texture> Cache =
            new Dictionary<string, Texture>(StringComparer.Ordinal);

        public static Texture GetPortrait(string bodyName)
        {
            if (string.IsNullOrEmpty(bodyName)) return null;

            bool bodyReady = BodyCatalog.availability.available;
            bool survivorReady = SurvivorCatalog.availability.available;
            if (!bodyReady && !survivorReady) return null;

            if (Cache.TryGetValue(bodyName, out Texture cached))
            {
                if (cached != null) return cached;
                if (bodyReady && survivorReady) return null;
            }

            Texture portrait = null;

            try
            {
                BodyIndex bodyIdx = BodyIndex.None;
                if (bodyReady)
                {
                    bodyIdx = BodyCatalog.FindBodyIndex(bodyName);
                    if (bodyIdx == BodyIndex.None)
                    {
                        bodyIdx = BodyCatalog.FindBodyIndexCaseInsensitive(bodyName);
                    }
                }

                if (bodyIdx != BodyIndex.None && survivorReady)
                {
                    SurvivorIndex survIdx = SurvivorCatalog.GetSurvivorIndexFromBodyIndex(bodyIdx);
                    if (survIdx != SurvivorIndex.None)
                    {
                        portrait = SurvivorCatalog.GetSurvivorPortrait(survIdx);
                    }
                }

                if (portrait == null && bodyReady)
                {
                    GameObject prefab = BodyCatalog.FindBodyPrefab(bodyName);
                    if (prefab == null && bodyIdx != BodyIndex.None)
                    {
                        prefab = BodyCatalog.GetBodyPrefab(bodyIdx);
                    }

                    if (prefab != null)
                    {
                        var body = prefab.GetComponent<CharacterBody>();
                        if (body != null)
                        {
                            portrait = body.portraitIcon;
                        }
                    }
                }
            }
            catch
            {
                return null;
            }

            // The portrait leaves with its mod, so a copy is kept to still show who the save belongs to.
            if (portrait != null) Keep(bodyName, portrait);
            else if (bodyReady && survivorReady) portrait = LoadKept(bodyName);

            if (portrait != null || (bodyReady && survivorReady))
            {
                Cache[bodyName] = portrait;
            }

            return portrait;
        }

        private static string KeptPath(string bodyName) =>
            bodyName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ? null
                : Path.Combine(Paths.ConfigPath, "Jaosnake.CENI_RELOAD", "Portraits", bodyName + ".png");

        private static void Keep(string bodyName, Texture portrait)
        {
            Texture2D copy = null;
            try
            {
                string path = KeptPath(bodyName);
                // The game's "?" icon must never replace a real picture.
                if (path == null || File.Exists(path) || BodyCatalog.FindBodyPrefab(bodyName) == null) return;
                copy = ReadableCopy(portrait);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllBytes(path, ImageConversion.EncodeToPNG(copy));
            }
            catch (Exception ex) { CeniReloadPlugin.Log?.LogWarning($"Could not keep the portrait of {bodyName}: {ex.Message}"); }
            finally { if (copy != null) UnityEngine.Object.Destroy(copy); }
        }

        private static readonly Dictionary<Texture, Texture2D> Gray = new Dictionary<Texture, Texture2D>();

        // Black and white version, for a survivor that cannot be played right now.
        public static Texture GetGrayPortrait(string bodyName)
        {
            Texture portrait = GetPortrait(bodyName);
            if (portrait == null) return null;
            if (Gray.TryGetValue(portrait, out Texture2D cached) && cached != null) return cached;
            try
            {
                Texture2D copy = ReadableCopy(portrait);
                Color32[] pixels = copy.GetPixels32();
                for (int i = 0; i < pixels.Length; i++)
                {
                    byte light = (byte)(pixels[i].r * 0.299f + pixels[i].g * 0.587f + pixels[i].b * 0.114f);
                    pixels[i] = new Color32(light, light, light, pixels[i].a);
                }
                copy.SetPixels32(pixels);
                copy.Apply();
                copy.hideFlags = HideFlags.HideAndDontSave;
                Gray[portrait] = copy;
                return copy;
            }
            catch (Exception ex)
            {
                CeniReloadPlugin.Log?.LogWarning($"Could not gray the portrait of {bodyName}: {ex.Message}");
                return portrait;
            }
        }

        // Game textures are not readable by the CPU: draw them first, then read the drawing.
        private static Texture2D ReadableCopy(Texture source)
        {
            int width = Mathf.Min(source.width, 256), height = Mathf.Min(source.height, 256);
            RenderTexture previous = RenderTexture.active;
            RenderTexture target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            try
            {
                Graphics.Blit(source, target);
                RenderTexture.active = target;
                var copy = new Texture2D(width, height, TextureFormat.RGBA32, false);
                copy.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                copy.Apply();
                return copy;
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
            }
        }

        private static Texture LoadKept(string bodyName)
        {
            try
            {
                string path = KeptPath(bodyName);
                if (path == null || !File.Exists(path)) return null;
                var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
                if (ImageConversion.LoadImage(texture, File.ReadAllBytes(path))) return texture;
                UnityEngine.Object.Destroy(texture);
            }
            catch (Exception ex) { CeniReloadPlugin.Log?.LogWarning($"Could not read the portrait of {bodyName}: {ex.Message}"); }
            return null;
        }

        public static void Clear()
        {
            Cache.Clear();
        }
    }
}
