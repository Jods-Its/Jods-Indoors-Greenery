using MelonLoader;
using System.Reflection;

[assembly: AssemblyTitle(BuildInfo.ModName)]
[assembly: AssemblyCopyright($"Created by Jods-Its")]
[assembly: MelonAdditionalDependencies("GearToolbox")]

[assembly: AssemblyVersion(BuildInfo.ModVersion)]
[assembly: AssemblyFileVersion(BuildInfo.ModVersion)]
[assembly: MelonInfo(typeof(IndoorsGreenery.Implementations), BuildInfo.ModName, BuildInfo.ModVersion, BuildInfo.ModAuthor)]

[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonPriority(800)]

internal static class BuildInfo
{
	internal const string ModName = "Indoors Greenery";
	internal const string ModAuthor = "Jods-Its";
	internal const string ModVersion = "4.0.0";
}