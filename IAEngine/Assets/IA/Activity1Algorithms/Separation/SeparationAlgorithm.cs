using System;
using System.Collections.Generic;
using System.Numerics;
using IAEngine.Steering;
using IAEngine.Movement.Agents;

namespace IAEngine.Movement.Algorithms
{
    public class SeparationAlgorithm : ISteeringProvider
    {
        protected AgKinematic agent;
        protected List<AgKinematic> targets; // Lista de vecinos cercanos

        private float satisfactionRadious; // Distancia a la que empiezan a separarse
        private float repulsionCoefficient; // Fuerza de la repulsión
        private float maxAcceleration;

        public SeparationAlgorithm(float maxAcceleration, float satisfactionRadious, float decayCoefficient)
        {
            this.maxAcceleration = maxAcceleration;
            this.satisfactionRadious = satisfactionRadious;
            this.repulsionCoefficient = decayCoefficient;
            this.targets = new List<AgKinematic>();
        }

        public void SetAgent(AgKinematic agent) => this.agent = agent;
        public void SetTargets(List<AgKinematic> targets) => this.targets = targets;

        public SteeringOutput GetSteering()
        {
            SteeringOutput sOut = new SteeringOutput();

            foreach (AgKinematic target in targets)
            {
                // 1. Calcular la dirección desde el vecino hacia el agente (repulsión)
                Vector2 direction = agent.position - target.position;
                float distance = direction.Length();

                if (distance < satisfactionRadious && distance > 0)
                {
                    // 2. Calcular la fuerza (Ley del cuadrado inverso sugerida en IA dinámica)
                    // Cuanto más cerca, la fuerza crece exponencialmente
                    float strength = Math.Min(repulsionCoefficient / (distance * distance), maxAcceleration);

                    // 3. Sumar al vector lineal final
                    direction = Vector2.Normalize(direction);
                    sOut.linear += strength * direction;
                }
            }

            // 4. Limitar la aceleración final al máximo permitido
            if (sOut.linear.Length() > maxAcceleration)
            {
                sOut.linear = Vector2.Normalize(sOut.linear) * maxAcceleration;
            }

            return sOut;
        }
    }
}
