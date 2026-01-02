using BTD_Mod_Helper.Api.Display;
using Il2CppAssets.Scripts.Unity.Display;
using UnityEngine;

namespace DrugMonkey
{
    // BASE (0-0-0)
    internal class DrugDealerMonkeyDisplay : ModTowerDisplay<DrugDealerMonkey>
    {
        public override string BaseDisplay => Generic2dDisplay;
        public override float Scale => 1f;

        public override void ModifyDisplayNode(UnityDisplayNode node)
        {
            Set2DTexture(node, "player");
            Apply2DFix(node);
        }

        public override bool UseForTower(params int[] tiers)
        {
            return tiers[0] == 0;
        }

        private static void Apply2DFix(UnityDisplayNode node)
        {
            foreach (var spriteRenderer in node.GetComponentsInChildren<SpriteRenderer>())
            {
                // Create completely new material with Unlit shader
                var newMaterial = new Material(Shader.Find("Unlit/Transparent"));
                newMaterial.mainTexture = spriteRenderer.material.mainTexture;
                spriteRenderer.material = newMaterial;

                // Texture settings
                spriteRenderer.material.mainTexture.filterMode = FilterMode.Point;
                spriteRenderer.material.mainTexture.wrapMode = TextureWrapMode.Clamp;

                // Aggressive render settings
                spriteRenderer.sortingLayerName = "UI";
                spriteRenderer.sortingOrder = 32767; // Maximum value
                spriteRenderer.material.renderQueue = 4000; // Overlay range

                // Completely disable depth testing
                spriteRenderer.material.SetInt("_ZWrite", 0);
                spriteRenderer.material.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
                spriteRenderer.material.SetInt("_Cull", 0);

                // Force alpha blending
                spriteRenderer.material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                spriteRenderer.material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            }

            // Position adjustment - much higher above terrain
            node.transform.localPosition += new Vector3(0, 2.0f, -2.0f);

            // Disable any mesh renderers that might conflict
            foreach (var meshRenderer in node.GetComponentsInChildren<MeshRenderer>())
            {
                meshRenderer.enabled = false;
            }
        }
    }
}