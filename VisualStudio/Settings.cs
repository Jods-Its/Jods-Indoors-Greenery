using ModSettings;
using System.Reflection;
using UnityEngine.UI;

namespace IndoorsGreenery 
{
    internal class Settings : JsonModSettings
    {
        internal static Settings instance = new Settings();

        [Section("Difficulty settings")]

        [Name("Base Difficulty settings")]
        [Description("Sets every difficulty setting, as well as some other settings, tailored to a specific game difficulty. Default = Voyageur. [Some settings require a game restart]")]
        [Choice("Pilgrim", "Voyageur", "Stalker", "Trespasser", "Interloper", "Misery", "Custom")]
        public int BaseDifficulty = 1;

        [Section("Patches")]

        [Name("Patch: ThingsToDo")]
        [Description("Moves the recycled can 'Fill' button so it doesn't overlap with ThingsToDo's 'Actions' button. Default = No")]
        public bool thingsToDoInstalled = false;

        [Section("Spawn Manager")]

        [Name("Disable Plant Nutrients")]
        [Description("Prevents non-craftable plant nutrients to spawn. Needs game restart. Default = No")]
        public bool noPlantNutrients = false;

        [Name("Disable 'Rain Drops'")]
        [Description("Prevents non-craftable distilled water to spawn. Needs game restart. Default = No")]
        public bool noRainDrops = false;

        [Name("Disable Gardening Tools")]
        [Description("Prevents non-craftable gardening tools to spawn. Needs game restart. Default = No")]
        public bool noGardeningTools = false;

        [Name("Disable Gardening Mesh")]
        [Description("Prevents non-craftable gardening mesh to spawn. Needs game restart. Default = No")]
        public bool noGardeningMesh = false;

        [Name("Disable Seed Packets")]
        [Description("Prevents seed packets, including custom plant seeds, to spawn. Needs game restart. Default = No")]
        public bool noSeeds = false;


        [Section("Difficulty settings")]

        [Name("Gardener")]
        [Description("Start with the basics for gardening. Adds craftable versions of tools, fertilizer, distilled water and soil. Default = No")]
        public bool gardener = false;

        [Name("Disable Withering")]
        [Description("Removes the withering of full grown plants. Needs game restart. Default = No")]
        public bool noWithering = false;

        [Name("Tweak growing times")]
        [Description("Lets you customize the growing times of plants between default (a few days) and fully realistic (weeks or months). Once everything is set, needs game restart. Default = No")]
        public bool realisticTime = false;

        [Name("Rose hip Planter (Can)")]
        [Description("Value represents in-game days. Default = 5")]
        [Slider(5f, 120f, 116)]
        public float rosehipSmall = 5f;

        [Name("Rose hip Planter (Pot)")]
        [Description("Value represents in-game days. Default = 7")]
        [Slider(7f, 120f, 114)]
        public float rosehipBig = 7f;

        [Name("Reishi Mushroom Planter")]
        [Description("Value represents in-game days. Default = 4")]
        [Slider(4f, 270f, 267)]
        public float reishiBig = 4f;

        [Name("Burdock Planter (Can)")]
        [Description("Value represents in-game days. Default = 10")]
        [Slider(10f, 56f, 47)]
        public float burdockSmall = 10f;

        [Name("Burdock Planter (Pot)")]
        [Description("Value represents in-game days. Default = 12")]
        [Slider(12f, 56f, 45)]
        public float burdockBig = 12f;

        [Name("Cattail Planter (Can)")]
        [Description("Value represents in-game days. Default = 7")]
        [Slider(7f, 14f, 8)]
        public float cattailSmall = 7f;

        [Name("Cattail Planter (Pot)")]
        [Description("Value represents in-game days. Default = 10")]
        [Slider(10f, 14f, 5)]
        public float cattailBig = 10f;

        [Name("Old Man's Beard Planter")]
        [Description("Value represents in-game days. Default = 7")]
        [Slider(7f, 14f, 8)]
        public float ombBig = 7f;

        [Name("Carrot Planter")]
        [Description("Value represents in-game days. Default = 25")]
        [Slider(25f, 84f, 60)]
        public float carrot = 25f;

        [Name("Potato Planter")]
        [Description("Value represents in-game days. Default = 30")]
        [Slider(30f, 80f, 51)]
        public float potato = 30f;

        [Name("Blueberry Planter")]
        [Description("Value represents in-game days. Default = 12")]
        [Slider(12f, 365f, 354)]
        public float blueberry = 12f;

        [Name("Soapberry Planter")]
        [Description("Value represents in-game days. Default = 12")]
        [Slider(12f, 365f, 354)]
        public float soapberry = 12f;

        [Name("Herb Planter")]
        [Description("Value represents in-game days. Default = 5")]
        [Slider(5f, 256f, 252)]
        public float herb = 5f;

        [Section("Debug (Cheats)")]

        [Name("Instant Growth")]
        [Description("All plants grow in 1 in-game day. Not compatible with realistic times. Needs game restart. Default = No")]
        public bool instantGrowth = false;
        protected override void OnChange(FieldInfo field, object? oldValue, object? newValue)
        {
            if (field.Name == nameof(realisticTime)) SetSlidersVisible((bool)newValue);
        }
        internal static void SetSlidersVisible(bool visible)
        {
            instance.SetFieldVisible(nameof(instance.rosehipSmall), visible);
            instance.SetFieldVisible(nameof(instance.rosehipBig), visible);
            instance.SetFieldVisible(nameof(instance.reishiBig), visible);
            instance.SetFieldVisible(nameof(instance.burdockSmall), visible);
            instance.SetFieldVisible(nameof(instance.burdockBig), visible);
            instance.SetFieldVisible(nameof(instance.cattailSmall), visible);
            instance.SetFieldVisible(nameof(instance.cattailBig), visible);
            instance.SetFieldVisible(nameof(instance.ombBig), visible);
            instance.SetFieldVisible(nameof(instance.carrot), visible);
            instance.SetFieldVisible(nameof(instance.potato), visible);
            instance.SetFieldVisible(nameof(instance.blueberry), visible);
            instance.SetFieldVisible(nameof(instance.soapberry), visible);
            instance.SetFieldVisible(nameof(instance.herb), visible);
        }
    }
}
