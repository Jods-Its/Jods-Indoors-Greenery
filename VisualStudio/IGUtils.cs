using Il2Cpp;
using Il2CppTLD.Cooking;
using Il2CppTLD.IntBackedUnit;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace IndoorsGreenery
{
    internal static class IGUtils
    {
        public static string[] plantGearList = { "GEAR_Burdock", "GEAR_ReishiMushroom", "GEAR_Blueberries", "GEAR_Berrysoap", "GEAR_OldMansBeardHarvested", "GEAR_HerbLeavesHarvested", "GEAR_RoseHip", "GEAR_Carrot" };
        public static string fertilizeItem1 = "GEAR_PlantNutrients";
        public static string fertilizeItem2 = "GEAR_PlantNutrientsCrafted";
        public static Panel_Inventory inventory;        

        public static GameObject GetPlayer()
        {
            return GameManager.GetPlayerObject();
        }

        public static void PlaySound(string soundKey)
        {
            GameObject player = GetPlayer();
            GameAudioManager.PlaySound(soundKey, player);
        }
        public static string FindPlant(string gearItemName)
        {
            string[] seed = { "Burdock", "Reishi", "Blue", "Soap", "Lichen", "Herb", "Rose", "Carrot"};
            int index = -1;
            for (int i = 0;  i < plantGearList.Length; i++)
            {
                if (gearItemName == plantGearList[i])
                {
                    index = i; 
                    break;
                }
            }
            return seed[index];    
        }
        public static bool IsPlant(string gearItemName)
        {
            for (int i = 0; i < plantGearList.Length; i++)
            {
                if (gearItemName == plantGearList[i]) return true;
            }
            return false;
        }
        public static bool IsRecipient (string gearItemName)
        {
            string[] recipient = { ReferenceItems.recipientItem1.name, ReferenceItems.recipientItem2.name, ReferenceItems.recipientItem3.name, ReferenceItems.recipientItem4.name };
            for (int i = 0; i < recipient.Length; i++)
            {
                if (gearItemName == recipient[i]) return true;
            }
            return false;
        }
        public static bool IsSoiled(string gearItemName)
        {
            string[] soil = { ReferenceItems.dirtItem1.name, ReferenceItems.dirtItem2.name, ReferenceItems.dirtItem3.name, ReferenceItems.dirtItem4.name };
            for (int i = 0; i < soil.Length; i++)
            {
                if (gearItemName == soil[i]) return true;
            }
            return false;
        }
        public static bool IsDead(string gearItemName)
        {
            string[] waste = { "GEAR_DeadPlanterSmall", "GEAR_DeadPlanterBig", "GEAR_DeadPlanterBox" };
            for (int i = 0; i < waste.Length; i++)
            {
                if (gearItemName == waste[i]) return true;
            }
            return false;
        }

        public static void RemoveLiquidFromItem(GearItem item, float quantity)
        {
            if (item && item.m_WaterSupply)
            {
                item.m_WaterSupply.m_VolumeInLiters -= FloatToLiquidVolume(quantity);
                return;
            }

            float heatPercentageDummy = 0f;
            item.m_LiquidItem.RemoveLiquid(IGUtils.FloatToLiquidVolume(quantity), out heatPercentageDummy);
            if (item.m_LiquidItem.m_Liquid.m_Units <= 0)
            {
                GameManager.GetInventoryComponent().DestroyGear(item);
                if (item.name.Contains("Crafted"))
                {
                    GameManager.GetPlayerManagerComponent().InstantiateItemInPlayerInventory(ReferenceItems.glassJar, 1);
                }
                LaunchGearMessage(item, "GAMEPLAY_IG_ItemLost");
            } 
        }
        public static ItemLiquidVolume FloatToLiquidVolume(float ammountToConvert)
        {
            ItemLiquidVolume volume = ItemLiquidVolume.FromLiters(ammountToConvert);
            return volume;
        }
        public static BreakDown SetDummyBreakdown(BreakDown breakDown, GameObject[] usableTools, GameObject[] yieldObjects, int[] yieldCounts, float timeCostHours, string displayNameLocalizationKey, string breakDownAudio = "PLAY_HARVESTINGGENERIC", bool requiresTool = false)
        {
            breakDown.m_RequiresTool = requiresTool;
            breakDown.m_UsableTools = usableTools;
            breakDown.m_YieldObject = yieldObjects;
            breakDown.m_YieldObjectUnits = yieldCounts;
            breakDown.m_TimeCostHours = timeCostHours;
            breakDown.m_BreakDownAudio = breakDownAudio;
            breakDown.m_LocalizedDisplayName = new LocalizedString() { m_LocalizationID = displayNameLocalizationKey };

            return breakDown;
        }
        public static void LaunchGearMessage(GearItem messageItem, string locKey)
        {
            string message = string.Concat(new object[] { messageItem.DisplayName });
            GearMessage.AddMessage(messageItem.name, Localization.Get(locKey), message, false, true);
        }
        public static void LaunchIG()
        {
            MelonLoader.MelonLogger.Msg(System.ConsoleColor.Yellow, "Fertilizing soil...");
            MelonLoader.MelonLogger.Msg(System.ConsoleColor.Yellow, "Extracting seeds...");
            MelonLoader.MelonLogger.Msg(System.ConsoleColor.Yellow, "Setting planters...");
            MelonLoader.MelonLogger.Msg(System.ConsoleColor.Green, "Indoors Greenery v4.0.0 Loaded!");
            Settings.instance.AddToModSettings("Indoors Greenery");
            Settings.SetSlidersVisible(Settings.instance.realisticTime);
            SkillManager.InitializeGardeningSkill();
        }

        public static T? GetComponentSafe<T>(this Component? component) where T : Component
        {
            return component == null ? default : GetComponentSafe<T>(component.GetGameObject());
        }
        public static T? GetComponentSafe<T>(this GameObject? gameObject) where T : Component
        {
            return gameObject == null ? default : gameObject.GetComponent<T>();
        }
        public static T? GetOrCreateComponent<T>(this Component? component) where T : Component
        {
            return component == null ? default : GetOrCreateComponent<T>(component.GetGameObject());
        }
        public static T? GetOrCreateComponent<T>(this GameObject? gameObject) where T : Component
        {
            if (gameObject == null)
            {
                return default;
            }

            T? result = GetComponentSafe<T>(gameObject);

            if (result == null)
            {
                result = gameObject.AddComponent<T>();
            }

            return result;
        }
        internal static GameObject? GetGameObject(this Component? component)
        {
            try
            {
                return component == null ? default : component.gameObject;
            }
            catch (System.Exception exception)
            {
                MelonLoader.MelonLogger.Msg($"Returning null since this could not obtain a Game Object from the component. Stack trace:\n{exception.Message}");
            }
            return null;
        }
    }
}

   