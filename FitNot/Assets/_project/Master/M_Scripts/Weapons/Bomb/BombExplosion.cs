using System.Collections.Generic;
using UnityEngine;
using Youssef;

public class BombExplosion : MonoBehaviour
{
    [SerializeField] private GameObject bombFuse;
    [SerializeField] private Transform bombfuseTransform;
    
    public GameObject explosionPrefab;
    public float explosionForce = 10f;
    public float explosionRadius = 5f;
    private float countdownSeconds = 5f;
    private bool isExploded = false;
    public Transform explosion;
    private List<GameObject> otherObjs = new List<GameObject>();
    private void Start()
    {
        StartCountdown();

    }

    private void StartCountdown()
    {
        GameObject cloneBombFuse = Instantiate(bombFuse, bombfuseTransform.position, bombfuseTransform.rotation);
        AudioManager.Instance.PlaySpatialSfx("fuse sizzle", transform.position);
        Invoke(nameof(Explode), countdownSeconds);
        Destroy(cloneBombFuse, countdownSeconds);

    }

    private void Explode()
    {
       
        if (!isExploded)
        {
            isExploded = true;

            // Instantiate explosion particle effect
            Instantiate(explosionPrefab, explosion.position, transform.rotation);
            AudioManager.Instance.PlaySpatialSfx("explosion", transform.position);
            

            // Apply explosion force to surrounding objects
            Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
            foreach (Collider hitCollider in colliders)
            {
                Rigidbody rb = hitCollider.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
                    //hitCollider.GetComponent<HealthManager>().startingHealth = 0;
                }
            }
            foreach (GameObject obj in otherObjs)
            {
                obj.GetComponent<HealthManager>().TakeDamage(100);
            }

        }

        Destroy(gameObject);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Tags.SpitterMummy) || other.CompareTag(Tags.MeleeMummy))
        {
            otherObjs.Add(other.gameObject);

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(Tags.SpitterMummy) || other.CompareTag(Tags.MeleeMummy))
        {
             otherObjs.Remove(other.gameObject);

        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
        Gizmos.color = Color.yellow;
    }
}
