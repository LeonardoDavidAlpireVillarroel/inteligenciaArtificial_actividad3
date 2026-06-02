using System.Numerics;
using IAEngine.Steering;
using IAEngine.Movement.Agents;

namespace IAEngine.Movement.Algorithms
{
    // Algoritmo de evasión de obstáculos y paredes.
    // Lanza un raycast en la dirección de movimiento y desvía al agente
    // si detecta una colisión.
    public class ObstacleAndWallAvoidanceAlgorithm : SeekAlgorithm
    {
        private CollisionDetector detector_de_colisiones;
        private float distancia_de_evasión;
        private float longitud_de_raycast;

        public ObstacleAndWallAvoidanceAlgorithm(float maxAcc, float threshold,
            CollisionDetector detector, float distEva, float longRay)
            : base(maxAcc, threshold)
        {
            this.detector_de_colisiones = detector;
            this.distancia_de_evasión = distEva;
            this.longitud_de_raycast = longRay;
        }

        // Devuelve la colisión detectada sin aplicar steering
        // Útil para publicar el obstáculo en la Blackboard
        public Collision GetCollision()
        {
            Vector2 raycast = agent.velocity;
            if (raycast.LengthSquared() < 0.001f) return null;
            raycast = Vector2.Normalize(raycast) * longitud_de_raycast;
            return detector_de_colisiones.GetCollision(agent.position, raycast);
        }

        // Calcula el steering de evasión desplazando el objetivo
        // hacia la normal de la colisión detectada
        public override SteeringOutput GetSteering()
        {
            Collision colisión = GetCollision();
            if (colisión == null) return new SteeringOutput();

            Vector2 originalTargetPos = target.position;
            target.position = colisión.posición + (colisión.normal * distancia_de_evasión);

            SteeringOutput sOut = base.GetSteering();
            target.position = originalTargetPos;
            return sOut;
        }
    }
}