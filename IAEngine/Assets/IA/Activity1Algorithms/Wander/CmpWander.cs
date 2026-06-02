using IAEngine.Movement.Components.Agents;
using IAEngine.Steering;
using UnityEngine;
using IAEngine.Movement.Algorithms;

namespace IAEngine.Movement.Components.Algorithms
{
    [RequireComponent(typeof(CmpKinematic))]
    public class CmpDynamicWander : MonoBehaviour, ISteeringProvider
    {
        [SerializeField] private float maxAngularAcceleration;
        [SerializeField] private float maxRotation;
        [SerializeField] private float targetRange;
        [SerializeField] private float decelerationRange;
        [SerializeField] private float timeToTarget;
        [SerializeField] private float wanderDistance;
        [SerializeField] private float wanderRadius;
        [SerializeField] private float maxOrientationRatio;
        [SerializeField] private float maxAcceleration;

        private WanderAlgorithm dynamicWander;

        private void OnDrawGizmos()
        {
            // 1. Dibujamos el círculo frente al agente
            // Usamos transform.forward para que el círculo siempre esté delante de la "cara" del cubo
            Vector3 centroCirculo = transform.position + transform.forward * wanderDistance;

            Gizmos.color = Color.cyan;
            // Dibujamos el aro del círculo
            Gizmos.DrawWireSphere(centroCirculo, wanderRadius);

            // 2. Opcional: Dibujar una línea desde el agente al centro del círculo
            Gizmos.color = Color.grey;
            Gizmos.DrawLine(transform.position, centroCirculo);
        }
        private void Start()
        {
            dynamicWander = new WanderAlgorithm(
                maxAngularAcceleration, maxRotation, targetRange, decelerationRange, timeToTarget,
                wanderDistance, wanderRadius, maxOrientationRatio, maxAcceleration);

            var myself = GetComponent<CmpKinematic>();
            dynamicWander.SetAgent(myself.GetAgent());

        }

        public SteeringOutput GetSteering()
        {
            return dynamicWander.GetSteering();
        }

    }
}
