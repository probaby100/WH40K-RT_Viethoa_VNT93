# Warhammer 40,000: Rogue Trader — Vietnamese Localization UMM Mod (`v1.3.0` Source Code)

- **Author:** AI & VNT93 (100% Free Localization)
- **License:** MIT License
- **Target Engine:** Unity `6000.0.64f1` (*Warhammer 40,000: Rogue Trader* `1.6.x–1.7.x+`, verified on `v1.7.0.2260` DLC4 *Processional of the Damned* — Steam, GOG, Epic Games, Xbox Game Pass PC, Steam Deck)

## Build Instructions (Windows / .NET Framework 4.x `csc.exe` or Roslyn `csc.exe`)

1. Prerequisite DLL references from *Warhammer 40,000: Rogue Trader* (`WH40KRT_Data/Managed/`) and Owlcat's built-in `OwlcatUnityModManager.zip` (`WH40KRT_Data/StreamingAssets/OwlcatUnityModManager.zip` — compiling against Owlcat's `UnityModManager.dll v0.0.0.0` + base game's `Managed/0Harmony.dll v2.2.2.0` ensures 100% compatibility with both **Xbox Game Pass PC** `OwlcatUnityModManager 0.25.0` and **Doorstop UMM `0.33.4.0`**):
   - `mscorlib.dll`, `netstandard.dll`, `System.dll`, `System.Core.dll`
   - `UnityEngine.CoreModule.dll`, `UnityEngine.ImageConversionModule.dll`, `UnityEngine.IMGUIModule.dll`, `UnityEngine.TextRenderingModule.dll`, `UnityEngine.TextCoreFontEngineModule.dll`, `UnityEngine.TextCoreTextEngineModule.dll`, `UnityEngine.UI.dll`, `UnityEngine.UIModule.dll`, `Unity.TextMeshPro.dll`
   - `UnityModManager.dll`, `0Harmony.dll`

> **Note on paths containing commas (`"Warhammer 40,000 Rogue Trader"`):** Microsoft `csc.exe` treats unquoted commas in CLI `/r:` arguments as list separators. When referencing DLLs directly from a folder containing `"40,000"`, put quoted `/r:"..."` lines inside a UTF-8 response file (`@build.rsp`) and pass `/noconfig` on the `csc.exe` command line.

2. Compile `VietHoa_100.dll` (100% Vietnamese mode):
```powershell
$Managed   = "D:\Warhammer 40,000 Rogue Trader\WH40KRT_Data\Managed"
$OwlcatUMM = "C:\path\to\extracted\OwlcatUnityModManager\UnityModManager"
@(
  '/nologo', '/target:library', '/nostdlib+', '/optimize+', '/warnaserror+', '/nowarn:1685', '/langversion:5',
  "/r:`"$Managed\mscorlib.dll`"", "/r:`"$Managed\netstandard.dll`"",
  "/r:`"$Managed\System.dll`"", "/r:`"$Managed\System.Core.dll`"",
  "/r:`"$Managed\UnityEngine.CoreModule.dll`"", "/r:`"$Managed\UnityEngine.ImageConversionModule.dll`"",
  "/r:`"$Managed\UnityEngine.IMGUIModule.dll`"", "/r:`"$Managed\UnityEngine.TextRenderingModule.dll`"",
  "/r:`"$Managed\UnityEngine.TextCoreFontEngineModule.dll`"", "/r:`"$Managed\UnityEngine.TextCoreTextEngineModule.dll`"",
  "/r:`"$Managed\UnityEngine.UI.dll`"", "/r:`"$Managed\UnityEngine.UIModule.dll`"",
  "/r:`"$Managed\Unity.TextMeshPro.dll`"",
  "/r:`"$OwlcatUMM\UnityModManager.dll`"", "/r:`"$Managed\0Harmony.dll`"",
  '/out:"VietHoa_100.dll"',
  '"ModConfig.cs"', '"LocalizationDatabase.cs"', '"FontPatcher.cs"',
  '"BootAndMenuHelper.cs"', '"HarmonyPatches.cs"', '"Main.cs"'
) | Set-Content -Encoding UTF8 build100.rsp
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /noconfig "@build100.rsp"
```

3. Compile `VietHoa_50.dll` (50% Vietnamese / English RPG & 40K terms mode):
Add `'/define:VIETHOA_50'` and change output to `'/out:"VietHoa_50.dll"'`, then run:
```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /noconfig "@build50.rsp"
```
