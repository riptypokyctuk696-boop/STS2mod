using System.Reflection;
using BaseLib.Patches.Localization;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace STS2mod.Code;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "STS2mod";

    public static void Initialize()
    {
        DefaultLoc.Set(ModId, "eng");
        new Harmony(ModId).PatchAll(Assembly.GetExecutingAssembly());
    }
}
