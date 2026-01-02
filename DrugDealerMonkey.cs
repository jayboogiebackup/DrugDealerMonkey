using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.TowerSets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrugMonkey
{
    internal class DrugDealerMonkey : ModTower
    {
        public override TowerSet TowerSet => TowerSet.Primary;

        public override string BaseTower => TowerType.DartMonkey;

        public override bool Use2DModel => base.Use2DModel;

        public override int Cost => 420;

        public override string DisplayName => "Drug Dealer Monkey";

        public override string Description => "Monkey you call late at night for herbs and spices.";

        public override int TopPathUpgrades => 0;

        public override int MiddlePathUpgrades => 4;

        public override int BottomPathUpgrades => 1;

        public override void ModifyBaseTowerModel(TowerModel towerModel)
        {
            var attackModel = towerModel.GetAttackModel();
            var weponModel = towerModel.GetWeapon();
            var projectileModel = weponModel.projectile;
            var damage = projectileModel.GetDamageModel().damage;

            towerModel.range += 18;
            attackModel.range += 18;
            weponModel.rate /= 2;
            projectileModel.pierce = 25;
            damage = 25;
        }
    }
}
