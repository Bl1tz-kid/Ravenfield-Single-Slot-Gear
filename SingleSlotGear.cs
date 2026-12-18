using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace RavenfieldSingleSlotGear
{
    [BepInPlugin(PluginId, "Single Slot Gear (Local)", "1.0.0")]
    public sealed class SingleSlotGearPlugin : BaseUnityPlugin
    {
        public const string PluginId = "local.ravenfield.singleslotgear";

        private static ManualLogSource log;
        private Harmony harmony;

        private void Awake()
        {
            log = Logger;
            harmony = new Harmony(PluginId);
            try
            {
                harmony.PatchAll(typeof(SingleSlotGearPlugin).Assembly);
            }
            catch
            {
                harmony.UnpatchSelf();
                throw;
            }

            if (WeaponManager.instance != null)
                ReclassifyCatalog(WeaponManager.instance);

            Logger.LogInfo("Single Slot Gear is active.");
        }

        private static bool Reclassify(WeaponManager.WeaponEntry entry)
        {
            if (entry == null || entry.slot != WeaponManager.WeaponSlot.LargeGear)
                return false;

            entry.slot = WeaponManager.WeaponSlot.Gear;
            return true;
        }

        private static void ReclassifyCatalog(WeaponManager manager)
        {
            int changed = 0;
            foreach (var entry in manager.allWeapons)
            {
                if (Reclassify(entry))
                    changed++;
            }

            if (changed > 0)
                log.LogInfo("Reclassified " + changed + " large equipment entries as single-slot gear.");
        }

        // Also runs after the stock and Workshop catalogues are rebuilt.
        [HarmonyPatch(typeof(WeaponManager), "CalculateWeaponNameHashes")]
        private static class CatalogLoaded
        {
            private static void Postfix(WeaponManager __instance)
            {
                ReclassifyCatalog(__instance);
            }
        }

        [HarmonyPatch(typeof(WeaponManager), "AddWeaponEntryIfNotAlreadyAdded")]
        private static class UnlockRegistered
        {
            private static void Prefix(WeaponManager.WeaponEntry __0)
            {
                if (Reclassify(__0))
                    log.LogInfo("Reclassified unlocked equipment: " + __0.name);
            }
        }
    }
}
