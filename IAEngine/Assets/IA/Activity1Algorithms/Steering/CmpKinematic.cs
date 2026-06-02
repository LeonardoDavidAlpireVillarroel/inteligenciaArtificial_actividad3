using IAEngine.Movement.Agents;
using IAEngine.Steering;
using UnityEngine;

namespace IAEngine.Movement.Components.Agents
{
    // Componente de movimiento base. Aplica el SteeringOutput al AgKinematic
    // y sincroniza la posición con el Transform de Unity.
    // El SteeringProvider se asigna manualmente desde el Inspector.
    public class CmpKinematic : MonoBehaviour
    {
        [Tooltip("Componente que provee el steering (CmpBlender, CmpFormationAgent, etc.)")]
        [SerializeField] private MonoBehaviour steeringProvider;

        private AgKinematic agent;
        private Vector3 previousPosition;

        private void Awake()
        {
            // Inicializa el agente con la posición y orientación actuales del Transform
            agent = new AgKinematic(
                new System.Numerics.Vector2(transform.position.x, transform.position.z),
                transform.rotation.eulerAngles.y * Mathf.Deg2Rad,
                System.Numerics.Vector2.Zero,
                0f
            );
        }

        private void Update()
        {
            if (steeringProvider != null && steeringProvider is ISteeringProvider provider)
            {
                // Actualiza el AgKinematic con el steering calculado
                agent.Update(provider.GetSteering(), Time.deltaTime);
            }
            else
            {
                // Sin proveedor: sincroniza el AgKinematic con el Transform externo
                Vector3 currentPosition = transform.position;
                Vector3 velocity = (currentPosition - previousPosition) / Time.deltaTime;
                agent.velocity = new System.Numerics.Vector2(velocity.x, velocity.z);
                agent.position = new System.Numerics.Vector2(currentPosition.x, currentPosition.z);
                agent.orientation = transform.rotation.eulerAngles.y * Mathf.Deg2Rad;
                previousPosition = currentPosition;
            }

            // Aplicar posición y rotación al Transform de Unity
            transform.position = new Vector3(agent.position.X, 0, agent.position.Y);
            float angle = agent.orientation * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, angle, 0);
        }

        public AgKinematic GetAgent() => agent;
    }
}