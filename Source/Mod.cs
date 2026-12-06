using System.Reflection;
using HarmonyLib;
using Verse;

namespace Lilly.CheatEdit
{
    public sealed class LillyCheatEditMod : Mod
    {
        public LillyCheatEditMod(ModContentPack content) : base(content)
        {
            Harmony harmony = new Harmony("lilly.cheatedit");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}
