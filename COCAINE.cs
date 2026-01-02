using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrugMonkey
{
    internal class COCAINE : ModUpgrade<DrugDealerMonkey>
    {
        public override int Path => MIDDLE;

        public override int Tier => 4;

        public override int Cost => 95000;

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            var attackModel = towerModel.GetAttackModel();
            var weponModel = towerModel.GetWeapon();
            var projectileModel = weponModel.projectile;
            var damage = projectileModel.GetDamageModel().damage;

            projectileModel.pierce += 125;
            damage += 100;
            towerModel.range += 12;
            attackModel.range += 12;
            weponModel.rate -= 1;
        }
    }
}
