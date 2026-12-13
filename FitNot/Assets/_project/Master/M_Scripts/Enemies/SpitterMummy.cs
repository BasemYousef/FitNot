using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Youssef;

namespace AyaOmar
{
    public class SpitterMummy :MonoBehaviour,IAttackable
    {

        [SerializeField] private Spit spitPrefab;
        [SerializeField] private GameObject _spitEffect;
        [SerializeField] private float spitVelocity = 8f;
        [SerializeField] private GameObject itemDrop;
        [SerializeField] private GameObject mummyHealthBar;

        private Animator animator;
        [SerializeField] private Transform spitPosition;
        private bool isDie;
        private bool stopInstantiate;

        private void Awake()
        {
            stopInstantiate = true;
            animator = GetComponent<Animator>();
           // Destroy(gameObject, 30f);
        }
        public void Attack()
        {
            animator.SetBool(AnimParams.IsAttacking, true);
        }
        public void SpitRampUpSFX()
        {
            AudioManager.Instance.PlaySpatialSfx("spit ramp up", transform.position);
        }
        public void SpawnSpitprojectile()
        {
            AudioManager.Instance.PlaySpatialSfx("spit", transform.position);
            GameObject spitEffect = Instantiate(_spitEffect, spitPosition.position, spitPosition.rotation);
            Spit spit = Instantiate(spitPrefab, spitPosition.position, spitPosition.rotation);
            Vector3 direction = GameManager.Instance.GetPlayerRef().transform.position - spitPosition.transform.position;
            direction = new Vector3(direction.x, Mathf.Max(direction.y, 0.75f), direction.z);
            spit.GetComponent<Rigidbody>().linearVelocity = direction.normalized * spitVelocity;
            Destroy(spitEffect, 1.5f);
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
                Instantiate(itemDrop, itemPos, transform.rotation);
                stopInstantiate = false;
            }
        }
        public void DestroyMummy()
        {
            Destroy(gameObject);
        }
        public void HideMummyHealthBar()
        {
            mummyHealthBar.SetActive(false);
        }
    }

}
