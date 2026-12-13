using UnityEngine;

namespace AyaOmar
{
    public class BombUsed : MonoBehaviour
    {
        private Animator player;
        public Item ItemData;

        private void Start()
        {
            player = GameManager.Instance.GetPlayerRef().GetComponent<Animator>();
        }

        // Button onClick and the quick-slot key (see Inventory) both call Use.
        public void Use()
        {
            InventoryUIManager.Instance.ShowMinusTxt(null);
            player.SetTrigger(AnimParams.Bomb);
            Destroy(gameObject);
        }
    }
}
