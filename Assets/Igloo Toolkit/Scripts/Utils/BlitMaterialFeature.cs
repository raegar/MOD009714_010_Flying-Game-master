using UnityEngine;
using UnityEngine.Rendering;
#if IGLOO_URP
using UnityEngine.Rendering.Universal;
#endif

namespace Igloo.Common
{
#if IGLOO_URP
    public class BlitMaterialFeature : ScriptableRendererFeature
    {
        class RenderPass : ScriptableRenderPass
        {
            private string profilingName;
            private Material material;
            private int materialPassIndex;

            private RTHandle source;
            private RTHandle tempTexture;

            public RenderPass(string profilingName, Material material, int passIndex)
            {
                this.profilingName = profilingName;
                this.material = material;
                this.materialPassIndex = passIndex;
            }

            public void SetSource(RTHandle source)
            {
                this.source = source;
            }

            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
            {
                var desc = renderingData.cameraData.cameraTargetDescriptor;
                desc.depthBufferBits = 0;

                RenderingUtils.ReAllocateIfNeeded(
                    ref tempTexture,
                    desc,
                    FilterMode.Bilinear,
                    TextureWrapMode.Clamp,
                    name: "_TempBlitMaterialTexture"
                );
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (material == null)
                    return;

                CommandBuffer cmd = CommandBufferPool.Get(profilingName);

                Blit(cmd, source, tempTexture, material, materialPassIndex);
                Blit(cmd, tempTexture, source);

                context.ExecuteCommandBuffer(cmd);
                CommandBufferPool.Release(cmd);
            }

            public override void OnCameraCleanup(CommandBuffer cmd)
            {
                // RTHandle is managed automatically, no ReleaseTemporaryRT needed
            }
        }

        [System.Serializable]
        public class Settings
        {
            public Material material;
            public int materialPassIndex = -1;
            public RenderPassEvent renderEvent = RenderPassEvent.AfterRenderingOpaques;
        }

        [SerializeField] private Settings settings = new Settings();

        private RenderPass renderPass;

        public Material Material
        {
            get => settings.material;
            set => settings.material = value;
        }

        public override void Create()
        {
            renderPass = new RenderPass(name, settings.material, settings.materialPassIndex);
            renderPass.renderPassEvent = settings.renderEvent;
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (renderingData.cameraData.camera.CompareTag("WarpBlendOutputCamera"))
            {
                renderPass.SetSource(renderer.cameraColorTargetHandle);
                renderer.EnqueuePass(renderPass);
            }
        }
    }
#else
    public class BlitMaterialFeature : MonoBehaviour
    {
        // Not used outside URP
    }
#endif
}