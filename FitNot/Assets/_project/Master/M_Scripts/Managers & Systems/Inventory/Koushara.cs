using UnityEngine;
using Youssef;

namespace AyaOmar
{
    // Button onClick and the quick-slot key (see Inventory) both call UseFromInventory.
    public class Koushara : MonoBehaviour
    {
        public Item koushariItem;

        public void UseFromInventory()
        {
            HungerSystem.Instance.Eat(koushariItem.healingAmount);
            InventoryUIManager.Instance.ShowMinusTxt("eat");
            Destroy(gameObject);
        }
    }
}
