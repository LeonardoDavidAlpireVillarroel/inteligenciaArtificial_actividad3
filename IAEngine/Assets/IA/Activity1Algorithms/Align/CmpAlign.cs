using IAEngine.Movement.Algorithms;
using IAEngine.Movement.Components.Agents;
using IAEngine.Steering;
using UnityEngine;

namespace IAEngine.Movement.Components.Algorithms
{
    [RequireComponent(typeof(CmpKinematic))]
    public class CmpAlign : MonoBehaviour, ISteeringProvider
    {
        [SerializeField] private CmpKinematic target;
        [SerializeField] private float maxAngularAcceleration;
        [SerializeField] private float maxRotation;
        [SerializeField] private float targetRange;
        [SerializeField] private float decelerationRange;
        [SerializeField] private float timeToTarget;

        private AlignAlgorithm DynamicAlign;

        private void Start()
        {
            DynamicAlign = new AlignAlgorithm(maxAngularAcceleration, maxRotation, targetRange, decelerationRange, timeToTarget);

            var myself = GetComponent<CmpKinematic>();
            DynamicAlign.SetAgent(myself.GetAgent());
            DynamicAlign.SetTarget(target.GetAgent());
        }

        public SteeringOutput GetSteering()
        {
            return DynamicAlign.GetSteering();
        }
    }
}
