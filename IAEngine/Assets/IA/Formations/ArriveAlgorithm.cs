using NVec2 = System.Numerics.Vector2;
using IAEngine.Movement.Agents;
using IAEngine.Steering;

namespace IAEngine.Movement.Algorithms
{
    // Arrive: mueve el agente hacia un objetivo desacelerando al acercarse.
    // Recibe la posición destino directamente como Vector2 (X, Z).
    public class ArriveAlgorithm
    {
        private AgKinematic agent;
        private float maxAcceleration;
        private float maxSpeed;
        private float targetRadius; // distancia a la que se considera "llegado"
        private float slowRadius;   // distancia a la que empieza a frenar
        private float timeToTarget;

        public ArriveAlgorithm(float maxAcceleration, float maxSpeed,
            float targetRadius, float slowRadius, float timeToTarget)
        {
            this.maxAcceleration = maxAcceleration;
            this.maxSpeed = maxSpeed;
            this.targetRadius = targetRadius;
            this.slowRadius = slowRadius;
            this.timeToTarget = timeToTarget;
        }

        public void SetAgent(AgKinematic a) => agent = a;

        // Calcula el steering hacia la posición objetivo
        public SteeringOutput GetSteering(NVec2 targetPosition)
        {
            SteeringOutput s = new SteeringOutput();
            if (agent == null) return s;

            NVec2 dir = targetPosition - agent.position;
            float dist = dir.Length();

            // Ya llegó — no hacer nada
            if (dist < targetRadius) return s;

            // Velocidad objetivo: máxima si está lejos, proporcional si está cerca
            float targetSpeed = dist > slowRadius
                ? maxSpeed
                : maxSpeed * (dist / slowRadius);

            NVec2 targetVel = NVec2.Normalize(dir) * targetSpeed;
            s.linear = (targetVel - agent.velocity) / timeToTarget;

            // Limitar a la aceleración máxima
            if (s.linear.Length() > maxAcceleration)
                s.linear = NVec2.Normalize(s.linear) * maxAcceleration;

            return s;
        }
    }
}