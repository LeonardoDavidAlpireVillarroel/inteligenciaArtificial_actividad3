using IAEngine.Movement.Agents;
using IAEngine.Steering;
using System;
using System.Numerics;

namespace IAEngine.Movement.Algorithms
{
    public class PathFollowingAlgorithm : SeekAlgorithm
    {
        // Cambiamos a Kinematic para tener acceso a .velocity
        private AgKinematic reusableTarget = new AgKinematic();

        private PathFollowingPoints path;
        private float predictionTime;
        private float pathOffset;
        private int index;

        public PathFollowingAlgorithm(float maxAcc, float threshold, PathFollowingPoints path, float predictionTime, float pathOffset)
            : base(maxAcc, threshold)
        {
            this.path = path;
            this.predictionTime = predictionTime;
            this.pathOffset = pathOffset;
            this.index = 0;
        }

        public override SteeringOutput GetSteering()
        {
            if (agent == null || path == null || path.Length == 0)
                return new SteeringOutput();

            Vector2 futurePos = agent.position + (agent.velocity * predictionTime);

            index = path.GetClosestPoint(futurePos, index);

            int targetIndex = Math.Clamp(index + (int)pathOffset, 0, path.Length - 1);
            Vector2 targetPos = path.GetPointPosition(targetIndex);

            reusableTarget.position = targetPos;
            base.SetTarget(reusableTarget);

            return base.GetSteering();
        }
    }
}