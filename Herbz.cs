using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrugMonkey
{
    internal class Herbz : ModUpgrade<DrugDealerMonkey>
    {
        public override int Path => MIDDLE;

        public override int Tier => 1;

        public override int Cost => 710;

        public override string Description => "Make the plug have better stuff (Do more damage)";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            var attackModel = towerModel.GetAttackModel();
            var weponModel = towerModel.GetWeapon();
            var projectileModel = weponModel.projectile;
            var damage = projectileModel.GetDamageModel().damage;

            projectileModel.pierce += 10;
            damage += 10;
        }
    }
}
