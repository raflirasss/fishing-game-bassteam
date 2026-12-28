using UnityEngine;

namespace BassTeam.Editor
{
    /// <summary>
    /// Phones save photos sideways and add a note about how to turn them. Unity ignores that note,
    /// so the import turns the pixels instead.
    /// </summary>
    public static class PhotoRotation
    {
        private const int Upright = 1;
        private const int OrientationTag = 0x0112;
        private const int JpegQuality = 92;

        /// <returns>The same bytes when the photo is upright, a turned JPG otherwise, or null when unreadable.</returns>
        public static byte[] MakeUpright(byte[] file)
        {
            var source = new Texture2D(2, 2);
            Texture2D turned = null;
            try
            {
                if (!source.LoadImage(file))
                {
                    return null;
                }

                int orientation = ReadOrientation(file);
                if (orientation <= Upright || orientation > 8)
                {
                    return file;
                }

                turned = Turn(source, orientation);
                return turned.EncodeToJPG(JpegQuality);
            }
            finally
            {
                Object.DestroyImmediate(source);
                Object.DestroyImmediate(turned);
            }
        }

        private static Texture2D Turn(Texture2D source, int orientation)
        {
            int w = source.width;
            int h = source.height;
            bool sideways = orientation >= 5;
            int width = sideways ? h : w;
            int height = sideways ? w : h;
            Color32[] from = source.GetPixels32();
            var to = new Color32[from.Length];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2Int p = SourcePixel(orientation, x, y, w, h);

                    // Coordinates count from the top, Unity stores the bottom row first.
                    to[(height - 1 - y) * width + x] = from[(h - 1 - p.y) * w + p.x];
                }
            }

            var result = new Texture2D(width, height, TextureFormat.RGB24, false);
            result.SetPixels32(to);
            return result;
        }

        private static Vector2Int SourcePixel(int orientation, int x, int y, int w, int h)
        {
            switch (orientation)
            {
                case 2: return new Vector2Int(w - 1 - x, y);
                case 3: return new Vector2Int(w - 1 - x, h - 1 - y);
                case 4: return new Vector2Int(x, h - 1 - y);
                case 5: return new Vector2Int(y, x);
                case 6: return new Vector2Int(y, h - 1 - x);
                case 7: return new Vector2Int(w - 1 - y, h - 1 - x);
                default: return new Vector2Int(w - 1 - y, x);
            }
        }

        private static int ReadOrientation(byte[] file)
        {
            if (file.Length < 4 || file[0] != 0xFF || file[1] != 0xD8)
            {
                return Upright;
            }

            // Walk through the JPG segments until the EXIF block or the picture data.
            int at = 2;
            while (at + 10 < file.Length && file[at] == 0xFF && file[at + 1] != 0xDA)
            {
                int size = file[at + 2] << 8 | file[at + 3];
                bool exif = file[at + 1] == 0xE1 && file[at + 4] == 'E' && file[at + 5] == 'x' && file[at + 6] == 'i';
                if (exif)
                {
                    return ReadTag(file, at + 10);
                }

                at += 2 + size;
            }

            return Upright;
        }

        private static int ReadTag(byte[] file, int start)
        {
            if (start + 8 > file.Length)
            {
                return Upright;
            }

            bool little = file[start] == 'I';
            int table = start + ReadNumber(file, start + 4, 4, little);
            if (table < start || table + 2 > file.Length)
            {
                return Upright;
            }

            int count = ReadNumber(file, table, 2, little);
            for (int i = 0; i < count; i++)
            {
                int entry = table + 2 + i * 12;
                if (entry + 12 > file.Length)
                {
                    break;
                }

                if (ReadNumber(file, entry, 2, little) == OrientationTag)
                {
                    return ReadNumber(file, entry + 8, 2, little);
                }
            }

            return Upright;
        }

        private static int ReadNumber(byte[] file, int at, int length, bool little)
        {
            int value = 0;
            for (int i = 0; i < length; i++)
            {
                value = value << 8 | file[little ? at + length - 1 - i : at + i];
            }

            return value;
        }
    }
}
