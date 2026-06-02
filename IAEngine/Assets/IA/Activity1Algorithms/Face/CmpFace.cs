using IAEngine.Movement.Components.Agents;
using IAEngine.Steering;
using UnityEngine;
using IAEngine.Movement.Algorithms;

namespace IAEngine.Movement.Components.Algorithms
{
    [RequireComponent(typeof(CmpKinematic))]
    public class CmpFace : MonoBehaviour, ISteeringProvider
    {
        [SerializeField] private CmpKinematic target;
        [SerializeField] private float maxAngularAcceleration;
        [SerializeField] private float maxRotation;
        [SerializeField] private float targetRange;
        [SerializeField] private float decelerationRange;
        [SerializeField] private float timeToTarget;

        private FaceAlgorithm DynamicFace;

        private void Start()
        {
            DynamicFace = new FaceAlgorithm(maxAngularAcceleration, maxRotation, targetRange, decelerationRange, timeToTarget);

            var myself = GetComponent<CmpKinematic>();
            DynamicFace.SetAgent(myself.GetAgent());
            DynamicFace.SetTarget(target.GetAgent());
        }

        public SteeringOutput GetSteering()
        {
            return DynamicFace.GetSteering();
        }
    }
}
