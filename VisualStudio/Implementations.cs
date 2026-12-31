using Il2Cpp;
using IndoorsGreenery;
using MelonLoader;
using UnityEngine;
using FiligranisSkills;
using UnityEngine.AddressableAssets;

namespace IndoorsGreenery;
internal sealed class Implementations : MelonMod
{
    private static List<string> cookableGear = new List<string>();

    private static bool loadedCookingTex;

    private static Material vanillaLiquidMaterial;

    public static bool hasMagazine030 = false;
    public static bool hasMagazine094 = false;
    public static bool hasMagazine145 = false;

    public override void OnInitializeMelon()
	{
        IGUtils.LaunchIG();
        
    }
    public override void OnSceneWasInitialized(int level, string name)
    {
        if (ModComponent.Public.IsLoaded())
        {
            if (!loadedCookingTex) // adding pot cooking textures
            {
                cookableGear.Add("PreparedSoapberries");
                cookableGear.Add("PreparedBlueberries");
                cookableGear.Add("HerbLeavesDried");
                cookableGear.Add("GroundBurdock");
                cookableGear.Add("GroundRosehip");
                cookableGear.Add("UncookedBeanSoup");
                cookableGear.Add("UncookedGarlicSoup");
                cookableGear.Add("UncookedOnionSoup");

                Material potMat;
                GameObject potGear;

                for (int i = 0; i < cookableGear.Count; i++)
                {
                    potGear = Addressables.LoadAssetAsync<GameObject>(("GEAR_" + cookableGear[i])).WaitForCompletion();

                    if (potGear == null) continue;
                    Texture? tex = potGear.transform.Find("POTtexture")?.GetComponent<MeshRenderer>()?.material?.mainTexture;

                    if (tex == null)
                    {
                        MelonLogger.Msg(System.ConsoleColor.Red, "Jods, you forgor 💀");
                        return;
                    }

                    potMat = InstantiateLiquidMaterial();
                    potMat.name = ("CKN_" + cookableGear[i] + "_MAT");

                    potMat.mainTexture = tex;
                    potMat.SetTexture("_Main_texture2", tex);

                    potGear.GetComponent<Cookable>().m_CookingPotMaterialsList = new Material[1] { potMat };
                }

                loadedCookingTex = true;
            }

        }

        UnlockRecipes();
    }
    public static Material InstantiateLiquidMaterial()
    {
        if (!vanillaLiquidMaterial)
        {
            vanillaLiquidMaterial = new Material(ReferenceItems.coffeeReference.GetComponent<Cookable>().m_CookingPotMaterialsList[0]);

            vanillaLiquidMaterial.name = "Liquid";
        }
        return new Material(vanillaLiquidMaterial);
    }
    public static void UnlockRecipes()
    {
        if (GameManager.GetInventoryComponent().GearInInventory("GEAR_Magazine030Deco", 1))
        {
            hasMagazine030 = true;
        }
        if (GameManager.GetInventoryComponent().GearInInventory("GEAR_Magazine094Deco", 1))
        {
            hasMagazine094 = true;
        }
        if (GameManager.GetInventoryComponent().GearInInventory("GEAR_Magazine145Deco", 1))
        {
            hasMagazine145 = true;
        }
    }
  
}
