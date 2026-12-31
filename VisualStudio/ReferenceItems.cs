using Il2Cpp;
using Il2CppTLD.Cooking;
using UnityEngine;
using UnityEngine.AddressableAssets;
using GearToolbox;

namespace IndoorsGreenery
{
    internal class ReferenceItems
    {
        //ReferenceItems
        public static GearItem flourReference = Addressables.LoadAssetAsync<GameObject>("GEAR_Flour").WaitForCompletion().GetComponent<GearItem>();
        public static GameObject coffeeReference = Addressables.LoadAssetAsync<GameObject>("GEAR_CoffeeCup").WaitForCompletion();

        public static GearItem recipientItem1 = Addressables.LoadAssetAsync<GameObject>("GEAR_RecycledCan").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem recipientItem2 = Addressables.LoadAssetAsync<GameObject>("GEAR_CookingPot").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem recipientItem3 = Addressables.LoadAssetAsync<GameObject>("GEAR_HumidKit").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem recipientItem4 = Addressables.LoadAssetAsync<GameObject>("GEAR_MetalBoxForge").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem dirtItem1 = Addressables.LoadAssetAsync<GameObject>("GEAR_DirtCan").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem dirtItem2 = Addressables.LoadAssetAsync<GameObject>("GEAR_DirtPot").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem dirtItem3 = Addressables.LoadAssetAsync<GameObject>("GEAR_DirtHumid").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem dirtItem4 = Addressables.LoadAssetAsync<GameObject>("GEAR_DirtBox").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem planterItem1 = Addressables.LoadAssetAsync<GameObject>("GEAR_PlanterSmall").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem planterItem2 = Addressables.LoadAssetAsync<GameObject>("GEAR_PlanterBig").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem planterItem3 = Addressables.LoadAssetAsync<GameObject>("GEAR_PlanterHumid").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem planterItem4 = Addressables.LoadAssetAsync<GameObject>("GEAR_PlanterBox").WaitForCompletion().GetComponent<GearItem>();

        public static GearItem organicWaste = Addressables.LoadAssetAsync<GameObject>("GEAR_DeadMatter").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem deadPlanter1 = Addressables.LoadAssetAsync<GameObject>("GEAR_DeadPlanterSmall").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem deadPlanter2 = Addressables.LoadAssetAsync<GameObject>("GEAR_DeadPlanterBig").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem deadPlanter3 = Addressables.LoadAssetAsync<GameObject>("GEAR_DeadPlanterBox").WaitForCompletion().GetComponent<GearItem>();

        public static GearItem treatmentItem1 = Addressables.LoadAssetAsync<GameObject>("GEAR_Pesticide").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem treatmentItem2 = Addressables.LoadAssetAsync<GameObject>("GEAR_Fungicide").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem treatmentItem3 = Addressables.LoadAssetAsync<GameObject>("GEAR_Herbicide").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem reclaimedSoil = Addressables.LoadAssetAsync<GameObject>("GEAR_SoilReclaimed").WaitForCompletion().GetComponent<GearItem>();

        public static GearItem plantNutrientsCrafted = Addressables.LoadAssetAsync<GameObject>("GEAR_PlantNutrientsCrafted").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem distilledWater = Addressables.LoadAssetAsync<GameObject>("GEAR_DistilledWater").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem plantWater = Addressables.LoadAssetAsync<GameObject>("GEAR_PlantWater").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem soilBag = Addressables.LoadAssetAsync<GameObject>("GEAR_SoilBag").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem gardeningToolsImprovised = Addressables.LoadAssetAsync<GameObject>("GEAR_GardeningToolsImprovised").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem pruningShears = Addressables.LoadAssetAsync<GameObject>("GEAR_PruningShears").WaitForCompletion().GetComponent<GearItem>();
        public static GearItem pruningShearsImprovised = Addressables.LoadAssetAsync<GameObject>("GEAR_PruningShearsImprovised").WaitForCompletion().GetComponent<GearItem>();

        public static GameObject magazine1 = Addressables.LoadAssetAsync<GameObject>("GEAR_Magazine030Deco").WaitForCompletion();

        public static GearItem glassJar = Addressables.LoadAssetAsync<GameObject>("GEAR_JarGlass").WaitForCompletion().GetComponent<GearItem>();

        public static GearItem roseHips = Addressables.LoadAssetAsync<GameObject>("GEAR_RoseHip").WaitForCompletion().GetComponent<GearItem>();

    }
}
