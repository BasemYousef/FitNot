using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AyaOmar
{
    public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        public static T Instance;
        private void Awake()
        {
            RegisterSingleton();
        }

        protected void RegisterSingleton()
        {
            if (Instance == null)
            {
                Instance = this as T;
            }
            else if (Instance != this)
            {
                // remove only the extra component: the GameObject can hold other managers (InventoryManager has two)
                Debug.LogWarning($"Duplicate {typeof(T).Name} on '{name}'; keeping the one on '{Instance.name}'.", this);
                Destroy(this);
            }
        }
    }

}
