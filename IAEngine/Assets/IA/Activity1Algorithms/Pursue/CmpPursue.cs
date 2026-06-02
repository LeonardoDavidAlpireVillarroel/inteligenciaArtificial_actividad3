using IAEngine.Movement.Components.Agents;
using IAEngine.Steering;
using UnityEngine;
using IAEngine.Movement.Algorithms;


namespace IAEngine.Movement.Components.Algorithms
{
    [RequireComponent(typeof(CmpKinematic))]
    public class CmpPursue : MonoBehaviour, ISteeringProvider
    {
        [SerializeField] private CmpKinematic target;
        [SerializeField] private float maxAcceleration;
        [SerializeField] private float maxPrediction; 

        private PursueAlgorithm pursue;
        private void Start()
        {
            pursue = new PursueAlgorithm(maxAcceleration, maxPrediction);

            var myself = gameObject.GetComponent<CmpKinematic>();
            pursue.SetAgent(myself.GetAgent());
            pursue.SetTarget(target.GetAgent());
        }
        public SteeringOutput GetSteering()
        {
            return pursue.GetSteering();
        }
    }
}
