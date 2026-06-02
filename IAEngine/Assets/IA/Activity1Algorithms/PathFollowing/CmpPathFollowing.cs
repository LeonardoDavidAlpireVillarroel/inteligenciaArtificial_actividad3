using IAEngine.Movement.Algorithms;
using IAEngine.Steering;
using UnityEngine;
using IAEngine.Movement.Components.Agents;

namespace IAEngine.Movement.Components.Algorithms
{
    [RequireComponent(typeof(CmpKinematic))]
    public class CmpPathFollowing : MonoBehaviour, ISteeringProvider
    {
        [SerializeField] private float maxAcceleration = 10f;
        [SerializeField] private float thresholdDistance = 1f;
        [SerializeField] private float predictionTime = 0.2f; // Tiempo de predicción
        [SerializeField] private float objectivePhase = 1f;   // Look-ahead en el camino

        [SerializeField] private PathFollowingPoints path; // Arrastra tu objeto con los puntos aquí

        private PathFollowingAlgorithm pathFollowing;
        private bool isActive = false;

        private void Start()
        {
            if (path != null) Init(path);
        }

        public void Init(PathFollowingPoints newPath)
        {
            path = newPath;
            var kinematic = GetComponent<CmpKinematic>();

            pathFollowing = new PathFollowingAlgorithm(
                maxAcceleration, thresholdDistance, path, predictionTime, objectivePhase);

            pathFollowing.SetAgent(kinematic.GetAgent());
            isActive = true;
        }

        public SteeringOutput GetSteering()
        {
            if (!isActive || pathFollowing == null) return new SteeringOutput();
            return pathFollowing.GetSteering();
        }
    }
}