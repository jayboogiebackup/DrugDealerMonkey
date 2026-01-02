using BTD_Mod_Helper.Api.Towers;
using Il2Cpp;
using Il2CppAssets.Scripts.Models.Towers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrugMonkey
{
    internal class Meth : ModUpgrade<DrugDealerMonkey>
    {
        public override int Path => MIDDLE;

        public override int Tier => 3;

        public override int Cost => 10000;

        public override string Description => "Plug is now a tweaker smoking metal (Can pop leads now + damage upgrade)";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            var attackModel = towerModel.GetAttackModel();
            var weponModel = towerModel.GetWeapon();
            var projectileModel = weponModel.projectile;
            var damage = projectileModel.GetDamageModel().damage;

            projectileModel.pierce += 75;
            damage += 50;
            weponModel.rate /= 1;
            foreach (var weaponModel in towerModel.GetWeapons())           // Lead detection
            {
                weaponModel.projectile.GetDamageModel().immuneBloonProperties = BloonProperties.None;
            }
        }
    }
}
