using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Youssef;

namespace AyaOmar
{
    public class DummyMummy : MonoBehaviour, IAttackable
    {
        private Animator animator;
        private string ATTACK_PARAM = "isAttacking";
        [SerializeField] private GameObject itemDrop;
        [SerializeField] private GameObject weapon;
        
        private bool isDie;
        private bool stopInstantiate;
        private void Awake()
        {
            animator = GetComponent<Animator>();
            stopInstantiate = true;
        }
        public void Attack()
        {
            animator.SetBool(ATTACK_PARAM, true);
        }
        private HealthManager healthManager;
        private void Update()
        {
            DropItem();
        }
        private void DropItem()
        {
            if (healthManager == null) healthManager = GetComponent<HealthManager>();
            isDie = healthManager.isDead;
            Vector3 itemPos = transform.position;
            itemPos.y = transform.position.y + 1;
            if (isDie && stopInstantiate)
            {
                GameObject cloneItem = Instantiate(itemDrop, itemPos, transform.rotation);
                stopInstantiate = false;
                
            }
            
        }
        public void DestroyWeapon()
        {
            Destroy(weapon);
        }
        public void HideMummyColider()
        {
            gameObject.GetComponent<BoxCollider>().enabled = false;

        }
    }
}
