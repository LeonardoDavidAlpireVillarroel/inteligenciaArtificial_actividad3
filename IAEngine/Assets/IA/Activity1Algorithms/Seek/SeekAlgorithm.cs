using IAEngine.Movement.Agents;
using IAEngine.Steering;
using System.Numerics;

namespace IAEngine.Movement.Algorithms
{
    public class SeekAlgorithm
    {
        protected AgKinematic agent;
        protected AgKinematic target;

        protected float maxAcceleration;

        //CONSTRUCTOR
        public SeekAlgorithm(float maxAcceleration, float thresholdDistance)
        {
            this.maxAcceleration = maxAcceleration;
        }

        public void SetAgent(AgKinematic agent) { this.agent = agent; }
        public void SetTarget(AgKinematic target) { this.target = target; }


        public virtual SteeringOutput GetSteering()
        {
            SteeringOutput sOut = new SteeringOutput();
            sOut.linear = target.position - agent.position;

            Vector2 direction = target.position - agent.position;


            direction = Vector2.Normalize(direction);
            sOut.linear = direction * maxAcceleration;
            sOut.angular = 0f;

            return sOut;
        }
    }
}
