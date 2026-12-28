using System.IO;
using UnityEditor;
using UnityEngine;

namespace BassTeam.Editor
{
    /// <summary>Sets the import options for art and audio, so final files can just replace the placeholders.</summary>
    public sealed class ArtImporter : AssetPostprocessor
    {
        private const string ArtFolder = "Assets/BassTeam/Art/";
        private const string PhotoFolder = ArtFolder + "Photos/";
        private const string VoiceFolder = "Assets/BassTeam/Audio/Voice/";
        private const string SoundFolder = "Assets/BassTeam/Audio/Sfx/";
        private const string MusicFolder = "Assets/BassTeam/Audio/Resources/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtFolder))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            if (assetPath.StartsWith(PhotoFolder))
            {
                ImportPhoto(importer);
                return;
            }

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
            Vector4 border = BorderOf(Path.GetFileNameWithoutExtension(assetPath));
            if (border != Vector4.zero)
            {
                settings.spriteBorder = border;
            }

            importer.SetTextureSettings(settings);
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }

        /// <summary>9-slice borders: left, bottom, right, top. Zero for sprites that are not stretched.</summary>
        private static Vector4 BorderOf(string sprite)
        {
            switch (sprite)
            {
                case "panel":
                case "paper":
                    return new Vector4(8, 8, 8, 8);
                case "button_normal":
                case "button_hover":
                case "button_pressed":
                    return new Vector4(6, 6, 6, 6);
                case "slider_track":
                    return new Vector4(3, 3, 3, 3);
                case "slider_fill":
                    return new Vector4(1, 2, 1, 2);
                case "scroll_track":
                case "slot":
                    return new Vector4(2, 2, 2, 2);
                case "scroll_handle":
                    return new Vector4(2, 4, 2, 2);
                case "slot_selected":
                case "bar_frame":
                    return new Vector4(5, 5, 5, 5);
                case "bar_zone":
                    return new Vector4(2, 4, 2, 4);
                default:
                    return Vector4.zero;
            }
        }

        /// <summary>Photos are not pixel art: smooth filter, original proportions, mipmaps for clean shrinking.</summary>
        private static void ImportPhoto(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Default;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }

        private void OnPreprocessAudio()
        {
            bool voice = assetPath.StartsWith(VoiceFolder);
            bool sound = assetPath.StartsWith(SoundFolder);
            bool music = assetPath.StartsWith(MusicFolder);
            if (!voice && !sound && !music)
            {
                return;
            }

            // Short effects stay uncompressed and ready, long recordings are loaded when needed.
            var importer = (AudioImporter)assetImporter;
            importer.forceToMono = voice; // This also evens out the volume, which effects already have.
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = sound ? AudioCompressionFormat.PCM : AudioCompressionFormat.Vorbis;
            settings.quality = 0.6f;
            settings.preloadAudioData = sound;
            importer.defaultSampleSettings = settings;
        }
    }
}
