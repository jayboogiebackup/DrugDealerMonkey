using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrugMonkey
{
    internal class EnergyDrink : ModUpgrade<DrugDealerMonkey>
    {
        public override int Path => BOTTOM;

        public override int Tier => 1;

        public override int Cost => 1500;

        public override string Description => "Increases the miles the plug can dive (range)";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            var attackModel = towerModel.GetAttackModel();
            var weponModel = towerModel.GetWeapon();
            var projectileModel = weponModel.projectile;
            var damage = projectileModel.GetDamageModel().damage;

            towerModel.range += 32;
            attackModel.range += 32;
        }
    }
}
