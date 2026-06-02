using IAEngine.Movement.Agents;
using IAEngine.Movement.Algorithms;
using IAEngine.Movement.Components.Agents;
using IAEngine.Steering;
using System.Collections.Generic;
using UnityEngine;

namespace IAEngine.Movement.Components.Algorithms
{
    [RequireComponent(typeof(CmpKinematic))]
    public class CmpSeparation : MonoBehaviour, ISteeringProvider
    {
        [Header("Configuración")]
        [SerializeField] private float maxAcceleration = 10f;
        [SerializeField] private float satisfactionRadius = 2f;
        [SerializeField] private float repulsionCoefficient = 10f;
        [SerializeField] private float searchRadius = 5f;

        private SeparationAlgorithm _separation;
        private List<AgKinematic> _neighbors = new List<AgKinematic>();

        private void Start()
        {
            _separation = new SeparationAlgorithm(maxAcceleration, satisfactionRadius, repulsionCoefficient);
            _separation.SetAgent(GetComponent<CmpKinematic>().GetAgent());
        }

        public SteeringOutput GetSteering()
        {
            FindNeighbors();
            _separation.SetTargets(_neighbors);
            return _separation.GetSteering();
        }

        private void FindNeighbors()
        {
            _neighbors.Clear();
            // Buscar todos los CmpKinematic en la escena
            CmpKinematic[] allAgents = Object.FindObjectsByType<CmpKinematic>(FindObjectsSortMode.None);

            foreach (var other in allAgents)
            {
                if (other.gameObject != this.gameObject)
                {
                    float dist = Vector3.Distance(transform.position, other.transform.position);
                    if (dist < searchRadius)
                    {
                        _neighbors.Add(other.GetAgent());
                    }
                }
            }
        }
    }
}