using UnityEngine;
using IAEngine.Steering;
using IAEngine.Movement.Algorithms;
using IAEngine.Movement.Components.Agents;

namespace IAEngine.Movement.Components.Algorithms
{
    // Componente Unity que envuelve ObstacleAndWallAvoidanceAlgorithm.
    // Detecta obstáculos con raycast y calcula steering de evasión.
    [RequireComponent(typeof(CmpKinematic))]
    public class CmpObstacleAvoidance : MonoBehaviour, ISteeringProvider
    {
        [SerializeField] private LayerMask wallLayer;
        [SerializeField] private float raycastLength = 4f;
        [SerializeField] private float evasionDistance = 2f;
        [SerializeField] private float maxAcceleration = 15f;

        private ObstacleAndWallAvoidanceAlgorithm _algorithm;

        private void Start()
        {
            var detector = new CollisionDetector(wallLayer);
            _algorithm = new ObstacleAndWallAvoidanceAlgorithm(
                maxAcceleration, 0f, detector, evasionDistance, raycastLength);

            _algorithm.SetAgent(GetComponent<CmpKinematic>().GetAgent());

            // Target dummy necesario para la herencia de SeekAlgorithm
            var dummyTarget = new Movement.Agents.AgKinematic(
                System.Numerics.Vector2.Zero, 0f, System.Numerics.Vector2.Zero, 0f);
            _algorithm.SetTarget(dummyTarget);
        }

        public SteeringOutput GetSteering() => _algorithm.GetSteering();

        // Comprueba si hay un obstáculo en la dirección de movimiento.
        // Devuelve true y su posición en mundo si lo detecta.
        public bool TryDetectObstacle(out Vector3 obstaclePosition)
        {
            obstaclePosition = Vector3.zero;
            if (_algorithm == null) return false;

            var collision = _algorithm.GetCollision();
            if (collision == null) return false;

            obstaclePosition = new Vector3(collision.posición.X, 0f, collision.posición.Y);
            return true;
        }
    }
}