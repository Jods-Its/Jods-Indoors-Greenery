using FiligranisSkills;
using UnityEngine;
using Il2Cpp;
using System;
using System.Text;
using Il2CppTLD.Gear;

namespace IndoorsGreenery
{
    internal class SkillManager
    {
        internal static void InitializeGardeningSkill()
        {
            var gardeningSkill = new SkillDefinition()
            {
                Name = "Gardening",
                DisplayNameLocalized = new LocalizedString() { m_LocalizationID = "GAMEPLAY_IG_GardeningSkill" },
                TiersDescriptionLocalized = new[] 
                {
                    new LocalizedString() { m_LocalizationID = "GAMEPLAY_IG_GardeningSkillDesc1" },
                    new LocalizedString() { m_LocalizationID = "GAMEPLAY_IG_GardeningSkillDesc2" },
                    new LocalizedString() { m_LocalizationID = "GAMEPLAY_IG_GardeningSkillDesc3" },
                    new LocalizedString() { m_LocalizationID = "GAMEPLAY_IG_GardeningSkillDesc4" },
                    new LocalizedString() { m_LocalizationID = "GAMEPLAY_IG_GardeningSkillDesc5" }
                },
                TiersBenefitsLocalized = new[] 
                {
                    new LocalizedString() { m_LocalizationID = "GAMEPLAY_IG_GardeningBenefitTier1" },
                    new LocalizedString() { m_LocalizationID = "GAMEPLAY_IG_GardeningBenefitTier2" },
                    new LocalizedString() { m_LocalizationID = "GAMEPLAY_IG_GardeningBenefitTier3" },
                    new LocalizedString() { m_LocalizationID = "GAMEPLAY_IG_GardeningBenefitTier4" },
                    new LocalizedString() { m_LocalizationID = "GAMEPLAY_IG_GardeningBenefitTier5" } 
                },

                TierThresholds = new[] { 0, 20, 50, 100, 200 }, 
                IconBackgroundId = "ico_skill_gardening",
                ImageId = "ico_skill_gardening",
                IconId = "icoMap_rosehips"
            };
            FiligranisSkills.FiligranisSkills.RegisterSkill(gardeningSkill);
        }

        public static int GetSkillPointsOrLevel(bool _switch)
        {
            (int points, int level) = FiligranisSkills.FiligranisSkills.GetPointsAndTiers("Gardening");
            
            if (_switch)
            {
                return points;
            }
            else
            {
                return level + 1;
            }
        }

        public static float GetPointsFillAmmount()
        {
            float maxTier;
            if (GetSkillPointsOrLevel(false) == 1)
            {
                maxTier = 20;
            }
            else if (GetSkillPointsOrLevel(false) == 2)
            {
                maxTier = 50;
            }
            else if (GetSkillPointsOrLevel(false) == 3)
            {
                maxTier = 100;
            }
            else
            {
                maxTier = 200;
            }
            return GetSkillPointsOrLevel(true) / maxTier;
        }

        public static int GetRequiredLevelForItem(BlueprintData blueprint)
        {
            if (blueprint.name.Contains("Big"))
            {
                return 2;
            }
            else if (blueprint.name.Contains("Box"))
            {
                return 3;
            }
            else if (blueprint.name.Contains("Deco"))
            {
                return 4;
            }
            else if (blueprint.name.Contains("Humid"))
            {
                return 5;
            }
            else
            {
                return 1;
            }
        }

        public static void AddResearchPoints()
        {
            FiligranisSkills.FiligranisSkills.IncreaseSkillPoints("Gardening", 10);
        }
        public static void AddSowingOrHarvestPoints()
        {
            FiligranisSkills.FiligranisSkills.IncreaseSkillPoints("Gardening", 1);
        }
        public static void AddTreatmentPoints()
        {
            FiligranisSkills.FiligranisSkills.IncreaseSkillPoints("Gardening", 5);
        }
    }


}
