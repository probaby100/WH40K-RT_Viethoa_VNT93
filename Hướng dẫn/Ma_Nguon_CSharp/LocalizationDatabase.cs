using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

#if VIETHOA_50
namespace RogueTraderVietHoa50
#else
namespace RogueTraderVietHoa100
#endif
{
    internal static class BinaryStreamUtil
    {
        public static void ReadExact(Stream stream, byte[] buffer, int count)
        {
            int offset = 0;
            while (offset < count)
            {
                int read = stream.Read(buffer, offset, count - offset);
                if (read <= 0)
                {
                    throw new EndOfStreamException("Unexpected EOF while reading binary pack.");
                }
                offset += read;
            }
        }

        public static int ReadInt32(Stream stream, byte[] scratch)
        {
            ReadExact(stream, scratch, 4);
            return BitConverter.ToInt32(scratch, 0);
        }

        public static uint ReadUInt32(Stream stream, byte[] scratch)
        {
            ReadExact(stream, scratch, 4);
            return BitConverter.ToUInt32(scratch, 0);
        }

        public static float ReadSingle(Stream stream, byte[] scratch)
        {
            ReadExact(stream, scratch, 4);
            return BitConverter.ToSingle(scratch, 0);
        }

        public static byte ReadByteValue(Stream stream, byte[] scratch)
        {
            ReadExact(stream, scratch, 1);
            return scratch[0];
        }

        public static string ReadUtf8(Stream stream, ref byte[] scratch)
        {
            int len = ReadInt32(stream, scratch);
            if (len <= 0)
            {
                return string.Empty;
            }
            if (scratch.Length < len)
            {
                int newCap = scratch.Length;
                while (newCap < len)
                {
                    newCap *= 2;
                }
                scratch = new byte[newCap];
            }
            ReadExact(stream, scratch, len);
            return Encoding.UTF8.GetString(scratch, 0, len);
        }
    }

    public static class LocalizationDatabase
    {
        private static Dictionary<string, string> s_Table;
        private static int s_LoadedCount;

        public static int LoadedCount
        {
            get { return s_LoadedCount; }
        }

        public static bool IsLoaded
        {
            get { return s_Table != null && s_LoadedCount > 0; }
        }

        public static bool Load(string binPath)
        {
            if (s_Table != null)
            {
                return true;
            }
            if (!File.Exists(binPath))
            {
                Main.LogError("Missing localization data file: " + binPath);
                return false;
            }

            DateTime t0 = DateTime.UtcNow;
            byte[] scratch = new byte[65536];

            using (FileStream fs = new FileStream(binPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (GZipStream gz = new GZipStream(fs, CompressionMode.Decompress))
            {
                BinaryStreamUtil.ReadExact(gz, scratch, 4);
                string magic = Encoding.ASCII.GetString(scratch, 0, 4);
                if (magic != "VIS1")
                {
                    throw new InvalidDataException("Invalid vi_strings.bin magic: " + magic);
                }

                int version = BinaryStreamUtil.ReadInt32(gz, scratch);
                if (version != 1)
                {
                    throw new InvalidDataException("Unsupported vi_strings.bin version: " + version);
                }

                int count = BinaryStreamUtil.ReadInt32(gz, scratch);
                Dictionary<string, string> dict = new Dictionary<string, string>(count + 16, StringComparer.Ordinal);

                for (int i = 0; i < count; i++)
                {
                    string key = BinaryStreamUtil.ReadUtf8(gz, ref scratch);
                    string val = BinaryStreamUtil.ReadUtf8(gz, ref scratch);
                    dict[key] = val;
                }

                s_Table = dict;
                s_LoadedCount = dict.Count;
            }

            double ms = (DateTime.UtcNow - t0).TotalMilliseconds;
            Main.Log(string.Format("Loaded {0} Vietnamese strings ({1}) in {2:F0} ms.", s_LoadedCount, ModConstants.SelfId, ms));
            return true;
        }

        public static bool TryGet(string key, out string text)
        {
            text = null;
            if (key == null || s_Table == null)
            {
                return false;
            }
            return s_Table.TryGetValue(key, out text) && text != null;
        }
    }
}
