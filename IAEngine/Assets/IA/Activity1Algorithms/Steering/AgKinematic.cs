using IAEngine.Steering;
using System.Numerics;
using System;

namespace IAEngine.Movement.Agents
{
    public class AgKinematic
    {
        public Vector2 position;
        public float orientation;

        public Vector2 velocity;
        public float rotation;

        public AgKinematic()
        {
            this.position = Vector2.Zero;
            this.velocity = Vector2.Zero;
            this.orientation = 0f;
            this.rotation = 0f;
        }
        public AgKinematic(Vector2 position, float orientation, Vector2 velocity, float rotation)
        {
            this.position = position;
            this.orientation = orientation;
            this.velocity = velocity;
            this.rotation = rotation;
        }

        public void Update(SteeringOutput sOut, float dt)
        {
            float drag = 0.9f;
            velocity *= (float)Math.Pow(drag, dt * 10f);
            rotation *= (float)Math.Pow(drag, dt * 10f);

            // Actualiza la velocidad con la aceleración proporcionada
            velocity += sOut.linear * dt;
            rotation += sOut.angular * dt;

            // Aplica el movimiento
            position += velocity * dt;
            orientation += rotation * dt;

            orientation = (float)Math.Atan2(Math.Sin(orientation), Math.Cos(orientation));
        }
    }
}
