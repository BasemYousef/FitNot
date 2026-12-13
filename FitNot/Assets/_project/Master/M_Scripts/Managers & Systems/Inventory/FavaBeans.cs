using UnityEngine;
using Youssef;

namespace AyaOmar
{
    // Button onClick and the quick-slot key (see Inventory) both call UseFromInventory.
    public class FavaBeans : MonoBehaviour
    {
        public Item beansItem;

        public void UseFromInventory()
        {
            HungerSystem.Instance.Eat(beansItem.healingAmount);
            InventoryUIManager.Instance.ShowMinusTxt("eat");
            Destroy(gameObject);
        }
    }
}
