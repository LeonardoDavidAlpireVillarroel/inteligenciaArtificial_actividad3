using IAEngine.Movement.Components.Agents;
using IAEngine.Steering;
using UnityEngine;
using IAEngine.Movement.Algorithms;


namespace IAEngine.Movement.Components.Algorithms
{
    [RequireComponent(typeof(CmpKinematic))]
    public class CmpSeek : MonoBehaviour, ISteeringProvider
    {
        [SerializeField] private CmpKinematic target;
        [SerializeField] private float maxAcceleration;
        [SerializeField] private float thresholdDistance;

        private SeekAlgorithm seek;
        private void Start()
        {
            seek = new SeekAlgorithm(maxAcceleration, thresholdDistance);

            var myself = gameObject.GetComponent<CmpKinematic>();
            seek.SetAgent(myself.GetAgent());
            seek.SetTarget(target.GetAgent());
        }
        public SteeringOutput GetSteering()
        {
            return seek.GetSteering();
        }
    }
}
