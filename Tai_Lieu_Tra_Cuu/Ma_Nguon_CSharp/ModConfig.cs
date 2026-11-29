using System;
using System.IO;
using System.Text;

#if VIETHOA_50
namespace RogueTraderVietHoa50
#else
namespace RogueTraderVietHoa100
#endif
{
    internal static class ModConstants
    {
#if VIETHOA_50
        public const string SelfId = "VietHoa_50";
        public const string PeerId = "VietHoa_100";
        public const bool IsMode50 = true;
        public const string ModeTitle = "Bản Dịch 50% (Giữ nguyên tên Kỹ năng, Archetype, Trang bị & Địa danh tiếng Anh)";
#else
        public const string SelfId = "VietHoa_100";
        public const string PeerId = "VietHoa_50";
        public const bool IsMode50 = false;
        public const string ModeTitle = "Bản Dịch 100% (Thuần Việt trọn vẹn cốt truyện, kỹ năng, trang bị & địa danh)";
#endif
    }

    public class ModConfig
    {
        public bool EnableBootLogo;
        public bool EnableMainMenuNotice;

        public ModConfig()
        {
            this.EnableBootLogo = true;
            this.EnableMainMenuNotice = true;
        }

        public static ModConfig Load(string modDir)
        {
            ModConfig cfg = new ModConfig();
            try
            {
                string path = Path.Combine(modDir, "VietHoaSettings.cfg");
                if (!File.Exists(path))
                {
                    return cfg;
                }

                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (line.Length == 0 || line.StartsWith("#"))
                    {
                        continue;
                    }
                    int eq = line.IndexOf('=');
                    if (eq <= 0)
                    {
                        continue;
                    }
                    string k = line.Substring(0, eq).Trim();
                    string v = line.Substring(eq + 1).Trim();
                    if (string.Equals(k, "EnableBootLogo", StringComparison.OrdinalIgnoreCase))
                    {
                        bool b;
                        if (bool.TryParse(v, out b))
                        {
                            cfg.EnableBootLogo = b;
                        }
                    }
                    else if (string.Equals(k, "EnableMainMenuNotice", StringComparison.OrdinalIgnoreCase))
                    {
                        bool b;
                        if (bool.TryParse(v, out b))
                        {
                            cfg.EnableMainMenuNotice = b;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Main.LogWarning("Could not read VietHoaSettings.cfg, using defaults: " + ex.Message);
            }
            return cfg;
        }

        public void Save(string modDir)
        {
            try
            {
                string path = Path.Combine(modDir, "VietHoaSettings.cfg");
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("# Cau hinh Mod Viet Hoa Warhammer 40,000: Rogue Trader (VNT93)");
                sb.AppendLine("EnableBootLogo=" + this.EnableBootLogo.ToString());
                sb.AppendLine("EnableMainMenuNotice=" + this.EnableMainMenuNotice.ToString());
                File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Main.LogWarning("Could not save VietHoaSettings.cfg: " + ex.Message);
            }
        }
    }
}
