using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using SpaceCraft;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BuildRestrictionTweaks
{
    [BepInPlugin("aedenthorn.BuildRestrictionTweaks", "BuildRestrictionTweaks", "0.8.6")]
    public partial class BepInExPlugin : BaseUnityPlugin
    {
        private static BepInExPlugin context;

        private static ConfigEntry<bool> modEnabled;
        private static ConfigEntry<bool> isDebug;
        private static ConfigEntry<bool> ConstraintAgainstPanel;
        private static ConfigEntry<bool> ConstraintAgainstPanelSpecificReferencePanelUnderground;
        private static ConfigEntry<bool> ConstraintCantBuildUnderground;
        private static ConfigEntry<bool> ConstraintDamageLightningArea;
        private static ConfigEntry<bool> ConstraintNotColliding;
        private static ConfigEntry<bool> ConstraintOnSurfaces;
        private static ConfigEntry<bool> ConstraintPlanetRequirement;
        private static ConfigEntry<bool> ConstraintSamePanel;
        private static ConfigEntry<bool> ConstraintTerraStageRequirement;
        private static ConfigEntry<bool> ConstraintToxicArea;



        public static void Dbgl(string str = "", LogLevel logLevel = LogLevel.Debug)
        {
            if (isDebug.Value)
                context.Logger.Log(logLevel, str);
        }
        public void Awake()
        {
            context = this;
            modEnabled = Config.Bind<bool>("General", "Enabled", true, "Enable this mod");
            isDebug = Config.Bind<bool>("General", "IsDebug", false, "Enable debug logs");
            ConstraintAgainstPanel = Config.Bind<bool>("Constraints", "ConstraintAgainstPanel", true, "Disable the ConstraintAgainstPanel build restriction");
            ConstraintAgainstPanelSpecificReferencePanelUnderground = Config.Bind<bool>("Constraints", "ConstraintAgainstPanelSpecificReferencePanelUnderground", false, "Disable the ConstraintAgainstPanelSpecificReferencePanelUnderground build restriction");
            ConstraintCantBuildUnderground = Config.Bind<bool>("Constraints", "ConstraintCantBuildUnderground", true, "Disable the ConstraintCantBuildUnderground build restriction");
            ConstraintDamageLightningArea = Config.Bind<bool>("Constraints", "ConstraintDamageLightningArea", false, "Disable the ConstraintDamageLightningArea build restriction");
            ConstraintNotColliding = Config.Bind<bool>("Constraints", "ConstraintNotColliding", true, "Disable the ConstraintNotColliding build restriction");
            ConstraintOnSurfaces = Config.Bind<bool>("Constraints", "ConstraintOnSurfaces", true, "Disable the ConstraintOnSurfaces build restriction");
            ConstraintPlanetRequirement = Config.Bind<bool>("Constraints", "ConstraintPlanetRequirement", false, "Disable the ConstraintPlanetRequirement build restriction");
            ConstraintSamePanel = Config.Bind<bool>("Constraints", "ConstraintSamePanel", false, "Disable the ConstraintSamePanel build restriction");
            ConstraintTerraStageRequirement = Config.Bind<bool>("Constraints", "ConstraintTerraStageRequirement", false, "Disable the ConstraintTerraStageRequirement build restriction");
            ConstraintToxicArea = Config.Bind<bool>("Constraints", "ConstraintToxicArea", false, "Disable the ConstraintToxicArea build restriction");


            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), null);
            Dbgl("Plugin awake");
        }

        [HarmonyPatch(typeof(BuildConstraint), nameof(BuildConstraint.GetIsRespected))]
        public static class BuildConstraint_GetIsRespected_Patch
        {
            public static bool Prefix(BuildConstraint __instance, ref bool __result)
            {
                if (!modEnabled.Value)
                    return true;
                foreach(var c in context.Config)
                {
                    if (c.Key.Key == __instance.GetType().Name && c.Value is ConfigEntry<bool> entry && entry.Value)
                    {
                        __result = true;
                        return false;
                    }
                }
                return true;
            }
        }
    }
}
