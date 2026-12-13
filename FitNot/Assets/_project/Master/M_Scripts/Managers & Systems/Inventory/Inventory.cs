using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AyaOmar
{
    public class Inventory : MonoBehaviour
    {
        public bool[] isFull;
        public GameObject[] slots;
        public string[] itemType;

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;
            if (kb.digit1Key.wasPressedThisFrame) QuickUse<Koushara>(i => i.UseFromInventory());
            if (kb.digit2Key.wasPressedThisFrame) QuickUse<FavaBeans>(i => i.UseFromInventory());
            if (kb.digit3Key.wasPressedThisFrame) QuickUse<Water>(i => i.UseFromInventory());
            if (kb.digit4Key.wasPressedThisFrame) QuickUse<BombUsed>(i => i.Use());
        }

        // Every held item has its own button copy, so use only the first matching one: one key press = one item.
        private void QuickUse<T>(Action<T> use) where T : Component
        {
            foreach (GameObject slot in slots)
            {
                T item = slot.GetComponentInChildren<T>();
                if (item != null)
                {
                    use(item);
                    return;
                }
            }
        }
    }
}
