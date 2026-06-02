using UnityEngine;
using System.Collections.Generic;
using IAEngine.Steering;
using IAEngine.Movement.Algorithms;

namespace IAEngine.Movement.Components.Algorithms
{
    public class CmpPriority : MonoBehaviour, ISteeringProvider
    {
        [Tooltip("El umbral de activación para cada grupo")]
        [SerializeField] private float epsilon = 0.1f; // [cite: 168]

        [Tooltip("Lista de grupos (Blenders) ordenados por prioridad (el 0 es el V.I.P)")]
        [SerializeField] private List<CmpBlender> priorityGroups; // [cite: 167]

        private PrioritySteering _priorityLogic;

        private void Awake()
        {
            // Inicializamos la lógica pura (la que no es MonoBehaviour)
            _priorityLogic = new PrioritySteering(); // [cite: 173]
            _priorityLogic.epsilon = epsilon; // [cite: 168]
            _priorityLogic.groups = new List<BlendedSteering>(); // [cite: 167]

            // Pasamos la lógica de cada CmpBlender a nuestra lista de grupos
            foreach (var cmp in priorityGroups)
            {
                if (cmp != null)
                {
                    _priorityLogic.groups.Add(cmp.GetBlenderLogic());
                }
            }
        }

        public SteeringOutput GetSteering()
        {
            // Delegamos la decisión a la clase de lógica pura
            return _priorityLogic.GetSteering(); // [cite: 174]
        }
    }
}