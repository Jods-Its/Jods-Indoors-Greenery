using Il2Cpp;
using HarmonyLib;
using UnityEngine.AddressableAssets;
using UnityEngine;
using Il2CppTLD.Gear;
using MelonLoader;
using System.Reflection.Metadata.Ecma335;
using ModNamespace;
using Il2CppTLD.Cooking;
using IndoorsGreenery.CustomComponents;

namespace IndoorsGreenery
{
    internal class Patches
    {
        
        //Inventory Patches
        [HarmonyPatch(typeof(Panel_Inventory), nameof(Panel_Inventory.Initialize))]
        internal class IndoorsGreeneryInitialization
        {
            private static void Postfix(Panel_Inventory __instance)
            {
                IGUtils.inventory = __instance;
                IGUI.InitializeIG(__instance.m_ItemDescriptionPage);
            }
        }
        [HarmonyPatch(typeof(ItemDescriptionPage), nameof(ItemDescriptionPage.UpdateGearItemDescription))]
        internal class UpdateExtractSeedsButton
        {
            private static void Postfix(ItemDescriptionPage __instance, GearItem gi)
            {
                if (__instance != InterfaceManager.GetPanel<Panel_Inventory>()?.m_ItemDescriptionPage) return;
                IGUI.plantGearItem = gi?.GetComponent<GearItem>();
                if (gi != null && IGUtils.IsPlant(gi.name) == true)
                {
                    IGUI.SetExtractSeedsActive(true);
                }
                else
                {
                    IGUI.SetExtractSeedsActive(false);
                }
            }
        }
        [HarmonyPatch(typeof(ItemDescriptionPage), nameof(ItemDescriptionPage.UpdateGearItemDescription))]
        internal class UpdateFillRecipientButton
        {
            private static void Postfix(ItemDescriptionPage __instance, GearItem gi)
            {
                if (__instance != InterfaceManager.GetPanel<Panel_Inventory>()?.m_ItemDescriptionPage) return;
                IGUI.recipientItem = gi?.GetComponent<GearItem>();
                if (gi != null && IGUtils.IsRecipient(gi.name) == true)
                {
                    if (gi.name == "GEAR_CookingPot")
                    {
                        IGUI.SetFillRecipientFixActive(true);
                        IGUI.SetFillRecipientActive(false);
                    }
                    else if (gi.name == "GEAR_RecycledCan" && Settings.instance.thingsToDoInstalled)
                    {
                        IGUI.SetFillRecipientFixActive(true);
                        IGUI.SetFillRecipientActive(false);
                    }
                    else
                    {
                        IGUI.SetFillRecipientActive(true);
                        IGUI.SetFillRecipientFixActive(false);
                    }                                         
                }
                else
                {
                    IGUI.SetFillRecipientFixActive(false);
                    IGUI.SetFillRecipientActive(false);
                }
            }
        }
        [HarmonyPatch(typeof(ItemDescriptionPage), nameof(ItemDescriptionPage.UpdateGearItemDescription))]
        internal class UpdateFertilizePlanterButton
        {
            private static void Postfix(ItemDescriptionPage __instance, GearItem gi)
            {
                if (__instance != InterfaceManager.GetPanel<Panel_Inventory>()?.m_ItemDescriptionPage) return;
                IGUI.soilItem = gi?.GetComponent<GearItem>();
                if (gi != null && IGUtils.IsSoiled(gi.name) == true)
                {
                    IGUI.SetFertilizePlanterActive(true);
                }
                else
                {
                    IGUI.SetFertilizePlanterActive(false);
                }
            }
        }
        [HarmonyPatch(typeof(ItemDescriptionPage), nameof(ItemDescriptionPage.UpdateGearItemDescription))]
        internal class UpdateEmptyRecipientButton
        {
            private static void Postfix(ItemDescriptionPage __instance, GearItem gi)
            {
                if (__instance != InterfaceManager.GetPanel<Panel_Inventory>()?.m_ItemDescriptionPage) return;
                IGUI.soilItem = gi?.GetComponent<GearItem>();
                if (gi != null && IGUtils.IsSoiled(gi.name) == true)
                {
                    IGUI.SetEmptyRecipientActive(true);
                }
                else
                {
                    IGUI.SetEmptyRecipientActive(false);
                }
            }
        }
        [HarmonyPatch(typeof(ItemDescriptionPage), nameof(ItemDescriptionPage.UpdateGearItemDescription))]
        internal class UpdateCleanPlanterButton
        {
            private static void Postfix(ItemDescriptionPage __instance, GearItem gi)
            {
                if (__instance != InterfaceManager.GetPanel<Panel_Inventory>()?.m_ItemDescriptionPage) return;
                IGUI.planterItem = gi?.GetComponent<GearItem>();
                if (gi != null && IGUtils.IsDead(gi.name) == true)
                {
                    IGUI.SetCleanPlanterActive(true);
                }
                else
                {
                    IGUI.SetCleanPlanterActive(false);
                }
            }
        }
        [HarmonyPatch(typeof(ItemDescriptionPage), nameof(ItemDescriptionPage.UpdateGearItemDescription))]
        internal class UpdatePlacePlanterButton
        {
            private static void Postfix(ItemDescriptionPage __instance, GearItem gi)
            {
                if (__instance != InterfaceManager.GetPanel<Panel_Inventory>()?.m_ItemDescriptionPage) return;
                IGUI.placeItem = gi?.GetComponent<GearItem>();
                if (gi != null && gi.name.ToLowerInvariant().Contains("planter"))
                {
                    IGUI.SetPlacePlanterActive(true);
                }
                else
                {
                    IGUI.SetPlacePlanterActive(false);
                }
            }
        }
        [HarmonyPatch(typeof(ItemDescriptionPage), nameof(ItemDescriptionPage.UpdateGearItemDescription))]
        internal class UpdatePlanterStatsLabels
        {
            private static void Postfix(ItemDescriptionPage __instance, GearItem gi)
            {
                if (__instance != InterfaceManager.GetPanel<Panel_Inventory>()?.m_ItemDescriptionPage) return;
                PlanterItem pi = gi.GetComponent<PlanterItem>();
                if (pi)
                {
                    IGUI.SetPlanterStatsActive(true);
                }
                else
                {
                    IGUI.SetPlanterStatsActive(false);
                }
            }
        }

        //Gardening Book Patches
        [HarmonyPatch(typeof(Panel_Inventory_Examine), nameof(Panel_Inventory_Examine.RefreshReadPanel))]
        internal class FixLabelsForGardeningResearch
        {

            private static void Postfix(Panel_Inventory_Examine __instance)
            {
                if(__instance == null) return;
                if(__instance.m_GearItem != null && __instance.m_GearItem.name.Contains("BookGardening"))
                {
                    __instance.m_SkillImprovedLabel.text = Localization.Get("GAMEPLAY_IG_GardeningSkillPoints");
                    __instance.m_SkillProgressBarLabel.text = Localization.Get("GAMEPLAY_IG_GardeningSkill");
                    __instance.m_SkillLevelLabel.text = SkillManager.GetSkillPointsOrLevel(false).ToString();
                    __instance.m_SkillProgressBar.value = SkillManager.GetPointsFillAmmount();
                    __instance.m_SkillProgressBarSprite.fillAmount = SkillManager.GetPointsFillAmmount() + 0.5f;
                }
            }
        }
        [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.InitLabelsForGear))]
        internal class FixTextForGardeningBook
        {
            private static void Postfix(PlayerManager __instance)
            {
                Panel_HUD hud = InterfaceManager.GetPanel<Panel_HUD>();
                if (__instance.m_Gear.m_ResearchItem)
                {
                    if (__instance.m_Gear.name.Contains("BookGardening"))
                    {
                        hud.m_InspectMode_ResearchBenefit.text = Localization.Get("GAMEPLAY_IG_GardeningSkillPoints");
                    }
                    else
                    {
                        return;
                    }
                }
            }
        }
        [HarmonyPatch(typeof(ResearchItem), nameof(ResearchItem.OnResearchComplete))]
        internal class AddGardeningPointsOnResearch
        {
            private static bool Prefix(ResearchItem __instance)
            {
                if (__instance != null && __instance.name.Contains("BookGardening"))
                {
                    if (SkillManager.GetSkillPointsOrLevel(false) < 4)
                    {
                        SkillManager.AddResearchPoints();
                    }
                    else
                    {
                        HUDMessage.AddMessage(Localization.Get("GAMEPLAY_IG_CompletedResearch"));
                        GameAudioManager.PlayGUIError();
                    }
                    return false;
                }
                else return true;
            }
        }

        //Skill Patches
        [HarmonyPatch(typeof(Panel_Crafting), nameof(Panel_Crafting.OnCraftingSuccess))]
        internal class AddGardeningPointsOnCrafting
        {
            private static void Postfix(Panel_Crafting __instance)
            {
                if(__instance.SelectedBPI != null && __instance.SelectedBPI.name.Contains("Planter") && !__instance.SelectedBPI.name.Contains("Kit"))
                {
                    SkillManager.AddSowingOrHarvestPoints();
                }
            }
        }
        [HarmonyPatch(typeof(Panel_Inventory_Examine), nameof(Panel_Inventory_Examine.HarvestSuccessful))]
        internal class AddGardeningPointsOnHarvest
        {
            private static void Postfix(Panel_Inventory_Examine __instance)
            {
                if (__instance.m_GearItem != null && __instance.m_GearItem.name.Contains("Planter") && !__instance.m_GearItem.name.Contains("Kit"))
                {
                    SkillManager.AddSowingOrHarvestPoints();
                }
            }
        }
        [HarmonyPatch(typeof(BlueprintManager), nameof(BlueprintManager.GetAllBlueprints))]
        internal class UnlockOrLockBlueprints
        {
            private static void Postfix(ref Il2CppSystem.Collections.Generic.List<BlueprintData> __result, BlueprintManager __instance) 
            {
                __instance.LoadAddressableBlueprints();

                var blueprints = new Il2CppSystem.Collections.Generic.List<BlueprintData>();
                var blueprintsAll = __instance.m_AllBlueprints;

                foreach (BlueprintData item in blueprintsAll)
                {
                    if (!blueprints.Contains(item))
                    {
                        blueprints.Add(item);
                    }
                }

                for (int i = blueprints.Count - 1; i >= 0; i--)
                {
                    if (blueprints[i].name.Contains("Planter"))
                    {
                        int currentLevel = SkillManager.GetSkillPointsOrLevel(false);
                        int requiredLevel = SkillManager.GetRequiredLevelForItem(blueprints[i]);

                        if (currentLevel < requiredLevel)
                        {
                            blueprints.RemoveAt(i);
                        }
                    }
                }
                __result = blueprints;
            }
        }
        

        [HarmonyPatch(typeof(RecipeBook), nameof(RecipeBook.OnRecipesLoaded))]
        internal class LockOrUnlockRecipes
        {
            private static void Postfix(RecipeBook __instance)
            {
                if (__instance)
                {
                    for (int i = __instance.AllRecipes.Count - 1; i >= 0; i--)
                    {
                        if (__instance.AllRecipes[i].name.Contains("Garlic"))
                        {
                            if (Implementations.hasMagazine030)
                            {
                                __instance.AllRecipes[i].m_UnlockRule = RecipeData.UnlockType.Unlocked;
                            }
                            else
                            {
                                __instance.AllRecipes[i].m_UnlockRule = RecipeData.UnlockType.CodeUnlock;                             
                            }                                
                        }
                        if (__instance.AllRecipes[i].name.Contains("Onion"))
                        {
                            if (Implementations.hasMagazine145)
                            {
                                __instance.AllRecipes[i].m_UnlockRule = RecipeData.UnlockType.Unlocked;
                            }
                            else
                            {
                                __instance.AllRecipes[i].m_UnlockRule = RecipeData.UnlockType.CodeUnlock;
                            }
                        }
                        if (__instance.AllRecipes[i].name.Contains("Bean"))
                        {
                            if (Implementations.hasMagazine094)
                            {
                                __instance.AllRecipes[i].m_UnlockRule = RecipeData.UnlockType.Unlocked;
                            }
                            else
                            {
                                __instance.AllRecipes[i].m_UnlockRule = RecipeData.UnlockType.CodeUnlock;
                            }
                        }
                    } 
                }
            }
        }
        
        //Growing Labels Patches
        [HarmonyPatch(typeof(EvolveItem), nameof(EvolveItem.GetTimeToDryStringInventory))]
        internal class FixInventoryTimeToCure
        {
            private static bool Prefix(EvolveItem __instance, ref string __result)
            {              
                if (__instance != null && __instance.m_GearItem.name.Contains("Planter"))
                {
                    if (__instance.m_GearItem.name.Contains("2") || __instance.m_GearItem.name.Contains("Harvested"))
                    {
                        __result = Localization.Get("GAMEPLAY_IG_GrowTimeText") + (" ") + __instance.m_TimeToEvolveGameDays + (" ") + Localization.Get("GAMEPLAY_IG_GrowTimeDays");
                        return false;
                    }
                    else if (__instance.m_GearItem.name.Contains("1"))
                    {
                        __result = Localization.Get("GAMEPLAY_IG_GrownFinished");
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return true;
                }
            }
        }
        [HarmonyPatch(typeof(EvolveItem), nameof(EvolveItem.GetEvolvedPercentString))]
        internal class FixInventoryCuredPercentage
        {
            private static bool Prefix(EvolveItem __instance, ref string __result)
            {
                if (__instance != null && __instance.m_GearItem.name.Contains("Planter"))
                {
                    if (__instance.m_GearItem.name.Contains("2"))
                    {
                        float percentage = (__instance.m_TimeSpentEvolvingGameHours * 100) / (__instance.m_TimeToEvolveGameDays * 24);
                        int fixedPercentage = (int)percentage + 1;
                        __result = (fixedPercentage) + ("% ") + Localization.Get("GAMEPLAY_IG_GrownPercentage");
                        return false;
                    }
                    else if (__instance.m_GearItem.name.Contains("1"))
                    {
                        __result = "";
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return true;
                }
            }
        }

        //Planter Item Patches
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        public class AddPlanterComponent
        {
            public static void Postfix(ref GearItem __instance)
            {
                if (__instance != null && __instance.name.Contains("Planter") && (__instance.name.Contains("2") || __instance.name.Contains("1") || __instance.name.Contains("Harvested")))
                {
                    PlanterItem planterComponent = __instance.gameObject.GetComponent<PlanterItem>();
                    if (planterComponent == null)
                    {
                        planterComponent = __instance.gameObject.AddComponent<PlanterItem>();
                    }

                    ObjectGuid planterGUID = __instance.gameObject.GetComponent<ObjectGuid>();
                    if (planterGUID == null)
                    {
                        planterGUID = __instance.gameObject.AddComponent<ObjectGuid>();
                    }
                    __instance.m_ObjectGuid = planterGUID;

                    if (planterGUID != null)
                    {
                        planterComponent.m_PID = planterGUID.GetPDID();

                        if (planterGUID.PDID == null)
                        {
                            planterGUID.MaybeRuntimeRegister();
                            planterComponent.m_PID = planterGUID.GetPDID();
                        }
                    }
                }
            }
        }
        [HarmonyPatch(typeof(PlayerManager), "InteractiveObjectsProcessInteraction")]
        internal class PlanterMenuItemPicker
        {
            public static bool Prefix(PlayerManager __instance)
            {
                if (__instance.ActiveInteraction != null)
                {
                    GameObject planterObject = __instance.ActiveInteraction.GetInteractiveObject();
                    if (planterObject && planterObject.name.Contains("Planter") && (planterObject.name.Contains("1") || planterObject.name.Contains("2") || planterObject.name.Contains("Harvested")))
                    {
                        PlanterItem planterItem = planterObject.GetComponent<PlanterItem>();
                        if (planterItem)
                        {
                            PlanterItem.LaunchPlanterMenu(false, planterItem);
                        }
                        return false;
                    }
                    else return true;
                }
                else return true;
            }
        }

        //Setting Patches
        [HarmonyPatch(typeof(StartGear), "AddAllToInventory")]
        internal class StartGear_AddAllToInventory
        {
            public static void Postfix()
            {
                if (Settings.instance.gardener)
                {
                    GameManager.GetPlayerManagerComponent().InstantiateItemInPlayerInventory(ReferenceItems.plantNutrientsCrafted, 2);
                    GameManager.GetPlayerManagerComponent().InstantiateItemInPlayerInventory(ReferenceItems.distilledWater, 2);
                    GameManager.GetPlayerManagerComponent().InstantiateItemInPlayerInventory(ReferenceItems.soilBag, 1);
                    GameManager.GetPlayerManagerComponent().InstantiateItemInPlayerInventory(ReferenceItems.gardeningToolsImprovised, 1);
                    GameManager.GetPlayerManagerComponent().InstantiateItemInPlayerInventory(ReferenceItems.pruningShearsImprovised, 1);
                }
            }
        }
        [HarmonyPatch] 
        class ManageSpawnsGreenery
        {
            public static System.Reflection.MethodBase TargetMethod()
            {
                var type = AccessTools.TypeByName("ModComponent.Mapper.ZipFileLoader");
                return AccessTools.FirstMethod(type, method => method.Name.Contains("TryHandleTxt"));
            }
            public static bool Prefix(string zipFilePath, string internalPath, ref string text, ref bool __result)
            {
                if (zipFilePath.EndsWith("IndoorsGreeneryTFTFT.modcomponent") || zipFilePath.EndsWith("IndoorsGreenery.modcomponent"))
                {
                    string fileName = internalPath.Replace("gear-spawns/", "").Replace(".txt", "");

                    if (Settings.instance.noGardeningTools && fileName == "GardeningTools")
                    {
                        MelonLogger.Msg(ConsoleColor.DarkYellow, "Skipping based on settings: " + fileName);
                        text = "";
                    }

                    if (Settings.instance.noPlantNutrients && fileName == "PlantNutrients")
                    {
                        MelonLogger.Msg(ConsoleColor.DarkYellow, "Skipping based on settings: " + fileName);
                        text = "";
                    }

                    if (Settings.instance.noRainDrops && fileName == "PlantWater")
                    {
                        MelonLogger.Msg(ConsoleColor.DarkYellow, "Skipping based on settings: " + fileName);
                        text = "";
                    }

                    if (Settings.instance.noGardeningMesh && fileName == "GardeningMesh")
                    {
                        MelonLogger.Msg(ConsoleColor.DarkYellow, "Skipping based on settings: " + fileName);
                        text = "";
                    }

                    if (Settings.instance.noSeeds && fileName == "Seeds")
                    {
                        MelonLogger.Msg(ConsoleColor.DarkYellow, "Skipping based on settings: " + fileName);
                        text = "";
                    }
                }

                return true;
            }
        }
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class SetRealisticGrowingTimes
        {
            private static void Postfix(GearItem __instance)
            {
                if (Settings.instance.realisticTime == true && __instance != null)
                {
                    if (__instance.name == "GEAR_PlanterRosehipSmall2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.rosehipSmall;
                    }
                    if (__instance.name == "GEAR_PlanterRosehipBig2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.rosehipBig;
                    }
                    if (__instance.name == "GEAR_PlanterReishiBig2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.reishiBig;
                    }
                    if (__instance.name == "GEAR_PlanterBurdockSmall2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.burdockSmall;
                    }
                    if (__instance.name == "GEAR_PlanterBurdockBig2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.burdockBig;
                    }
                    if (__instance.name == "GEAR_PlanterCattailSmall2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.cattailSmall;
                    }
                    if (__instance.name == "GEAR_PlanterCattailBig2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.cattailBig;
                    }
                    if (__instance.name == "GEAR_PlanterOldmanBig2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.ombBig;
                    }
                    if (__instance.name == "GEAR_PlanterCarrot2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.carrot;
                    }
                    if (__instance.name == "GEAR_PlanterPotato2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.potato;
                    }
                    if (__instance.name == "GEAR_PlanterBlueberries2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.blueberry;
                    }
                    if (__instance.name == "GEAR_PlanterSoapberries2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.soapberry;
                    }
                    if (__instance.name == "GEAR_PlanterHerbs2")
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = Settings.instance.herb;
                    }
                }

            }
        }
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class InstantGrowth
        {
            private static void Postfix(GearItem __instance)
            {
                if (Settings.instance.instantGrowth == true && __instance != null)
                {
                    if (__instance.name.ToLowerInvariant().Contains("planter") && __instance.name.ToLowerInvariant().Contains("2"))
                    {
                        __instance.m_EvolveItem.m_TimeToEvolveGameDays = 1;
                    }
                }

            }
        }
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class PreventWithering
        {
            private static void Postfix(GearItem __instance)
            {
                if (Settings.instance.noWithering == true && __instance != null)
                {
                    if (__instance.name.ToLowerInvariant().Contains("planter") && __instance.name.ToLowerInvariant().Contains("1"))
                    {
                        __instance.m_EvolveItem = null;
                    }
                }
            }
        }

        //GearItemPatches
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class SetLiquidAndPowders
        {
            private static void Postfix(GearItem __instance)
            {
                if (__instance != null && __instance.m_LiquidItem !=null)
                {
                    if (__instance.name.Contains("Pesticide"))
                    {
                        __instance.m_LiquidItem.m_LiquidType = ScriptableObject.CreateInstance<LIQUID_Pesticide>();
                    }
                    else if (__instance.name.Contains("Fungicide"))
                    {
                        __instance.m_LiquidItem.m_LiquidType = ScriptableObject.CreateInstance<LIQUID_Fungicide>();
                    }
                    else if (__instance.name.Contains("Herbicide"))
                    {
                        __instance.m_LiquidItem.m_LiquidType = ScriptableObject.CreateInstance<LIQUID_Herbicide>();
                    }
                    else if (__instance.name.Contains("DistilledWater") || __instance.name.Contains("PlantWater"))
                    {
                        __instance.m_LiquidItem.m_LiquidType = ScriptableObject.CreateInstance<LIQUID_DistilledWater>();
                    }
                    else
                    {
                        return;
                    }
                }
                if (__instance != null && __instance.m_PowderItem != null)
                {
                    if (__instance.name.Contains("PlantNutrients"))
                    {
                        __instance.m_PowderItem.m_Type = ScriptableObject.CreateInstance<POWDER_Fertilizer>();
                    }
                    else if (__instance.name.Contains("Soil"))
                    {
                        __instance.m_PowderItem.m_Type = ScriptableObject.CreateInstance<POWDER_Soil>();
                    }
                    else if (__instance.name.Contains("GroundBeans"))
                    {
                        __instance.m_PowderItem.m_Type = ReferenceItems.flourReference.gameObject.GetComponent<PowderItem>().m_Type;
                    }
                    else
                    {
                        return;
                    }
                }               
            }
        }
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class IGRecipeMagazineSetting
        {
            private static void Postfix(GearItem __instance)
            {
                if (__instance != null && __instance.name.Contains("Magazine") && __instance.name.Contains("Deco"))
                {
                    
                    //__instance.m_RecipeItem = IGUtils.GetOrCreateComponent<RecipeItem>(__instance);
                    //IGUtils.SetRecipeItem(__instance.m_RecipeItem);
                    __instance.m_NarrativeCollectibleItem.m_Type = NarrativeCollectibleItem.CollectibleType.Recipe;

                }
            }
        }
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class SetUnitIcons
        {
            private static void Postfix(GearItem __instance)
            {
                if (__instance != null && __instance.m_StackableItem != null)
                {
                    if (__instance.name.ToLowerInvariant().Contains("seeds"))
                    {
                        __instance.m_StackableItem.m_StackSpriteName = "ico_units_seedPacket";
                    }
                }
            }
        }
    }
}
