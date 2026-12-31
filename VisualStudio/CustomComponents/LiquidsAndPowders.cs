using Il2CppTLD.Gear;
using MelonLoader;
using Il2Cpp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndoorsGreenery.CustomComponents
{
    internal class LiquidsAndPowders
    {
    }

    [RegisterTypeInIl2Cpp]
    public class LIQUID_Pesticide : LiquidType
    {
        public new bool IsDrinkable = false;
        public new bool IsPotable = false;
        public new LiquidQuality Quality = LiquidQuality.Unsafe;
        public new string name = "LIQUID_Pesticide";
        public new GearItemData DefaultContainer = ReferenceItems.treatmentItem1.GearItemData;      
    }
    [RegisterTypeInIl2Cpp]
    public class LIQUID_Fungicide : LiquidType
    {
        public new bool IsDrinkable = false;
        public new bool IsPotable = false;
        public new LiquidQuality Quality = LiquidQuality.Unsafe;
        public new string name = "LIQUID_Fungicide";
        public new GearItemData DefaultContainer = ReferenceItems.treatmentItem2.GearItemData;
    }

    [RegisterTypeInIl2Cpp]
    public class LIQUID_Herbicide : LiquidType
    {
        public new bool IsDrinkable = false;
        public new bool IsPotable = false;
        public new LiquidQuality Quality = LiquidQuality.Unsafe;
        public new string name = "LIQUID_Herbicide";
        public new GearItemData DefaultContainer = ReferenceItems.treatmentItem3.GearItemData;
    }
    [RegisterTypeInIl2Cpp]
    public class LIQUID_DistilledWater : LiquidType
    {
        public new bool IsDrinkable = true;
        public new bool IsPotable = false;
        public new LiquidQuality Quality = LiquidQuality.NonPotable;
        public new string name = "LIQUID_DistilledWater";
        public new GearItemData DefaultContainer = ReferenceItems.distilledWater.GearItemData;
    }
    [RegisterTypeInIl2Cpp]
    public class POWDER_Soil : PowderType
    {
        public new GearItemData DefaultContainer = ReferenceItems.soilBag.GearItemData;
        public new string name = "POWDER_Soil";
    }
    [RegisterTypeInIl2Cpp]
    public class POWDER_Fertilizer : PowderType
    {
        public new GearItemData DefaultContainer = ReferenceItems.plantNutrientsCrafted.GearItemData;
        public new string name = "POWDER_Fertilizer";
    }
}
