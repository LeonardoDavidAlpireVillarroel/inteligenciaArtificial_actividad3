using UnityEngine;
using System.Collections.Generic;
using IAEngine.Movement.Agents;
using IAEngine.Movement.Algorithms;
using IAEngine.Movement.Components.Agents;
using IAEngine.Movement.Components.Algorithms;
using IAEngine.Steering;

namespace IAEngine.Formations
{
    // Componente de agente para formaciones de nivel 2.
    // Combina Arrive al slot + Separación + Evasión de obstáculos.
    // El FormationManager le asigna su slot cada frame.
    [RequireComponent(typeof(CmpKinematic))]
    public class CmpFormationAgent : MonoBehaviour, ISteeringProvider
    {
        [Header("Arrive")]
        [SerializeField] private float maxAcceleration = 20f;
        [SerializeField] private float maxSpeed = 10f;
        [SerializeField] private float targetRadius = 0.2f;
        [SerializeField] private float slowRadius = 3f;
        [SerializeField] private float timeToTarget = 0.1f;

        [Header("Pesos de combinación")]
        [SerializeField] private float formationWeight = 1f;
        [SerializeField] private float separationWeight = 0.5f;

        [Header("Evasión de obstáculos")]
        [SerializeField] private float avoidRadius = 3f;
        [SerializeField] private float avoidForce = 15f;

        [SerializeField] private CmpFormationManager _formationManager;

        private AgKinematic _agentData;
        private ArriveAlgorithm _arrive;
        private CmpSeparation _separation;

        private bool _hasSlot = false;
        private bool _freeMode = false;
        private float _slotX, _slotZ;
        private float _freeX, _freeZ;

        // Posiciones de obstáculos recibidas desde la Blackboard
        private List<Vector3> _obstacles = new List<Vector3>();

        private void Start()
        {
            _agentData = GetComponent<CmpKinematic>().GetAgent();
            _arrive = new ArriveAlgorithm(maxAcceleration, maxSpeed, targetRadius, slowRadius, timeToTarget);
            _arrive.SetAgent(_agentData);
            _separation = GetComponent<CmpSeparation>();

            if (_formationManager == null)
                _formationManager = Object.FindFirstObjectByType<CmpFormationManager>();
        }

        public AgKinematic GetAgentData() => _agentData;
        public bool IsInFreeMode() => _freeMode;

        // Activa el modo libre — el agente ignora su slot y va al punto indicado
        public void SetFreeTarget(Vector3 pos)
        {
            _freeX = pos.x;
            _freeZ = pos.z;
            _freeMode = true;
        }

        // Vuelve al modo formación y limpia los obstáculos conocidos
        public void ResumeFormation()
        {
            _freeMode = false;
            _obstacles.Clear();
        }

        // Recibe las posiciones de obstáculos desde Scene3Controller vía Blackboard
        public void SetObstacles(List<Vector3> obstacles)
        {
            _obstacles = obstacles ?? new List<Vector3>();
        }

        public void ClearObstacles() => _obstacles.Clear();

        public SteeringOutput GetSteering()
        {
            if (_arrive == null) return new SteeringOutput();

            SteeringOutput result = new SteeringOutput();

            if (_freeMode)
            {
                // Modo libre: ir al punto indicado
                result = _arrive.GetSteering(new System.Numerics.Vector2(_freeX, _freeZ));
            }
            else
            {
                // Buscar el slot asignado por el FormationManager
                if (_formationManager != null)
                {
                    var targets = _formationManager.GetManager().GetSlotTargets();
                    foreach (var (ag, pos) in targets)
                    {
                        if (ag == _agentData)
                        {
                            _slotX = pos.x;
                            _slotZ = pos.z;
                            _hasSlot = true;
                            break;
                        }
                    }
                }

                if (!_hasSlot) return new SteeringOutput();

                result = _arrive.GetSteering(new System.Numerics.Vector2(_slotX, _slotZ));
                result.linear *= formationWeight;
                result.angular *= formationWeight;
            }

            // Separación entre agentes de la misma formación
            if (_separation != null)
            {
                SteeringOutput sep = _separation.GetSteering();
                result.linear += sep.linear * separationWeight;
                result.angular += sep.angular * separationWeight;
            }

            // Evasión de obstáculos: fuerza de repulsión proporcional a la distancia
            foreach (var obs in _obstacles)
            {
                var agentPos3D = new Vector3(_agentData.position.X, 0f, _agentData.position.Y);
                Vector3 dir = agentPos3D - obs;
                dir.y = 0f;
                float dist = dir.magnitude;

                if (dist < avoidRadius && dist > 0.001f)
                {
                    float force = avoidForce / dist;
                    result.linear += new System.Numerics.Vector2(
                        dir.normalized.x * force,
                        dir.normalized.z * force);
                }
            }

            return result;
        }
    }
}