using IAEngine.Steering;
using System;
using System.Numerics;

namespace IAEngine.Movement.Algorithms
{
    public class FaceAlgorithm : AlignAlgorithm
    {


        public FaceAlgorithm(float maxAngularAcceleration, float maxRotation, float targetRange, float decelerationRange, float timeToTarget)
            : base(maxAngularAcceleration, maxRotation, targetRange, decelerationRange, timeToTarget)
        {
        }

        public override SteeringOutput GetSteering()
        {
            // 1. Calcular dirección (Objetivo - Agente)
            Vector2 direction = target.position - agent.position;

            if (direction.LengthSquared() < 0.001f) return new SteeringOutput();

            // 2. Calcular orientación objetivo usando Atan2
            // En tu sistema X-Z (3D), usamos X e Y del Vector2
            float desiredOrientation = (float)Math.Atan2(direction.X, direction.Y);

            // 3. Delegación: Establecer orientación y llamar a Align
            float originalOrientation = target.orientation;
            target.orientation = desiredOrientation;

            // Align se encarga de la rotación física
            SteeringOutput sOut = base.GetSteering();

            // Restauramos el estado del target
            target.orientation = originalOrientation;

            return sOut;
        }
    }
}
