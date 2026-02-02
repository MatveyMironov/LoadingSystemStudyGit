using LoadingSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Testing
{
    public class SpriteInstantiatorMB : MonoBehaviour
    {
        [SerializeField] private SpriteAssetReferenseSO spriteAssetReferense;
        [SerializeField] private Image image;

        public void Load()
        {
            spriteAssetReferense.GetReference(OnReferenceRecieved);
        }

        public void Release()
        {
            spriteAssetReferense.Release();
        }

        private void OnReferenceRecieved(Sprite sprite)
        {
            image.sprite = sprite;
        }
    }
}