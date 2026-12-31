using Il2Cpp;
using Il2CppFluffyUnderware.DevTools;
using Il2CppTLD.IntBackedUnit;
using MelonLoader;
using UnityEngine;
using UnityEngine.UIElements;

namespace IndoorsGreenery.CustomComponents
{
    [RegisterTypeInIl2Cpp]
    public class PlanterItem : MonoBehaviour
    {
        public PlanterItem(IntPtr intPtr) : base(intPtr)
        {
        }
        //Stats
        private string[] planterTypesList = {"Can", "Pot", "Metal Box", "Humid Kit"};
        private string[] planterProduceList = { "Bean", "Blueberries", "Burdock", "Carrot", "Cattail", "Garlic", "Herbs", "Oldman", "Onion", "Potato", "Reishi", "Rosehip", "Soapberries"};
        public float m_DryingDamagePerHour = 0.5f;
        public float m_InfectionDamagePerHour = 2f;
        public float m_HealPerHour = 1f;
        public float m_CoolDownDecreasePerHour = 1f;
        public float m_GraceDecreasePerHour = 100f;
        //Non changeable variables
        public float m_MoistureDecreasePerHour;
        public string m_PlanterType;
        public string m_PlanterProduce;
        public bool m_HarvestRequiresTools;
        public GameObject[] m_HarvestUsableTools;
        public GameObject[] m_HarvestYieldItems;
        public int[] m_HarvestYieldCount;
        public string m_HarvestAudio;
        public float m_HarvestTimeInHours;
        public GearItem m_PlanterGearItem;
        //Saved variables
        public string m_PID;  
        public float m_MoistureLevel = 0f;
        public float m_GracePeriod = 100f;
        public bool m_FungalInfection = false;
        public float m_FungalInfectionCD = 100f;
        public bool m_PestInfection = false;
        public float m_PestInfectionCD = 100f;
        public bool m_ViralInfection = false;
        public float m_ViralInfectionCD = 100f;
        public float m_LastUpdateTime = 0f;
        public float m_AccumulatedTime = 0f;
        //Other
        private static GearItem m_LastSelectedTreatment;
        private static PlanterItem m_LastInteractedPlanter;

        public void Awake()
        {
            m_PlanterGearItem = gameObject.GetComponent<GearItem>();

            if (m_PlanterGearItem != null)
            {
                string gearname = m_PlanterGearItem.name.ToLowerInvariant();

                if (gearname.Contains("small"))
                {
                    m_PlanterType = planterTypesList[0];
                    m_MoistureDecreasePerHour = 1f;
                }
                else if (gearname.Contains("big"))
                {
                    m_PlanterType = planterTypesList[1];
                    m_MoistureDecreasePerHour = 1.5f;
                }
                else if (gearname.Contains("box"))
                {
                    m_PlanterType = planterTypesList[2];
                    m_MoistureDecreasePerHour = 2f;
                }
                else
                {
                    m_PlanterType = planterTypesList[3];
                    m_MoistureDecreasePerHour = 0f;
                }
                for (int i = 0; i < planterProduceList.Length; i++)
                {
                    if (m_PlanterGearItem.name.Contains(planterProduceList[i]))
                    {
                        m_PlanterProduce = planterProduceList[i];
                        break;
                    }
                }
                foreach (KeyValuePair<string, HarvestPreset> item in HarvestData.harvestPresetAtlas)
                {
                    if(m_PlanterGearItem.name == item.Key)
                    {
                        m_HarvestRequiresTools = item.Value.requiresTools;
                        m_HarvestUsableTools = item.Value.harvestUsableTools;
                        m_HarvestYieldItems = item.Value.harvestYield;
                        m_HarvestYieldCount = item.Value.harvestYieldCount;
                        m_HarvestAudio = item.Value.harvestAudio;
                        m_HarvestTimeInHours = item.Value.harvestTimeInHours;
                        break;
                    }
                }
            }
        }
        void Start()
        {
            
        }
        void Update()
        {       
            if (!GameManager.m_IsPaused)
            {
                float previousTime = m_LastUpdateTime;
                float hoursPassed = GetElapsedTime() - m_LastUpdateTime;

                if (previousTime > 0f)
                {
                    HandlePlanter(hoursPassed);
                }
                m_LastUpdateTime = GetElapsedTime();                
            }                            
        }
        public void MaybeStartFungalInfection(float hoursPassed)
        {
            if (m_FungalInfection || m_FungalInfectionCD > 0f) return;
            if (m_PlanterType == "Humid Kit" && Utils.RollChance(0.2f * hoursPassed))
            {
                m_FungalInfection = true;
            }
            else if (Utils.RollChance(0.1f * hoursPassed))
            {
                m_FungalInfection = true;
            }           
        }
        public void MaybeStartViralInfection(float hoursPassed)
        {
            if (m_ViralInfection || m_ViralInfectionCD > 0f) return;
            if (Utils.RollChance(0.1f * hoursPassed))
            {
                m_ViralInfection = true;
            }
                
        }
        public void MaybeStartPestInfection(float hoursPassed)
        {
            if (m_PestInfection || m_PestInfectionCD > 0f) return;
            if (m_PlanterType == "Humid Kit" && Utils.RollChance(0.2f * hoursPassed))
            {
                m_PestInfection = true;                   
            }
            else if (Utils.RollChance(0.1f * hoursPassed))
            {
                m_PestInfection = true;
            }          
        }
        public void MaybeDecreaseMoisture(float decreaseAmount)
        {
            if (m_GracePeriod > 0f) return;
            m_MoistureLevel -= decreaseAmount;            
            m_MoistureLevel = Mathf.Clamp(m_MoistureLevel, 0f, 100f); 
        }

        public void MaybeDamageOrHealCondition(float conditionToAdd)
        {
            m_PlanterGearItem.CurrentHP += conditionToAdd;
            m_PlanterGearItem.CurrentHP = Mathf.Clamp(m_PlanterGearItem.CurrentHP, 0f, 100f);
            if (m_PlanterGearItem.CurrentHP < 1f)
            {
                if (m_PlanterType == "Can")
                {
                    m_PlanterGearItem.m_EvolveItem.m_GearItemToBecome = ReferenceItems.deadPlanter1;
                }
                else if (m_PlanterType == "Pot")
                {
                    m_PlanterGearItem.m_EvolveItem.m_GearItemToBecome = ReferenceItems.deadPlanter2;
                }
                else if (m_PlanterType == "Metal Box")
                {
                    m_PlanterGearItem.m_EvolveItem.m_GearItemToBecome = ReferenceItems.deadPlanter3;
                }
                else
                {
                    return;
                }
                m_PlanterGearItem.m_EvolveItem.DoEvolution();
            }
        }
        public void HandleCoolDowns(float decreaseAmount)
        {
            m_ViralInfectionCD -=decreaseAmount;
            m_ViralInfectionCD = Mathf.Clamp(m_ViralInfectionCD, 0f, 100f);

            m_FungalInfectionCD -=decreaseAmount;
            m_FungalInfectionCD = Mathf.Clamp(m_ViralInfectionCD, 0f, 100f);

            m_PestInfectionCD -=decreaseAmount;
            m_ViralInfectionCD = Mathf.Clamp(m_ViralInfectionCD, 0f, 100f);
        }
        public void HandleGracePeriod(float decreaseAmount)
        {
            m_GracePeriod -= decreaseAmount;
            m_GracePeriod = Mathf.Clamp(m_GracePeriod, 0f, 100f);
        }
        public void HandlePlanter(float hoursPassed)
        {
            m_AccumulatedTime += hoursPassed;
            if (m_GracePeriod > 0f)
            {
                HandleGracePeriod(m_GraceDecreasePerHour * hoursPassed);
                return;
            }
            if (m_AccumulatedTime > 1)
            {
                float accumulatedHoursTotal = m_AccumulatedTime - 1;

                MaybeStartFungalInfection(accumulatedHoursTotal);
                MaybeStartViralInfection(accumulatedHoursTotal);
                MaybeStartPestInfection(accumulatedHoursTotal);
            }

            if (m_MoistureLevel > 0f)
            {
                if (m_MoistureDecreasePerHour > 0f)
                {
                    float moistureInHours = m_MoistureLevel / m_MoistureDecreasePerHour;

                    if (m_MoistureLevel >= 50f && !m_ViralInfection && !m_FungalInfection && !m_PestInfection)
                    {
                        float above50 = m_MoistureLevel - 50f;
                        float healInHours = above50 / m_MoistureDecreasePerHour;
                        MaybeDamageOrHealCondition(healInHours * m_HealPerHour);
                    }
                    if (moistureInHours >= hoursPassed)
                    {
                        MaybeDecreaseMoisture(m_MoistureDecreasePerHour * hoursPassed);
                    }
                    else if (moistureInHours < hoursPassed)
                    {
                        m_MoistureLevel = 0f;
                        float dryingInHours = hoursPassed - moistureInHours;
                        MaybeDamageOrHealCondition(-(dryingInHours * m_DryingDamagePerHour));
                    }
                }
                else
                {
                    if (!m_ViralInfection && !m_FungalInfection && !m_PestInfection)
                    {
                        MaybeDamageOrHealCondition(hoursPassed * m_HealPerHour);
                    }
                }
            }
            else
            {
                MaybeDamageOrHealCondition(-(hoursPassed * m_DryingDamagePerHour));
            }

            int infectionsPresent = 0;
            if (m_ViralInfection)
            {
                infectionsPresent++;
            }
            if (m_FungalInfection)
            {
                infectionsPresent++;
            }
            if (m_PestInfection)
            {
                infectionsPresent++;
            }
            if (infectionsPresent > 0)
            {
                MaybeDamageOrHealCondition(-(infectionsPresent * m_InfectionDamagePerHour * hoursPassed));
            }
            HandleCoolDowns(hoursPassed * m_CoolDownDecreasePerHour);
        }
        public static float GetElapsedTime()
        {
            if (GameManager.m_TimeOfDay && GameManager.m_TimeOfDay.m_WeatherSystem)
            {
                return GameManager.m_TimeOfDay.m_WeatherSystem.GetElapsedHours();
            }
            return 0f;
        }
        public static void LaunchPlanterMenu(bool ignoreItemPicker, PlanterItem planter)
        {
            m_LastInteractedPlanter = planter;
            Panel_ActionPicker Panel = InterfaceManager.GetPanel<Panel_ActionPicker>();
            if (Panel && !ignoreItemPicker)
            {
                
                Panel.Enable(true);
                Panel.m_ActionPickerItemDataList.Clear();

                Action Pickup = new Action(() => LaunchPlanterMenu(true, planter));
                Action Watering = new Action(() => OnWateringPlanter());
                Action RemoveInfections = new Action(() => LaunchTreatmentMenu(planter));
                Action Harvest = new Action(() => LaunchHarvestMenu(planter));
                Action OtherActions = new Action(() => LaunchOtherActionsMenu(planter));

                Panel.m_ActionPickerItemDataList.Add(new ActionPickerItemData("ico_status_fatigue1", "GAMEPLAY_IG_InspectAction", Pickup));
                if (planter.m_MoistureLevel < 90f) Panel.m_ActionPickerItemDataList.Add(new ActionPickerItemData("ico_water_prep", "GAMEPLAY_IG_WateringAction", Watering));
                if (planter.m_FungalInfection || planter.m_PestInfection || planter.m_ViralInfection) Panel.m_ActionPickerItemDataList.Add(new ActionPickerItemData("ico_Radial_firstAid", "GAMEPLAY_IG_RemoveInfectionAction", RemoveInfections));
                if (planter.m_PlanterGearItem.name.Contains("1")) Panel.m_ActionPickerItemDataList.Add(new ActionPickerItemData("ico_climb", "GAMEPLAY_IG_HarvestAction", Harvest));
                Panel.m_ActionPickerItemDataList.Add(new ActionPickerItemData("ico_harvest", "GAMEPLAY_IG_OtherActions", OtherActions));

                Panel.m_ObjectInteractedWith = null;
                Panel.EnableWithCurrentList();
            }
            else planter.m_PlanterGearItem.PerformInteraction();
        }
        public static void LaunchTreatmentMenu(PlanterItem planter)
        {           
            Panel_GearSelect Panel = InterfaceManager.GetPanel<Panel_GearSelect>();
            if (Panel)
            {
                Il2CppSystem.Collections.Generic.List<GearItem> treatmentGearList = new Il2CppSystem.Collections.Generic.List<GearItem> ();
                int gearItemsInList = 0;
                GearItem[] treatmentGearListInventory = 
                {
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_Pesticide"), 
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_PesticideCrafted"),
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_Fungicide"),
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_FungicideCrafted"),
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_PruningShears"),
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_PruningShearsImprovised")
                };               
                
                for (int i = 0;  i < treatmentGearListInventory.Length; i++)
                {
                    if (treatmentGearListInventory[i])
                    {
                        if (planter.m_PestInfection && treatmentGearListInventory[i].name.Contains("Pesticide"))
                        {
                            treatmentGearList.Add(treatmentGearListInventory[i]);
                            gearItemsInList++;
                        }
                        else if (planter.m_FungalInfection && treatmentGearListInventory[i].name.Contains("Fungicide"))
                        {
                            treatmentGearList.Add(treatmentGearListInventory[i]);
                            gearItemsInList++;
                        }
                        else if (planter.m_ViralInfection && treatmentGearListInventory[i].name.Contains("Pruning"))
                        {
                            treatmentGearList.Add(treatmentGearListInventory[i]);
                            gearItemsInList++;
                        }
                    }
                }
                if (gearItemsInList == 0)
                {
                    HUDMessage.AddMessage(Localization.Get("GAMEPLAY_IG_NoTreatment"));
                    GameAudioManager.PlayGUIError();
                    return;
                }
                Action ApplyTreatment = new Action(() => OnApplyTreatment(Panel.m_SelectedItem));

                Panel.Enable(true, treatmentGearList, false, ApplyTreatment);
            }
            else return;
        }
        public static void LaunchOtherActionsMenu(PlanterItem planter)
        {
            Panel_GearSelect Panel = InterfaceManager.GetPanel<Panel_GearSelect>();
            if (Panel)
            {
                Il2CppSystem.Collections.Generic.List<GearItem> gearList = new Il2CppSystem.Collections.Generic.List<GearItem>();
                int gearItemsInList = 0;
                GearItem[] gearListInventory =
                {
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_Herbicide"),
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_ClayPotBig"),
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_ClayPotSmall"),
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_PlanterBig"),
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_PlanterBox"),
                    GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_PlanterHumid"),
                };

                for (int i = 0; i < gearListInventory.Length; i++)
                {
                    if (gearListInventory[i])
                    {
                        if (gearListInventory[i].name.Contains("Herbicide"))
                        {
                            gearList.Add(gearListInventory[i]);
                            gearItemsInList++;
                        }
                        if (planter.m_PlanterType == "Pot" && (gearListInventory[i].name.Contains("ClayPotBig") || gearListInventory[i].name.Contains("Box") || gearListInventory[i].name.Contains("Humid")))
                        {
                            gearList.Add(gearListInventory[i]);
                            gearItemsInList++;
                        }
                        else if (planter.m_PlanterType == "Metal Box" && (gearListInventory[i].name.Contains("ClayPotBig") || gearListInventory[i].name.Contains("Humid")))
                        {
                            gearList.Add(gearListInventory[i]);
                            gearItemsInList++;
                        }
                        else if (planter.m_PlanterType == "Humid Kit" && gearListInventory[i].name.Contains("ClayPotBig"))
                        {
                            gearList.Add(gearListInventory[i]);
                            gearItemsInList++;
                        }
                        else if (planter.m_PlanterType == "Can" && (gearListInventory[i].name.Contains("ClayPotSmall") || gearListInventory[i].name.Contains("PlanterBig")))
                        {
                            gearList.Add(gearListInventory[i]);
                            gearItemsInList++;
                        }
                    }
                }
                if (gearItemsInList == 0)
                {
                    HUDMessage.AddMessage(Localization.Get("GAMEPLAY_IG_NoItemForOtherActions"));
                    GameAudioManager.PlayGUIError();
                    return;
                }
                Action OtherActions = new Action(() => HandleOtherActions(Panel.m_SelectedItem));

                Panel.Enable(true, gearList, false, OtherActions);
            }
            else return;
        }
        public static void LaunchHarvestMenu(PlanterItem planter)
        {
            Panel_BreakDown panel = InterfaceManager.GetPanel<Panel_BreakDown>();
            planter.m_PlanterGearItem.GetOrCreateComponent<BreakDown>();
            BreakDown breakDown = planter.m_PlanterGearItem.gameObject.GetComponent<BreakDown>();


            IGUtils.SetDummyBreakdown(breakDown, planter.m_HarvestUsableTools, planter.m_HarvestYieldItems, planter.m_HarvestYieldCount, planter.m_HarvestTimeInHours, "GAMEPLAY_IG_Harvest", planter.m_HarvestAudio);
            panel.m_BreakDown = breakDown;

            panel.Enable(true);
        }
        public static void HandleOtherActions(GearItem selectedItem)
        {
            Panel_Confirmation panel = InterfaceManager.GetPanel<Panel_Confirmation>();
            if (panel)
            {
                if (selectedItem.name.Contains("Herbicide"))
                {
                    IGUI.SetPanelConfirmation(panel, "GAMEPLAY_IG_HerbicideConfirmation", OnKillPlanter);
                    panel.Enable(true);
                }
                else
                {
                    IGUI.SetPanelConfirmation(panel, "GAMEPLAY_IG_ChangePlanterConfirmation", OnKillPlanter);
                    panel.Enable(true);
                }
            }
            else return;
        }
        public static void OnApplyTreatment(GearItem selectedTreatment)
        {
            if (selectedTreatment)
            {
                m_LastSelectedTreatment = selectedTreatment;            

                if (selectedTreatment.name == "GEAR_Pesticide" || selectedTreatment.name == "GEAR_Fungicide")
                {
                    GameAudioManager.PlayGuiConfirm();
                    IGUtils.PlaySound("PLAY_SPRAYPAINTCAN_EQUIP_EQUIP");
                    
                    InterfaceManager.GetPanel<Panel_GenericProgressBar>().Launch(Localization.Get("GAMEPLAY_IG_TreatmentProgressBar"), 4f, 5f, 0f,
                                    "PLAY_SPRAYPAINTCAN_SPRAY", null, false, true, new Action<bool, bool, float>(OnApplyTreatmentFinished));               
                }
                else if (selectedTreatment.name == "GEAR_PesticideCrafted" || selectedTreatment.name == "GEAR_FungicideCrafted")
                {
                    GameAudioManager.PlayGuiConfirm();
                    IGUtils.PlaySound("PLAY_SNDINVSALTJARPICKUP");
                    
                    InterfaceManager.GetPanel<Panel_GenericProgressBar>().Launch(Localization.Get("GAMEPLAY_IG_TreatmentProgressBar"), 4f, 10f, 0f,
                                    "PLAY_PUTINPOTWATERACORNGROUNDS", null, false, true, new Action<bool, bool, float>(OnApplyTreatmentFinished));
                }
                else
                {
                    GameAudioManager.PlayGuiConfirm();
                    IGUtils.PlaySound("PLAY_SNDINVKNIFE");

                    InterfaceManager.GetPanel<Panel_GenericProgressBar>().Launch(Localization.Get("GAMEPLAY_IG_TreatmentProgressBar"), 5f, 15f, 0f,
                                    "PLAY_HARVESTINGPLANTS", null, false, true, new Action<bool, bool, float>(OnApplyTreatmentFinished));
                }
            }
        }
        public static void OnApplyTreatmentFinished(bool success, bool playerCancel, float progress)
        {
            if (playerCancel) return;
            
            if (m_LastSelectedTreatment.name.Contains("GEAR_Pesticide"))
            {
                m_LastInteractedPlanter.m_PestInfection = false;
                m_LastInteractedPlanter.m_PestInfectionCD = 100f;

                if (m_LastSelectedTreatment.name.Contains("Crafted")) IGUtils.PlaySound("PLAY_UNWIELDITEM");
                else IGUtils.PlaySound("PLAY_SPRAYPAINTCAN_EQUIP_UNEQUIP");

                IGUtils.RemoveLiquidFromItem(GameManager.GetInventoryComponent().GetBestGearItemWithName(m_LastSelectedTreatment.name), 0.05f);
            }
            else if (m_LastSelectedTreatment.name.Contains("GEAR_Fungicide"))
            {
                m_LastInteractedPlanter.m_FungalInfection = false;
                m_LastInteractedPlanter.m_FungalInfectionCD = 100f;
               
                if (m_LastSelectedTreatment.name.Contains("Crafted")) IGUtils.PlaySound("PLAY_UNWIELDITEM");
                else IGUtils.PlaySound("PLAY_SPRAYPAINTCAN_EQUIP_UNEQUIP");

                IGUtils.RemoveLiquidFromItem(GameManager.GetInventoryComponent().GetBestGearItemWithName(m_LastSelectedTreatment.name), 0.05f);
            }
            else
            {
                m_LastInteractedPlanter.m_ViralInfection = false;
                m_LastInteractedPlanter.m_ViralInfectionCD = 100f;

                IGUtils.PlaySound("PLAY_UNWIELDITEM");
                GameManager.GetInventoryComponent().GetBestGearItemWithName(m_LastSelectedTreatment.name).Degrade(1f);
            }
            SkillManager.AddTreatmentPoints();
        }
        public static void OnWateringPlanter()
        {
            var waterItemDummy1 = GameManager.GetInventoryComponent().GearInInventory(ReferenceItems.plantWater.name, 1);
            var waterItemDummy2 = GameManager.GetInventoryComponent().GearInInventory(ReferenceItems.distilledWater.name, 1);
            var waterItemDummy3 = GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_WaterSupplyPotable");
            var waterItemDummy4 = GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_WaterSupplyNotPotable");

            if (waterItemDummy1 || waterItemDummy2 || waterItemDummy3.m_WaterSupply.m_VolumeInLiters >= ItemLiquidVolume.FromLiters(0.1f) || waterItemDummy4.m_WaterSupply.m_VolumeInLiters >= ItemLiquidVolume.FromLiters(0.1f))
            {
                GameAudioManager.PlayGuiConfirm();
                IGUtils.PlaySound("PLAY_WIELDITEM");
                InterfaceManager.GetPanel<Panel_GenericProgressBar>().Launch(Localization.Get("GAMEPLAY_IG_WateringProgressBar"), 5f, 10f, 0f,
                                "PLAY_PUTINPOTWATER", null, false, true, new Action<bool, bool, float>(OnWateringPlanterFinished));
            }
            else
            {
                HUDMessage.AddMessage(Localization.Get("GAMEPLAY_IG_NoWater"));
                GameAudioManager.PlayGUIError();
            }
        }
        public static void OnWateringPlanterFinished(bool success, bool playerCancel, float progress)
        {
            if (playerCancel) return;

            var waterItemDummy1 = GameManager.GetInventoryComponent().GetBestGearItemWithName(ReferenceItems.plantWater.name);
            var waterItemDummy2 = GameManager.GetInventoryComponent().GetBestGearItemWithName(ReferenceItems.distilledWater.name);
            var waterItemDummy3 = GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_WaterSupplyPotable");
            var waterItemDummy4 = GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_WaterSupplyNotPotable");

            if (waterItemDummy1)
            {
                IGUtils.RemoveLiquidFromItem(waterItemDummy1, 0.1f);
                m_LastInteractedPlanter.m_MoistureLevel += 50f;
                m_LastInteractedPlanter.m_MoistureLevel = Mathf.Clamp(m_LastInteractedPlanter.m_MoistureLevel, 0f, 100f);
            }
            else if (waterItemDummy2)
            {
                IGUtils.RemoveLiquidFromItem(waterItemDummy2, 0.1f);
                m_LastInteractedPlanter.m_MoistureLevel += 40f;
                m_LastInteractedPlanter.m_MoistureLevel = Mathf.Clamp(m_LastInteractedPlanter.m_MoistureLevel, 0f, 100f);
            }
            else if (waterItemDummy3.m_WaterSupply.m_VolumeInLiters >= ItemLiquidVolume.FromLiters(0.1f))
            {
                IGUtils.RemoveLiquidFromItem(waterItemDummy3, 0.1f);
                m_LastInteractedPlanter.m_MoistureLevel += 20f;
                m_LastInteractedPlanter.m_MoistureLevel = Mathf.Clamp(m_LastInteractedPlanter.m_MoistureLevel, 0f, 100f);
            }
            else
            {
                IGUtils.RemoveLiquidFromItem(waterItemDummy4, 0.1f);
                m_LastInteractedPlanter.m_MoistureLevel += 30f;
                m_LastInteractedPlanter.m_MoistureLevel = Mathf.Clamp(m_LastInteractedPlanter.m_MoistureLevel, 0f, 100f);
            }
            IGUtils.PlaySound("PLAY_UNWIELDITEM");
        }
        public static void OnHarvestPlanter()
        {
            
        }
        public void OnHarvestPlanterFinished()
        {

        }
        public static void OnKillPlanter()
        {

        }
        public void OnKillPlanterFinished()
        {

        }
    }
    public class ToolDefinition
    {
        public float timeMultiplier;
        public float degradeOnHarvestAmmount;    
    }
    public class HarvestPreset
    {
        public bool requiresTools;
        public GameObject[] harvestUsableTools;
        public GameObject[] harvestYield;
        public int[] harvestYieldCount;
        public string harvestAudio;
        public float harvestTimeInHours;
    }

    public class HarvestData
    {
        public static Dictionary<string, HarvestPreset> harvestPresetAtlas = new Dictionary<string, HarvestPreset>()
        {
            //Rose hips
            { "GEAR_PlanterRosehipBig1", new HarvestPreset() {requiresTools = false, harvestUsableTools = [ReferenceItems.pruningShears.gameObject, ReferenceItems.pruningShearsImprovised.gameObject] ,
                harvestYield = [ReferenceItems.roseHips.gameObject, ReferenceItems.organicWaste.gameObject], harvestYieldCount = [8, 2], harvestAudio = "PLAY_HARVESTINGPLANTS", harvestTimeInHours = 0.4f }}
        };
    }
}

