global using BTD_Mod_Helper.Extensions;
using MelonLoader;
using BTD_Mod_Helper;
using DrugMonkey;

[assembly: MelonInfo(typeof(DrugMonkey.DrugMonkey), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace DrugMonkey;

public class DrugMonkey : BloonsTD6Mod
{
    public override void OnApplicationStart()
    {
        ModHelper.Msg<DrugMonkey>("Drug Dealer Monkey loaded!");
    }
}