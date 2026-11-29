using System;
using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;

#if VIETHOA_50
namespace RogueTraderVietHoa50
#else
namespace RogueTraderVietHoa100
#endif
{
    public static class HarmonyPatches
    {
        private static Harmony s_Harmony;
        private static PropertyInfo s_LocPackLocaleProp;
        private static int s_SoundLocaleValue = 8;
        private static bool s_HasSoundLocale;

        public static Assembly FindAssembly(string simpleName)
        {
            Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < asms.Length; i++)
            {
                AssemblyName an = asms[i].GetName();
                if (an != null && string.Equals(an.Name, simpleName, StringComparison.OrdinalIgnoreCase))
                {
                    return asms[i];
                }
            }
            try
            {
                return Assembly.Load(simpleName);
            }
            catch
            {
                return null;
            }
        }

        public static Type FindTypeAcrossAssemblies(string fullTypeName)
        {
            Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < asms.Length; i++)
            {
                try
                {
                    Type t = asms[i].GetType(fullTypeName, false);
                    if (t != null)
                    {
                        return t;
                    }
                }
                catch
                {
                }
            }
            return null;
        }

        public static void ApplyAll(string harmonyId, bool installFontHooks)
        {
            if (s_Harmony != null)
            {
                return;
            }

            s_Harmony = new Harmony(harmonyId);
            Assembly codeAsm = FindAssembly("Code");
            Assembly locSharedAsm = FindAssembly("LocalizationShared");
            Assembly locEnumAsm = FindAssembly("Kingmaker.Localization.Enums");

            PatchLocalization(locSharedAsm, locEnumAsm);
            if (installFontHooks)
            {
                PatchTMPFontLifecycle();
            }
            PatchGameStarterAndLoadingLogo(codeAsm, installFontHooks);
            PatchMainMenuIntro(codeAsm);
        }

        private static void PatchLocalization(Assembly locSharedAsm, Assembly locEnumAsm)
        {
            try
            {
                Type localeEnum = locEnumAsm != null
                    ? locEnumAsm.GetType("Kingmaker.Localization.Enums.Locale", false)
                    : FindTypeAcrossAssemblies("Kingmaker.Localization.Enums.Locale");
                if (localeEnum != null && localeEnum.IsEnum)
                {
                    try
                    {
                        object soundVal = Enum.Parse(localeEnum, "Sound", true);
                        s_SoundLocaleValue = Convert.ToInt32(soundVal);
                        s_HasSoundLocale = true;
                    }
                    catch
                    {
                        s_SoundLocaleValue = 8;
                        s_HasSoundLocale = true;
                    }
                }

                Type locPackType = locSharedAsm != null
                    ? locSharedAsm.GetType("Kingmaker.Localization.Shared.LocalizationPack", false)
                    : FindTypeAcrossAssemblies("Kingmaker.Localization.Shared.LocalizationPack");
                if (locPackType == null)
                {
                    Main.LogError("Could not find Kingmaker.Localization.Shared.LocalizationPack!");
                    return;
                }

                s_LocPackLocaleProp = locPackType.GetProperty("Locale", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                MethodInfo[] methods = locPackType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                MethodInfo tryGetPre = typeof(HarmonyPatches).GetMethod("LocalizationPack_TryGetText_Prefix", BindingFlags.Static | BindingFlags.NonPublic);
                MethodInfo getPre = typeof(HarmonyPatches).GetMethod("LocalizationPack_GetText_Prefix", BindingFlags.Static | BindingFlags.NonPublic);
                int patchedTryGet = 0;
                int patchedGet = 0;

                for (int i = 0; i < methods.Length; i++)
                {
                    MethodInfo m = methods[i];
                    if (m.Name == "TryGetText" && m.ReturnType == typeof(bool))
                    {
                        ParameterInfo[] ps = m.GetParameters();
                        if (ps.Length >= 2 && ps[0].ParameterType == typeof(string) && ps[1].ParameterType.IsByRef)
                        {
                            s_Harmony.Patch(m, new HarmonyMethod(tryGetPre), null, null, null);
                            patchedTryGet++;
                        }
                    }
                    else if (m.Name == "GetText" && m.ReturnType == typeof(string))
                    {
                        ParameterInfo[] ps = m.GetParameters();
                        if (ps.Length >= 1 && ps[0].ParameterType == typeof(string))
                        {
                            s_Harmony.Patch(m, new HarmonyMethod(getPre), null, null, null);
                            patchedGet++;
                        }
                    }
                }

                Main.Log(string.Format("Patched LocalizationPack (TryGetText={0}, GetText={1}).", patchedTryGet, patchedGet));
            }
            catch (Exception ex)
            {
                Main.LogError("Failed patching LocalizationPack: " + ex);
            }
        }

        private static void PatchTMPFontLifecycle()
        {
            try
            {
                Type faType = typeof(TMP_FontAsset);
                BindingFlags bf = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
                BindingFlags bfStatic = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

                MethodInfo faAwake = faType.GetMethod("Awake", bf, null, Type.EmptyTypes, null);
                if (faAwake != null)
                {
                    MethodInfo post = typeof(HarmonyPatches).GetMethod("TMP_FontAsset_Awake_Postfix", BindingFlags.Static | BindingFlags.NonPublic);
                    s_Harmony.Patch(faAwake, null, new HarmonyMethod(post), null, null);
                }

                MethodInfo faReadDef = faType.GetMethod("ReadFontAssetDefinition", bf, null, Type.EmptyTypes, null);
                if (faReadDef != null)
                {
                    MethodInfo pre = typeof(HarmonyPatches).GetMethod("TMP_FontAsset_ReadDef_Prefix", BindingFlags.Static | BindingFlags.NonPublic);
                    s_Harmony.Patch(faReadDef, new HarmonyMethod(pre), null, null, null);
                }

                MethodInfo loadFontPre = typeof(HarmonyPatches).GetMethod("TMP_Text_LoadFontAsset_Prefix", BindingFlags.Static | BindingFlags.NonPublic);
                MethodInfo textSyncPost = typeof(HarmonyPatches).GetMethod("TMP_Text_Sync_Postfix", BindingFlags.Static | BindingFlags.NonPublic);
                MethodInfo setMatPre = typeof(HarmonyPatches).GetMethod("TMP_Text_SetSharedMaterial_Prefix", BindingFlags.Static | BindingFlags.NonPublic);
                MethodInfo uguiUpdateMatPre = typeof(HarmonyPatches).GetMethod("TextMeshProUGUI_UpdateMaterial_Prefix", BindingFlags.Static | BindingFlags.NonPublic);

                Type uguiType = typeof(TextMeshProUGUI);
                MethodInfo uguiLoadFont = uguiType.GetMethod("LoadFontAsset", bf, null, Type.EmptyTypes, null);
                if (uguiLoadFont != null)
                {
                    s_Harmony.Patch(uguiLoadFont, new HarmonyMethod(loadFontPre), new HarmonyMethod(textSyncPost), null, null);
                }
                MethodInfo uguiSetMat = uguiType.GetMethod("SetSharedMaterial", bf, null, new Type[] { typeof(Material) }, null);
                if (uguiSetMat != null)
                {
                    s_Harmony.Patch(uguiSetMat, new HarmonyMethod(setMatPre), new HarmonyMethod(textSyncPost), null, null);
                }
                MethodInfo uguiOnEnable = uguiType.GetMethod("OnEnable", bf, null, Type.EmptyTypes, null);
                if (uguiOnEnable != null)
                {
                    s_Harmony.Patch(uguiOnEnable, new HarmonyMethod(loadFontPre), new HarmonyMethod(textSyncPost), null, null);
                }
                MethodInfo uguiUpdateMat = uguiType.GetMethod("UpdateMaterial", bf, null, Type.EmptyTypes, null);
                if (uguiUpdateMat != null)
                {
                    s_Harmony.Patch(uguiUpdateMat, new HarmonyMethod(uguiUpdateMatPre), null, null, null);
                }

                Type tmp3dType = typeof(TextMeshPro);
                MethodInfo tmp3dUpdateMatPre = typeof(HarmonyPatches).GetMethod("TextMeshPro_UpdateMaterial_Prefix", BindingFlags.Static | BindingFlags.NonPublic);
                MethodInfo tmp3dLoadFont = tmp3dType.GetMethod("LoadFontAsset", bf, null, Type.EmptyTypes, null);
                if (tmp3dLoadFont != null)
                {
                    s_Harmony.Patch(tmp3dLoadFont, new HarmonyMethod(loadFontPre), new HarmonyMethod(textSyncPost), null, null);
                }
                MethodInfo tmp3dSetMat = tmp3dType.GetMethod("SetSharedMaterial", bf, null, new Type[] { typeof(Material) }, null);
                if (tmp3dSetMat != null)
                {
                    s_Harmony.Patch(tmp3dSetMat, new HarmonyMethod(setMatPre), new HarmonyMethod(textSyncPost), null, null);
                }
                MethodInfo tmp3dOnEnable = tmp3dType.GetMethod("OnEnable", bf, null, Type.EmptyTypes, null);
                if (tmp3dOnEnable != null)
                {
                    s_Harmony.Patch(tmp3dOnEnable, new HarmonyMethod(loadFontPre), new HarmonyMethod(textSyncPost), null, null);
                }
                MethodInfo tmp3dUpdateMat = tmp3dType.GetMethod("UpdateMaterial", bf, null, Type.EmptyTypes, null);
                if (tmp3dUpdateMat != null)
                {
                    s_Harmony.Patch(tmp3dUpdateMat, new HarmonyMethod(tmp3dUpdateMatPre), null, null, null);
                }

                Type subUiType = typeof(TMP_SubMeshUI);
                MethodInfo subUpdateMatPre = typeof(HarmonyPatches).GetMethod("TMP_SubMeshUI_UpdateMaterial_Prefix", BindingFlags.Static | BindingFlags.NonPublic);
                MethodInfo subOnEnablePost = typeof(HarmonyPatches).GetMethod("TMP_SubMeshUI_OnEnable_Postfix", BindingFlags.Static | BindingFlags.NonPublic);
                MethodInfo subUpdateMat = subUiType.GetMethod("UpdateMaterial", bf, null, Type.EmptyTypes, null);
                if (subUpdateMat != null)
                {
                    s_Harmony.Patch(subUpdateMat, new HarmonyMethod(subUpdateMatPre), null, null, null);
                }
                MethodInfo subOnEnable = subUiType.GetMethod("OnEnable", bf, null, Type.EmptyTypes, null);
                if (subOnEnable != null)
                {
                    s_Harmony.Patch(subOnEnable, null, new HarmonyMethod(subOnEnablePost), null, null);
                }

                Type sub3dType = typeof(TMP_SubMesh);
                MethodInfo sub3dUpdateMatPre = typeof(HarmonyPatches).GetMethod("TMP_SubMesh_UpdateMaterial_Prefix", BindingFlags.Static | BindingFlags.NonPublic);
                MethodInfo sub3dOnEnablePost = typeof(HarmonyPatches).GetMethod("TMP_SubMesh_OnEnable_Postfix", BindingFlags.Static | BindingFlags.NonPublic);
                MethodInfo sub3dUpdateMat = sub3dType.GetMethod("UpdateMaterial", bf, null, Type.EmptyTypes, null);
                if (sub3dUpdateMat != null)
                {
                    s_Harmony.Patch(sub3dUpdateMat, new HarmonyMethod(sub3dUpdateMatPre), null, null, null);
                }
                MethodInfo sub3dOnEnable = sub3dType.GetMethod("OnEnable", bf, null, Type.EmptyTypes, null);
                if (sub3dOnEnable != null)
                {
                    s_Harmony.Patch(sub3dOnEnable, null, new HarmonyMethod(sub3dOnEnablePost), null, null);
                }

                Type matMgrType = typeof(TMP_MaterialManager);
                MethodInfo getFallback = matMgrType.GetMethod("GetFallbackMaterial", bfStatic, null, new Type[] { typeof(TMP_FontAsset), typeof(Material), typeof(int) }, null);
                if (getFallback != null)
                {
                    MethodInfo fbPre = typeof(HarmonyPatches).GetMethod("TMP_MaterialManager_GetFallback_Prefix", BindingFlags.Static | BindingFlags.NonPublic);
                    MethodInfo fbPost = typeof(HarmonyPatches).GetMethod("TMP_MaterialManager_GetFallback_Postfix", BindingFlags.Static | BindingFlags.NonPublic);
                    s_Harmony.Patch(getFallback, new HarmonyMethod(fbPre), new HarmonyMethod(fbPost), null, null);
                }
                MethodInfo getFallback2 = matMgrType.GetMethod("GetFallbackMaterial", bfStatic, null, new Type[] { typeof(Material), typeof(Material) }, null);
                if (getFallback2 != null)
                {
                    MethodInfo fb2Pre = typeof(HarmonyPatches).GetMethod("TMP_MaterialManager_GetFallback2_Prefix", BindingFlags.Static | BindingFlags.NonPublic);
                    MethodInfo fb2Post = typeof(HarmonyPatches).GetMethod("TMP_MaterialManager_GetFallback2_Postfix", BindingFlags.Static | BindingFlags.NonPublic);
                    s_Harmony.Patch(getFallback2, new HarmonyMethod(fb2Pre), new HarmonyMethod(fb2Post), null, null);
                }
                MethodInfo getStencil = matMgrType.GetMethod("GetStencilMaterial", bfStatic, null, new Type[] { typeof(Material), typeof(int) }, null);
                if (getStencil != null)
                {
                    MethodInfo stPost = typeof(HarmonyPatches).GetMethod("TMP_MaterialManager_GetStencil_Postfix", BindingFlags.Static | BindingFlags.NonPublic);
                    s_Harmony.Patch(getStencil, null, new HarmonyMethod(stPost), null, null);
                }

                Main.Log("Patched TMP_FontAsset, TextMeshProUGUI, TextMeshPro, TMP_SubMeshUI, TMP_SubMesh & TMP_MaterialManager hooks.");
            }
            catch (Exception ex)
            {
                Main.LogWarning("PatchTMPFontLifecycle warning: " + ex.Message);
            }
        }

        private static void PatchGameStarterAndLoadingLogo(Assembly codeAsm, bool installFontHooks)
        {
            if (codeAsm == null)
            {
                return;
            }
            try
            {
                BindingFlags bf = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                MethodInfo logoPost = typeof(HarmonyPatches).GetMethod("GameStarter_Logo_Postfix", BindingFlags.Static | BindingFlags.NonPublic);

                Type gsType = codeAsm.GetType("Kingmaker.GameStarter", false);
                if (gsType != null)
                {
                    MethodInfo awake = gsType.GetMethod("Awake", bf, null, Type.EmptyTypes, null);
                    if (awake != null)
                    {
                        s_Harmony.Patch(awake, null, new HarmonyMethod(logoPost), null, null);
                    }
                    MethodInfo startGame = gsType.GetMethod("StartGame", bf, null, Type.EmptyTypes, null);
                    if (startGame != null)
                    {
                        s_Harmony.Patch(startGame, null, new HarmonyMethod(logoPost), null, null);
                    }
                    if (installFontHooks)
                    {
                        MethodInfo fixTmp = gsType.GetMethod("FixTMPAssets", bf, null, Type.EmptyTypes, null);
                        if (fixTmp != null)
                        {
                            MethodInfo fixPost = typeof(HarmonyPatches).GetMethod("GameStarter_FixTMPAssets_Postfix", BindingFlags.Static | BindingFlags.NonPublic);
                            s_Harmony.Patch(fixTmp, null, new HarmonyMethod(fixPost), null, null);
                        }
                    }
                }

                Type mmlsType = codeAsm.GetType("Kingmaker.UI.Legacy.MainMenuUI.MainMenuLoadingScreen", false);
                if (mmlsType != null)
                {
                    MethodInfo onEnable = mmlsType.GetMethod("OnEnable", bf, null, Type.EmptyTypes, null);
                    if (onEnable != null)
                    {
                        s_Harmony.Patch(onEnable, null, new HarmonyMethod(logoPost), null, null);
                    }
                    MethodInfo showLogo = mmlsType.GetMethod("ShowLogo", bf, null, Type.EmptyTypes, null);
                    if (showLogo != null)
                    {
                        s_Harmony.Patch(showLogo, null, new HarmonyMethod(logoPost), null, null);
                    }
                }

                Main.Log("Patched Kingmaker.GameStarter & MainMenuLoadingScreen (Boot Logo & FixTMPAssets).");
            }
            catch (Exception ex)
            {
                Main.LogWarning("PatchGameStarterAndLoadingLogo warning: " + ex.Message);
            }
        }

        private static void PatchMainMenuIntro(Assembly codeAsm)
        {
            if (codeAsm == null)
            {
                return;
            }
            try
            {
                Type sideBarVmType = codeAsm.GetType("Kingmaker.Code.UI.MVVM.VM.MainMenu.MainMenuSideBarVM", false);
                if (sideBarVmType == null)
                {
                    return;
                }

                MethodInfo getIntro = sideBarVmType.GetMethod(
                    "GetIntroductoryText",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                    null,
                    new Type[] { typeof(Action<string>) },
                    null
                );
                if (getIntro != null)
                {
                    MethodInfo pre = typeof(HarmonyPatches).GetMethod("MainMenuSideBarVM_GetIntroductoryText_Prefix", BindingFlags.Static | BindingFlags.NonPublic);
                    s_Harmony.Patch(getIntro, new HarmonyMethod(pre), null, null, null);
                    Main.Log("Patched MainMenuSideBarVM.GetIntroductoryText.");
                }
            }
            catch (Exception ex)
            {
                Main.LogWarning("PatchMainMenuIntro warning: " + ex.Message);
            }
        }

        private static bool IsSoundPack(object locPack)
        {
            if (locPack == null || s_LocPackLocaleProp == null)
            {
                return false;
            }
            try
            {
                object locVal = s_LocPackLocaleProp.GetValue(locPack, null);
                if (locVal == null)
                {
                    return false;
                }
                if (s_HasSoundLocale)
                {
                    return Convert.ToInt32(locVal) == s_SoundLocaleValue;
                }
                return string.Equals(locVal.ToString(), "Sound", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static bool LocalizationPack_TryGetText_Prefix(object __instance, string __0, ref string __1, ref bool __result)
        {
            if (!Main.IsModEnabled || string.IsNullOrEmpty(__0))
            {
                return true;
            }
            if (IsSoundPack(__instance))
            {
                return true;
            }

            string vi;
            if (LocalizationDatabase.TryGet(__0, out vi))
            {
                __1 = vi;
                __result = true;
                return false;
            }
            return true;
        }

        private static bool LocalizationPack_GetText_Prefix(object __instance, string __0, ref string __result)
        {
            if (!Main.IsModEnabled || string.IsNullOrEmpty(__0))
            {
                return true;
            }
            if (IsSoundPack(__instance))
            {
                return true;
            }

            string vi;
            if (LocalizationDatabase.TryGet(__0, out vi))
            {
                __result = vi;
                return false;
            }
            return true;
        }

        private static void TMP_FontAsset_Awake_Postfix(TMP_FontAsset __instance)
        {
            if (Main.IsFontOwner && !FontPatcher.IsReadingDefinition && __instance != null)
            {
                FontPatcher.PatchFontAsset(__instance);
            }
        }

        private static void TMP_FontAsset_ReadDef_Prefix(TMP_FontAsset __instance)
        {
            if (Main.IsFontOwner && !FontPatcher.IsReadingDefinition && __instance != null)
            {
                FontPatcher.PatchFontAsset(__instance);
            }
        }

        private static void TMP_Text_LoadFontAsset_Prefix(TMP_Text __instance)
        {
            if (Main.IsFontOwner && __instance != null)
            {
                FontPatcher.PreSyncTextComponent(__instance);
            }
        }

        private static void TMP_Text_SetSharedMaterial_Prefix(TMP_Text __instance, Material __0)
        {
            if (Main.IsFontOwner && __0 != null)
            {
                FontPatcher.PreSyncSharedMaterial(__instance, __0);
            }
        }

        private static void TMP_Text_Sync_Postfix(TMP_Text __instance)
        {
            if (Main.IsFontOwner && __instance != null)
            {
                FontPatcher.SyncTextComponent(__instance, false);
            }
        }

        private static void TextMeshProUGUI_UpdateMaterial_Prefix(TextMeshProUGUI __instance)
        {
            if (Main.IsFontOwner && __instance != null)
            {
                FontPatcher.EnsureUGUIReadyForUpdateMaterial(__instance);
            }
        }

        private static void TextMeshPro_UpdateMaterial_Prefix(TextMeshPro __instance)
        {
            if (Main.IsFontOwner && __instance != null)
            {
                FontPatcher.EnsureTextMeshPro3DReadyForUpdateMaterial(__instance);
            }
        }

        private static void TMP_SubMeshUI_UpdateMaterial_Prefix(TMP_SubMeshUI __instance)
        {
            if (Main.IsFontOwner && __instance != null)
            {
                FontPatcher.SyncSubMeshUI(__instance, false);
            }
        }

        private static void TMP_SubMeshUI_OnEnable_Postfix(TMP_SubMeshUI __instance)
        {
            if (Main.IsFontOwner && __instance != null)
            {
                FontPatcher.SyncSubMeshUI(__instance, true);
            }
        }

        private static void TMP_SubMesh_UpdateMaterial_Prefix(TMP_SubMesh __instance)
        {
            if (Main.IsFontOwner && __instance != null)
            {
                FontPatcher.SyncSubMesh3D(__instance, false);
            }
        }

        private static void TMP_SubMesh_OnEnable_Postfix(TMP_SubMesh __instance)
        {
            if (Main.IsFontOwner && __instance != null)
            {
                FontPatcher.SyncSubMesh3D(__instance, true);
            }
        }

        private static bool TMP_MaterialManager_GetFallback_Prefix(TMP_FontAsset __0, Material __1, int __2, ref Material __result)
        {
            if (Main.IsFontOwner && __0 != null)
            {
                FontPatcher.PatchFontAsset(__0);
            }
            if (__1 == null)
            {
                __result = __0 != null ? __0.material : null;
                return false;
            }
            if (__0 == null || __0.atlasTextures == null || __2 < 0 || __2 >= __0.atlasTextures.Length || __0.atlasTextures[__2] == null)
            {
                __result = __1;
                return false;
            }
            return true;
        }

        private static void TMP_MaterialManager_GetFallback_Postfix(TMP_FontAsset __0, Material __result)
        {
            if (Main.IsFontOwner && __0 != null && __result != null)
            {
                FontPatcher.FontDef def = FontPatcher.ResolveDefForFont(__0);
                if (def != null)
                {
                    FontPatcher.PatchMaterial(__result, def);
                }
            }
        }

        private static bool TMP_MaterialManager_GetFallback2_Prefix(Material __0, Material __1, ref Material __result)
        {
            if (Main.IsFontOwner)
            {
                if (__0 != null)
                {
                    FontPatcher.FontDef def0 = FontPatcher.ResolveDefForMaterial(__0);
                    if (def0 != null)
                    {
                        FontPatcher.PatchMaterial(__0, def0);
                    }
                }
                if (__1 != null)
                {
                    FontPatcher.FontDef def1 = FontPatcher.ResolveDefForMaterial(__1);
                    if (def1 != null)
                    {
                        FontPatcher.PatchMaterial(__1, def1);
                    }
                }
            }
            if (__0 == null)
            {
                __result = __1;
                return false;
            }
            if (__1 == null || __1.mainTexture == null)
            {
                __result = __0;
                return false;
            }
            return true;
        }

        private static void TMP_MaterialManager_GetFallback2_Postfix(Material __0, Material __1, Material __result)
        {
            if (Main.IsFontOwner && __result != null)
            {
                FontPatcher.FontDef def = __1 != null ? FontPatcher.ResolveDefForMaterial(__1) : null;
                if (def == null)
                {
                    def = FontPatcher.ResolveDefForMaterial(__result);
                }
                if (def != null)
                {
                    FontPatcher.PatchMaterial(__result, def);
                }
            }
        }

        private static void TMP_MaterialManager_GetStencil_Postfix(Material __0, Material __result)
        {
            if (Main.IsFontOwner && __0 != null && __result != null)
            {
                FontPatcher.FontDef def = FontPatcher.ResolveDefForMaterial(__0);
                if (def != null)
                {
                    FontPatcher.PatchMaterial(__result, def);
                }
            }
        }

        private static void GameStarter_Logo_Postfix()
        {
            BootAndMenuHelper.ScanAndApplyBootLogo();
            if (Main.IsFontOwner)
            {
                FontPatcher.PatchAllLoadedFontsAndMaterials(false);
            }
        }

        private static void GameStarter_FixTMPAssets_Postfix()
        {
            if (Main.IsFontOwner)
            {
                FontPatcher.HandlePostFixTMPAssets();
            }
        }

        private static bool MainMenuSideBarVM_GetIntroductoryText_Prefix(Action<string> __0)
        {
            if (!Main.IsModEnabled || __0 == null)
            {
                return true;
            }
            try
            {
                __0(BootAndMenuHelper.GetDesiredIntroText());
                return false;
            }
            catch
            {
                return true;
            }
        }
    }
}
