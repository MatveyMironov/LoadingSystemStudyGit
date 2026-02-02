using LoadingSystem;
using UnityEngine;

namespace Testing
{
    public class GameObjectInstantiatorMB : MonoBehaviour
    {
        [SerializeField] private GameObjectAssetReferenseSO gameObjectAssetReferense;

        public void Load()
        {
            gameObjectAssetReferense.GetReference(OnReferenceRecieved);
        }

        public void Release()
        {
            gameObjectAssetReferense.Release();
        }

        private void OnReferenceRecieved(GameObject gameObject)
        {
            Instantiate(gameObject);
        }
    }
}