using UnityEngine;

namespace OffsetLab.Tide
{
    [ExecuteAlways, RequireComponent(typeof(TextMesh))]
    public sealed class SignFace : MonoBehaviour
    {
        private TextMesh sign;
        private Renderer surface;
        private MaterialPropertyBlock block;

        private void OnEnable()
        {
            sign=GetComponent<TextMesh>();
            surface=GetComponent<Renderer>();
            block=new MaterialPropertyBlock();
            Font.textureRebuilt+=Bind;
            Bind(sign.font);
        }

        private void Bind(Font asset)
        {
            if (!asset || !sign || sign.font!=asset || !surface) return;
            block.SetTexture("_MainTex",asset.material.mainTexture);
            surface.SetPropertyBlock(block);
        }

        private void OnDisable() => Font.textureRebuilt-=Bind;
    }
}
