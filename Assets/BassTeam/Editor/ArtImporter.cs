using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BassTeam.Editor
{
    /// <summary>Gives every file in Art the pixel art import settings, so final art can just replace the files.</summary>
    public sealed class ArtImporter : AssetPostprocessor
    {
        private const string ArtFolder = "Assets/BassTeam/Art/";

        /// <summary>9-slice borders: left, bottom, right, top.</summary>
        private static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
        {
            { "panel", new Vector4(8, 8, 8, 8) },
            { "button_normal", new Vector4(6, 6, 6, 6) },
            { "button_hover", new Vector4(6, 6, 6, 6) },
            { "button_pressed", new Vector4(6, 6, 6, 6) },
            { "slider_track", new Vector4(3, 3, 3, 3) },
            { "slider_fill", new Vector4(1, 2, 1, 2) },
            { "paper", new Vector4(8, 8, 8, 8) },
            { "bar_frame", new Vector4(5, 5, 5, 5) },
            { "bar_zone", new Vector4(2, 4, 2, 4) },
        };

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtFolder))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.textureType = TextureImporterType.Sprite;
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spritePixelsPerUnit = 100f;
            settings.spriteGenerateFallbackPhysicsOutline = false;
            settings.filterMode = FilterMode.Point;
            settings.wrapMode = TextureWrapMode.Clamp;
            settings.mipmapEnabled = false;
            settings.npotScale = TextureImporterNPOTScale.None;
            settings.alphaIsTransparency = true;
            if (Borders.TryGetValue(Path.GetFileNameWithoutExtension(assetPath), out Vector4 border))
            {
                settings.spriteBorder = border;
            }

            importer.SetTextureSettings(settings);
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
