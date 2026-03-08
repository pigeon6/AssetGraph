using UnityEditor;

using System;
using System.Collections.Generic;

using Model = UnityEngine.AssetGraph.DataModel.Version2;

#pragma warning disable CS0618 // spritesheet is deprecated but ISpriteEditorDataProvider migration requires major refactor

namespace UnityEngine.AssetGraph
{
    [Serializable] 
    [CustomAssetImporterConfigurator(typeof(TextureImporter), "Texture", "setting.png")]
    public class TextureImportSettingsConfigurator : IAssetImporterConfigurator
    {
            [SerializeField] private bool m_overwriteSpriteSheet;

        public void Initialize (ConfigurationOption option)
        {
            m_overwriteSpriteSheet = option.overwriteSpriteSheet;
        }

        public bool IsModified (AssetImporter referenceImporter, AssetImporter importer, BuildTarget target, string group)
        {
            var r = referenceImporter as TextureImporter;
            var t = importer as TextureImporter;
            if (t == null || r == null) {
                throw new AssetGraphException ($"Invalid AssetImporter assigned for {importer.assetPath}");
            }
            return !IsEqual (t, r);
        }

        public void Configure (AssetImporter referenceImporter, AssetImporter importer, BuildTarget target, string group)
        {
            var r = referenceImporter as TextureImporter;
            var t = importer as TextureImporter;
            if (t == null || r == null) {
                throw new AssetGraphException ($"Invalid AssetImporter assigned for {importer.assetPath}");
            }
            OverwriteImportSettings (t, r);
        }

        public void OnInspectorGUI (AssetImporter referenceImporter, BuildTargetGroup target, Action onValueChanged)
        {
            var importer = referenceImporter as TextureImporter;
            if (importer == null) {
                return;
            }

            if (importer.textureType == TextureImporterType.Sprite) {
                using (new EditorGUILayout.VerticalScope (GUI.skin.box)) {
                    GUILayout.Label ("Sprite Settings");
                    GUILayout.Space (4f);
                    var bSpriteSheet = EditorGUILayout.ToggleLeft ("Configure Sprite Mode", m_overwriteSpriteSheet);

                    if (bSpriteSheet != m_overwriteSpriteSheet) {
                        m_overwriteSpriteSheet = bSpriteSheet;
                        onValueChanged ();
                    }
                }
            }
        }

        private bool IsEqual (TextureImporter target, TextureImporter reference)
        {
            // UnityEditor.TextureImporter.textureFormat' is obsolete: 
            // `textureFormat is not longer accessible at the TextureImporter level
            if (target.textureType != reference.textureType)
                return false;

            TextureImporterSettings targetSetting = new TextureImporterSettings ();
            TextureImporterSettings referenceSetting = new TextureImporterSettings ();

            target.ReadTextureSettings (targetSetting);
            reference.ReadTextureSettings (referenceSetting);

            // if m_overwriteSpriteSheet is false, following properties
            // should be ignored
            if (!m_overwriteSpriteSheet) {
                referenceSetting.spriteAlignment = targetSetting.spriteAlignment;
                referenceSetting.spriteBorder = targetSetting.spriteBorder;
                referenceSetting.spriteExtrude = targetSetting.spriteExtrude;
                referenceSetting.spriteMode = targetSetting.spriteMode;
                referenceSetting.spriteMeshType = targetSetting.spriteMeshType;
                referenceSetting.spritePivot = targetSetting.spritePivot;
                referenceSetting.spritePixelsPerUnit = targetSetting.spritePixelsPerUnit;
                referenceSetting.spriteTessellationDetail = targetSetting.spriteTessellationDetail;
            }

            if (!TextureImporterSettings.Equal (targetSetting, referenceSetting)) {
                return false;
            }

            if (target.textureType == TextureImporterType.Sprite) {
                if (m_overwriteSpriteSheet) {
                    if (target.spriteBorder != reference.spriteBorder)
                        return false;
                    if (target.spriteImportMode != reference.spriteImportMode)
                        return false;
                    if (target.spritePivot != reference.spritePivot)
                        return false;
                    if (target.spritePixelsPerUnit != reference.spritePixelsPerUnit)
                        return false;

                    var s1 = target.spritesheet;
                    var s2 = reference.spritesheet;

                    if (s1.Length != s2.Length) {
                        return false;
                    }

                    for (int i = 0; i < s1.Length; ++i) {
                        if (s1 [i].alignment != s2 [i].alignment)
                            return false;
                        if (s1 [i].border != s2 [i].border)
                            return false;
                        if (s1 [i].name != s2 [i].name)
                            return false;
                        if (s1 [i].pivot != s2 [i].pivot)
                            return false;
                        if (s1 [i].rect != s2 [i].rect)
                            return false;
                    }
                }
            }

            if (target.allowAlphaSplitting != reference.allowAlphaSplitting)
                return false;
            if (target.alphaIsTransparency != reference.alphaIsTransparency)
                return false;
            if (target.alphaSource != reference.alphaSource)
                return false;
            if (target.alphaTestReferenceValue != reference.alphaTestReferenceValue)
                return false;
            if (target.androidETC2FallbackOverride != reference.androidETC2FallbackOverride)
                return false;            
            if (target.anisoLevel != reference.anisoLevel)
                return false;
            if (target.borderMipmap != reference.borderMipmap)
                return false;
            if (target.compressionQuality != reference.compressionQuality)
                return false;
            if (target.convertToNormalmap != reference.convertToNormalmap)
                return false;
            if (target.crunchedCompression != reference.crunchedCompression)
                return false;
            if (target.fadeout != reference.fadeout)
                return false;
            if (target.filterMode != reference.filterMode)
                return false;
            if (target.generateCubemap != reference.generateCubemap)
                return false;
            if (target.heightmapScale != reference.heightmapScale)
                return false;
            if (target.isReadable != reference.isReadable)
                return false;
            if (target.maxTextureSize != reference.maxTextureSize)
                return false;
            if (target.mipMapBias != reference.mipMapBias)
                return false;
            if (target.mipmapEnabled != reference.mipmapEnabled)
                return false;
            if (target.mipmapFadeDistanceEnd != reference.mipmapFadeDistanceEnd)
                return false;
            if (target.mipmapFadeDistanceStart != reference.mipmapFadeDistanceStart)
                return false;
            if (target.mipmapFilter != reference.mipmapFilter)
                return false;
            if (target.mipMapsPreserveCoverage != reference.mipMapsPreserveCoverage)
                return false;
            if (target.normalmapFilter != reference.normalmapFilter)
                return false;
            if (target.npotScale != reference.npotScale)
                return false;

            if (target.sRGBTexture != reference.sRGBTexture)
                return false;
            if (target.streamingMipmaps != reference.streamingMipmaps)
                return false;
            if (target.streamingMipmapsPriority != reference.streamingMipmapsPriority)
                return false;
            if (target.textureCompression != reference.textureCompression)
                return false;                
            if (target.textureShape != reference.textureShape)
                return false;
            if (target.wrapMode != reference.wrapMode)
                return false;
            if (target.wrapModeU != reference.wrapModeU)
                return false;
            if (target.wrapModeV != reference.wrapModeV)
                return false;
            if (target.wrapModeW != reference.wrapModeW)
                return false;
            if (target.flipGreenChannel != reference.flipGreenChannel)
                return false;
            if (target.ignoreMipmapLimit != reference.ignoreMipmapLimit)
                return false;
            if (target.ignorePngGamma != reference.ignorePngGamma)
                return false;
            if (target.mipmapLimitGroupName != reference.mipmapLimitGroupName)
                return false;
            if (target.vtOnly != reference.vtOnly)
                return false;
            if (target.swizzleR != reference.swizzleR)
                return false;
            if (target.swizzleG != reference.swizzleG)
                return false;
            if (target.swizzleB != reference.swizzleB)
                return false;
            if (target.swizzleA != reference.swizzleA)
                return false;

            if (target.secondarySpriteTextures.Length != reference.secondarySpriteTextures.Length)
                return false;
            for (int i = 0; i < target.secondarySpriteTextures.Length; i++) {
                if (target.secondarySpriteTextures[i].name != reference.secondarySpriteTextures[i].name)
                    return false;
                if (target.secondarySpriteTextures[i].texture != reference.secondarySpriteTextures[i].texture)
                    return false;
            }

            var refDefault = reference.GetDefaultPlatformTextureSettings ();
            var impDefault = target.GetDefaultPlatformTextureSettings ();
            if (!CompareImporterPlatformSettings (refDefault, impDefault))
                return false;

            foreach (var g in NodeGUIUtility.SupportedBuildTargetGroups) {
                var platformName = BuildTargetUtility.TargetToAssetBundlePlatformName (g, BuildTargetUtility.PlatformNameType.TextureImporter);

                var impSet = reference.GetPlatformTextureSettings (platformName);
                var targetImpSet = target.GetPlatformTextureSettings (platformName);
                if (!CompareImporterPlatformSettings (impSet, targetImpSet))
                    return false;
            }


            return true;
        }

        private void OverwriteImportSettings (TextureImporter target, TextureImporter reference)
        {
            target.textureType = reference.textureType;

            var dstSettings = new TextureImporterSettings ();
            var srcSettings = new TextureImporterSettings ();

            target.ReadTextureSettings (srcSettings);
            reference.ReadTextureSettings (dstSettings);

            if (!m_overwriteSpriteSheet) {
                dstSettings.spriteAlignment = srcSettings.spriteAlignment;
                dstSettings.spriteBorder = srcSettings.spriteBorder;
                dstSettings.spriteExtrude = srcSettings.spriteExtrude;
                dstSettings.spriteMode = srcSettings.spriteMode;
                dstSettings.spriteMeshType = srcSettings.spriteMeshType;
                dstSettings.spritePivot = srcSettings.spritePivot;
                dstSettings.spritePixelsPerUnit = srcSettings.spritePixelsPerUnit;
                dstSettings.spriteTessellationDetail = srcSettings.spriteTessellationDetail;
            }

            target.SetTextureSettings (dstSettings);

            if (m_overwriteSpriteSheet) {
                target.spritesheet = reference.spritesheet;
            }

            // some unity version do not properly copy properties via TextureSettings,
            // so also perform manual copy
            target.allowAlphaSplitting = reference.allowAlphaSplitting;
            target.alphaIsTransparency = reference.alphaIsTransparency;
            target.alphaSource = reference.alphaSource;
            target.alphaTestReferenceValue = reference.alphaTestReferenceValue;
            target.androidETC2FallbackOverride = reference.androidETC2FallbackOverride;
            target.anisoLevel = reference.anisoLevel;
            target.borderMipmap = reference.borderMipmap;
            target.compressionQuality = reference.compressionQuality;
            target.convertToNormalmap = reference.convertToNormalmap;
            target.crunchedCompression = reference.crunchedCompression;
            target.fadeout = reference.fadeout;
            target.filterMode = reference.filterMode;
            target.generateCubemap = reference.generateCubemap;
            target.heightmapScale = reference.heightmapScale;
            target.isReadable = reference.isReadable;
            target.maxTextureSize = reference.maxTextureSize;
            target.mipMapBias = reference.mipMapBias;
            target.mipmapEnabled = reference.mipmapEnabled;
            target.mipmapFadeDistanceEnd = reference.mipmapFadeDistanceEnd;
            target.mipmapFadeDistanceStart = reference.mipmapFadeDistanceStart;
            target.mipmapFilter = reference.mipmapFilter;
            target.mipMapsPreserveCoverage = reference.mipMapsPreserveCoverage;
            target.normalmapFilter = reference.normalmapFilter;
            target.npotScale = reference.npotScale;
            target.sRGBTexture = reference.sRGBTexture;
            target.streamingMipmaps = reference.streamingMipmaps;
            target.streamingMipmapsPriority = reference.streamingMipmapsPriority;
            target.textureCompression = reference.textureCompression;
            target.textureShape = reference.textureShape;
            target.wrapMode = reference.wrapMode;
            target.wrapModeU = reference.wrapModeU;
            target.wrapModeV = reference.wrapModeV;
            target.wrapModeW = reference.wrapModeW;
            target.flipGreenChannel = reference.flipGreenChannel;
            target.ignoreMipmapLimit = reference.ignoreMipmapLimit;
            target.ignorePngGamma = reference.ignorePngGamma;
            target.mipmapLimitGroupName = reference.mipmapLimitGroupName;
            target.vtOnly = reference.vtOnly;
            target.swizzleR = reference.swizzleR;
            target.swizzleG = reference.swizzleG;
            target.swizzleB = reference.swizzleB;
            target.swizzleA = reference.swizzleA;
            target.secondarySpriteTextures = reference.secondarySpriteTextures;

            var defaultPlatformSetting = reference.GetDefaultPlatformTextureSettings ();
            target.SetPlatformTextureSettings (defaultPlatformSetting);

            foreach (var g in NodeGUIUtility.SupportedBuildTargetGroups) {
                var platformName = BuildTargetUtility.TargetToAssetBundlePlatformName (g, BuildTargetUtility.PlatformNameType.TextureImporter);
                var impSet = reference.GetPlatformTextureSettings (platformName);
                target.SetPlatformTextureSettings (impSet);
            }
        }

        bool CompareImporterPlatformSettings (TextureImporterPlatformSettings c1, TextureImporterPlatformSettings c2)
        {
            if (c1.allowsAlphaSplitting != c2.allowsAlphaSplitting)
                return false;
            if (c1.androidETC2FallbackOverride != c2.androidETC2FallbackOverride)
                return false;
            if (c1.compressionQuality != c2.compressionQuality)
                return false;
            if (c1.crunchedCompression != c2.crunchedCompression)
                return false;
            if (c1.format != c2.format)
                return false;
            if (c1.maxTextureSize != c2.maxTextureSize)
                return false;
            if (c1.name != c2.name)
                return false;
            if (c1.overridden != c2.overridden)
                return false;
            if (c1.resizeAlgorithm != c2.resizeAlgorithm)
                return false;
            if (c1.textureCompression != c2.textureCompression)
                return false;
            if (c1.ignorePlatformSupport != c2.ignorePlatformSupport)
                return false;

            return true;
        }
    }
}
