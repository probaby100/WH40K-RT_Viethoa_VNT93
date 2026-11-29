using System;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#if VIETHOA_50
namespace RogueTraderVietHoa50
#else
namespace RogueTraderVietHoa100
#endif
{
    public static class BootAndMenuHelper
    {
        private const string SharedOrigBootSpriteKey = "VNT93_RT_OrigBootSprite";
        private const string SharedOrigGlitchSpriteKey = "VNT93_RT_OrigGlitchSprite";
        private const string SharedCustomBootSpriteKey = "VNT93_RT_CustomBootSprite";
        private const string SharedCustomGlitchSpriteKey = "VNT93_RT_CustomGlitchSprite";
        private const string SharedBootLogoAppliedKey = "VNT93_RT_BootLogoApplied";

        private const string CustomBootSpriteName = "UI_Logo_RT_VietHoa_Sprite";
        private const string CustomGlitchSpriteName = "UI_Logo_RT_Glitch_VietHoa_Sprite";

        public const string DefaultIntroVietnamese =
            "Lãnh chúa Thuyền trưởng!\n\n" +
            "Những thế giới bị lãng quên từ lâu, đầy rẫy hiểm nguy khôn lường, kẻ thù tàn bạo và bí ẩn cổ xưa đang chờ đợi người! " +
            "Hãy mang lời phán của Hoàng Đế đến khắp Vùng Koronus — hoặc gục ngã trên con đường ấy.";

        public const string NoticeMode100 =
            "<b>Chào mừng Lãnh chúa Thuyền trưởng đến với bản Việt hóa Warhammer 40,000: Rogue Trader!</b>\n\n" +
            "Đang bật: <b>Bản Dịch 100% (Mod UMM)</b> — Việt hóa trọn vẹn cốt truyện, hội thoại, kỹ năng, trang bị và địa danh khắp Vùng Koronus.\n" +
            "<i>Dịch bởi AI - Hiệu chỉnh bởi VNT93. Bản dịch này là miễn phí, nếu bạn trả tiền cho bản dịch này, bạn đã bị lừa.</i>\n" +
            "(Nhấn <b>Ctrl + F10</b> bất kỳ lúc nào để đổi nhanh sang Bản Dịch 50% hoặc tùy chỉnh hiển thị).";

        public const string NoticeMode50 =
            "<b>Chào mừng Lord Captain đến với bản Việt hóa Warhammer 40,000: Rogue Trader!</b>\n\n" +
            "Đang bật: <b>Bản Dịch 50% (Mod UMM)</b> — Việt hóa tự nhiên cốt truyện & hội thoại, giữ nguyên tên Kỹ năng, Archetype, Trang bị & Địa danh tiếng Anh để tiện tra cứu Wiki/Build.\n" +
            "<i>Dịch bởi AI - Hiệu chỉnh bởi VNT93. Bản dịch này là miễn phí, nếu bạn trả tiền cho bản dịch này, bạn đã bị lừa.</i>\n" +
            "(Nhấn <b>Ctrl + F10</b> bất kỳ lúc nào để đổi nhanh sang Bản Dịch 100% hoặc tùy chỉnh hiển thị).";

        private static Sprite s_CustomBootSprite;
        private static Sprite s_CustomGlitchSprite;

        private static Type s_LocMgrType;
        private static FieldInfo s_LocMgrInstanceField;
        private static PropertyInfo s_LocMgrCurrentLocaleProp;
        private static PropertyInfo s_LocMgrCurrentPackProp;
        private static FieldInfo s_LocMgrLocaleChangedField;

        private static MethodInfo s_RaiseLocEventClosedMethod;
        private static Delegate s_InvokeHandleLangChangedDelegate;
        private static MethodInfo s_ILocHandleLangChangedMethod;

        private static FieldInfo FindFieldInHierarchy(Type type, string fieldName)
        {
            BindingFlags bf = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            Type cur = type;
            while (cur != null && cur != typeof(object))
            {
                FieldInfo fi = cur.GetField(fieldName, bf);
                if (fi != null)
                {
                    return fi;
                }
                cur = cur.BaseType;
            }
            return null;
        }

        private static MethodInfo FindMethodInHierarchy(Type type, string methodName)
        {
            BindingFlags bf = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            Type cur = type;
            while (cur != null && cur != typeof(object))
            {
                MethodInfo mi = cur.GetMethod(methodName, bf, null, Type.EmptyTypes, null);
                if (mi != null)
                {
                    return mi;
                }
                cur = cur.BaseType;
            }
            return null;
        }

        private static Sprite LoadPngSprite(string pngPath, string texName, string spriteName)
        {
            if (!File.Exists(pngPath))
            {
                return null;
            }
            byte[] pngBytes = File.ReadAllBytes(pngPath);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false, false);
            if (!ImageConversion.LoadImage(tex, pngBytes, false))
            {
                return null;
            }
            tex.name = texName;
            tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            Sprite sp = Sprite.Create(
                tex,
                new Rect(0f, 0f, (float)tex.width, (float)tex.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0u,
                SpriteMeshType.FullRect
            );
            sp.name = spriteName;
            sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return sp;
        }

        private static void InvokeHandlerCallback<T>(T handler)
        {
            if (handler != null && s_ILocHandleLangChangedMethod != null)
            {
                try
                {
                    s_ILocHandleLangChangedMethod.Invoke(handler, null);
                }
                catch
                {
                }
            }
        }

        public static void Init(string logoPngPath, string glitchPngPath)
        {
            try
            {
                Assembly gcAsm = HarmonyPatches.FindAssembly("RogueTrader.GameCore");
                if (gcAsm != null)
                {
                    s_LocMgrType = gcAsm.GetType("Kingmaker.Localization.LocalizationManager", false);
                    if (s_LocMgrType != null)
                    {
                        BindingFlags sbf = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
                        BindingFlags ibf = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                        s_LocMgrInstanceField = s_LocMgrType.GetField("Instance", sbf);
                        s_LocMgrCurrentLocaleProp = s_LocMgrType.GetProperty("CurrentLocale", ibf);
                        s_LocMgrCurrentPackProp = s_LocMgrType.GetProperty("CurrentPack", ibf);
                        s_LocMgrLocaleChangedField = s_LocMgrType.GetField("LocaleChanged", ibf);
                    }
                }

                Assembly psInterfacesAsm = HarmonyPatches.FindAssembly("Kingmaker.PubSubSystem.Core.Interfaces");
                Assembly codeAsm = HarmonyPatches.FindAssembly("Code");
                Type iLocType = psInterfacesAsm != null ? psInterfacesAsm.GetType("Kingmaker.PubSubSystem.Core.Interfaces.ILocalizationHandler", false) : null;
                if (iLocType != null)
                {
                    s_ILocHandleLangChangedMethod = iLocType.GetMethod("HandleLanguageChanged", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    Type eventBusType = HarmonyPatches.FindTypeAcrossAssemblies("Kingmaker.PubSubSystem.Core.EventBus");
                    if (eventBusType != null && s_ILocHandleLangChangedMethod != null)
                    {
                        MethodInfo[] methods = eventBusType.GetMethods(BindingFlags.Static | BindingFlags.Public);
                        for (int i = 0; i < methods.Length; i++)
                        {
                            MethodInfo m = methods[i];
                            if (m.Name == "RaiseEvent" && m.IsGenericMethodDefinition && m.GetGenericArguments().Length == 1)
                            {
                                ParameterInfo[] ps = m.GetParameters();
                                if (ps.Length == 2 && ps[1].ParameterType == typeof(bool))
                                {
                                    s_RaiseLocEventClosedMethod = m.MakeGenericMethod(new Type[] { iLocType });
                                    MethodInfo openCb = typeof(BootAndMenuHelper).GetMethod("InvokeHandlerCallback", BindingFlags.Static | BindingFlags.NonPublic);
                                    MethodInfo closedCb = openCb.MakeGenericMethod(new Type[] { iLocType });
                                    Type actionType = typeof(Action<>).MakeGenericType(new Type[] { iLocType });
                                    s_InvokeHandleLangChangedDelegate = Delegate.CreateDelegate(actionType, closedCb);
                                    break;
                                }
                            }
                        }
                    }
                }
                if (codeAsm == null) { }

                Sprite sharedBoot = AppDomain.CurrentDomain.GetData(SharedCustomBootSpriteKey) as Sprite;
                Sprite sharedGlitch = AppDomain.CurrentDomain.GetData(SharedCustomGlitchSpriteKey) as Sprite;
                if (sharedBoot != null)
                {
                    s_CustomBootSprite = sharedBoot;
                }
                else
                {
                    s_CustomBootSprite = LoadPngSprite(logoPngPath, "UI_Logo_RT_VietHoa_VNT93", CustomBootSpriteName);
                    if (s_CustomBootSprite != null)
                    {
                        AppDomain.CurrentDomain.SetData(SharedCustomBootSpriteKey, s_CustomBootSprite);
                    }
                }

                if (sharedGlitch != null)
                {
                    s_CustomGlitchSprite = sharedGlitch;
                }
                else
                {
                    s_CustomGlitchSprite = LoadPngSprite(glitchPngPath, "UI_Logo_RT_Glitch_VietHoa_VNT93", CustomGlitchSpriteName);
                    if (s_CustomGlitchSprite != null)
                    {
                        AppDomain.CurrentDomain.SetData(SharedCustomGlitchSpriteKey, s_CustomGlitchSprite);
                    }
                }
            }
            catch (Exception ex)
            {
                Main.LogWarning("BootAndMenuHelper.Init warning: " + ex.Message);
            }
        }

        private static bool GetSharedBootLogoApplied()
        {
            try
            {
                object val = AppDomain.CurrentDomain.GetData(SharedBootLogoAppliedKey);
                return val is bool && (bool)val;
            }
            catch
            {
                return false;
            }
        }

        private static void SetSharedBootLogoApplied(bool value)
        {
            try
            {
                AppDomain.CurrentDomain.SetData(SharedBootLogoAppliedKey, value);
            }
            catch
            {
            }
        }

        public static void ScanAndApplyBootLogo()
        {
            if (s_CustomBootSprite == null)
            {
                return;
            }

            try
            {
                bool shouldShowCustom = Main.IsModEnabled && Main.Settings != null && Main.Settings.EnableBootLogo;
                Image[] images = Resources.FindObjectsOfTypeAll<Image>();
                if (images == null)
                {
                    return;
                }

                Sprite origBoot = AppDomain.CurrentDomain.GetData(SharedOrigBootSpriteKey) as Sprite;
                Sprite origGlitch = AppDomain.CurrentDomain.GetData(SharedOrigGlitchSpriteKey) as Sprite;
                bool anyApplied = false;

                for (int i = 0; i < images.Length; i++)
                {
                    Image img = images[i];
                    if (img == null || img.sprite == null)
                    {
                        continue;
                    }

                    string spName = img.sprite.name;
                    if (string.Equals(spName, "logo_start", StringComparison.Ordinal) ||
                        string.Equals(spName, CustomBootSpriteName, StringComparison.Ordinal))
                    {
                        if (origBoot == null && string.Equals(spName, "logo_start", StringComparison.Ordinal))
                        {
                            origBoot = img.sprite;
                            AppDomain.CurrentDomain.SetData(SharedOrigBootSpriteKey, origBoot);
                        }

                        if (shouldShowCustom)
                        {
                            if (img.sprite != s_CustomBootSprite)
                            {
                                img.sprite = s_CustomBootSprite;
                                img.SetAllDirty();
                            }
                            anyApplied = true;
                        }
                        else if (origBoot != null && img.sprite == s_CustomBootSprite)
                        {
                            img.sprite = origBoot;
                            img.SetAllDirty();
                        }
                    }
                    else if (s_CustomGlitchSprite != null &&
                             (string.Equals(spName, "logo_start_glitch", StringComparison.Ordinal) ||
                              string.Equals(spName, CustomGlitchSpriteName, StringComparison.Ordinal)))
                    {
                        if (origGlitch == null && string.Equals(spName, "logo_start_glitch", StringComparison.Ordinal))
                        {
                            origGlitch = img.sprite;
                            AppDomain.CurrentDomain.SetData(SharedOrigGlitchSpriteKey, origGlitch);
                        }

                        if (shouldShowCustom)
                        {
                            if (img.sprite != s_CustomGlitchSprite)
                            {
                                img.sprite = s_CustomGlitchSprite;
                                img.SetAllDirty();
                            }
                            anyApplied = true;
                        }
                        else if (origGlitch != null && img.sprite == s_CustomGlitchSprite)
                        {
                            img.sprite = origGlitch;
                            img.SetAllDirty();
                        }
                    }
                }

                if (shouldShowCustom && anyApplied)
                {
                    SetSharedBootLogoApplied(true);
                }
                else if (!shouldShowCustom && GetSharedBootLogoApplied())
                {
                    SetSharedBootLogoApplied(false);
                }
            }
            catch (Exception ex)
            {
                Main.LogWarning("ScanAndApplyBootLogo warning: " + ex.Message);
            }
        }

        public static string GetDesiredIntroText()
        {
            if (Main.Settings != null && Main.Settings.EnableMainMenuNotice)
            {
                return ModConstants.IsMode50 ? NoticeMode50 : NoticeMode100;
            }
            return DefaultIntroVietnamese;
        }

        public static void RefreshLiveUI()
        {
            try
            {
                // 1. Trigger LocalizationManager.Instance.LocaleChanged & EventBus.RaiseEvent<ILocalizationHandler>
                if (s_LocMgrInstanceField != null)
                {
                    object locMgr = s_LocMgrInstanceField.GetValue(null);
                    if (locMgr != null && s_LocMgrCurrentPackProp != null && s_LocMgrCurrentPackProp.GetValue(locMgr, null) != null)
                    {
                        if (s_LocMgrLocaleChangedField != null && s_LocMgrCurrentLocaleProp != null)
                        {
                            try
                            {
                                Delegate del = s_LocMgrLocaleChangedField.GetValue(locMgr) as Delegate;
                                object curLoc = s_LocMgrCurrentLocaleProp.GetValue(locMgr, null);
                                if (del != null && curLoc != null)
                                {
                                    del.DynamicInvoke(new object[] { curLoc });
                                }
                            }
                            catch
                            {
                            }
                        }

                        if (s_RaiseLocEventClosedMethod != null && s_InvokeHandleLangChangedDelegate != null)
                        {
                            try
                            {
                                s_RaiseLocEventClosedMethod.Invoke(null, new object[] { s_InvokeHandleLangChangedDelegate, true });
                            }
                            catch
                            {
                            }
                        }
                    }
                }

                // 2. Refresh MainMenuSideBarView Message of the Day / MotivationText live
                MonoBehaviour[] allBehaviours = Resources.FindObjectsOfTypeAll<MonoBehaviour>();
                if (allBehaviours != null)
                {
                    for (int i = 0; i < allBehaviours.Length; i++)
                    {
                        MonoBehaviour mb = allBehaviours[i];
                        if (mb == null || !FontPatcher.IsActiveSceneObject(mb))
                        {
                            continue;
                        }
                        Type t = mb.GetType();
                        if (t.Name.IndexOf("MainMenuSideBar", StringComparison.Ordinal) >= 0)
                        {
                            try
                            {
                                MethodInfo setMsg = FindMethodInHierarchy(t, "SetTextMessageOfTheDay");
                                if (setMsg != null)
                                {
                                    setMsg.Invoke(mb, null);
                                }
                                else if (Main.IsModEnabled)
                                {
                                    FieldInfo motFld = FindFieldInHierarchy(t, "m_MotivationText");
                                    if (motFld != null)
                                    {
                                        TMP_Text motText = motFld.GetValue(mb) as TMP_Text;
                                        if (motText != null)
                                        {
                                            motText.text = GetDesiredIntroText();
                                        }
                                    }
                                }
                            }
                            catch
                            {
                            }
                        }
                    }
                }

                Main.InvokeSharedFontPatch(true);
            }
            catch (Exception ex)
            {
                Main.LogWarning("RefreshLiveUI warning: " + ex.Message);
            }
        }
    }
}
