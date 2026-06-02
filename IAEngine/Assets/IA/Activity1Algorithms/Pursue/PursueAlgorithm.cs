using IAEngine.Movement.Agents;
using IAEngine.Steering;
using System.Numerics;

namespace IAEngine.Movement.Algorithms
{
    public class PursueAlgorithm : SeekAlgorithm
    {
        private float maxPrediction;

        public PursueAlgorithm(float maxAcceleration, float maxPrediction)
            : base(maxAcceleration,maxPrediction) 
        {
            this.maxPrediction = maxPrediction;
        }


        public override SteeringOutput GetSteering()
        {
            Vector2 direction = target.position - agent.position;
            float distance = direction.Length();

            float speed = agent.velocity.Length();

            float prediction;
            if (speed <= distance / maxPrediction)
            {
                prediction = maxPrediction;
            }
            else
            {
                prediction = distance / speed;
            }

            Vector2 realPosition = target.position;

            target.position = realPosition + (target.velocity * prediction);

            SteeringOutput sOut = base.GetSteering();

            target.position = realPosition;

            return sOut;
        }
    }
}