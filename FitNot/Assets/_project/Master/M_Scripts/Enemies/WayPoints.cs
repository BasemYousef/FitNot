using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace AyaOmar
{
    public class WayPoints : MonoBehaviour
    {
        private List<Transform> wayPoints = new List<Transform>();
        [SerializeField] private GameObject point;
        private Transform wayPointsParent;
        [SerializeField] private int wayPointsRange = 10; 
        int numOfPoints = 10;
        private void Awake()
        {
            wayPointsParent = GameObject.FindGameObjectWithTag(Tags.WayPoints).transform;
        }
        private void Start()
        {
            for(int i=0;i< numOfPoints; i++)
            {
                GameObject ClonePoint = Instantiate(point, gameObject.transform.position, Quaternion.identity);
                ClonePoint.transform.parent = wayPointsParent;
                Vector3 position = new Vector3(gameObject.transform.position.x + Random.Range(-wayPointsRange, wayPointsRange), transform.position.y,
                    gameObject.transform.position.z + Random.Range(-wayPointsRange, wayPointsRange));
                // a point off the baked NavMesh can't be walked to, so snap it (enemies off the mesh keep the raw point)
                if (NavMesh.SamplePosition(position, out NavMeshHit hit, 5f, NavMesh.AllAreas)) position = hit.position;
                ClonePoint.transform.position = position;

                wayPoints.Add(ClonePoint.transform);
            }
        }
        // the points are separate objects under a shared parent, so they outlive the enemy unless removed
        private void OnDestroy()
        {
            foreach (Transform t in wayPoints)
            {
                if (t != null) Destroy(t.gameObject);
            }
        }
        public List<Transform> GetWayPoints()
        {
            return wayPoints;
        }
    }
}
