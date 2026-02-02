using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace LoadingSystem
{
    public abstract class AAssetReferenseTSO<T> : ScriptableObject where T : UnityEngine.Object
    {
        [SerializeField] private AssetReferenceT<T> asset;

        private T _asset;

        public void GetReference(Action<T> OnAssetSuccessfullyLoaded)
        {
            if (_asset != null)
            {
                OnAssetSuccessfullyLoaded(_asset);
                return;
            }

            asset.LoadAssetAsync().Completed += OnAssetLoadCompleted;

            void OnAssetLoadCompleted(AsyncOperationHandle<T> handle)
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    _asset = handle.Result;
                    OnAssetSuccessfullyLoaded(handle.Result);
                }
                else
                {
                    Debug.Log("Loading asset failed");
                }
            }
        }

        public void Release()
        {
            _asset = null;
            asset.ReleaseAsset();
        }
    }
}