using UnityEngine;
using System;
using System.Collections.Generic;
using IAEngine.Formations;
using BB = IAEngine.Blackboard;

namespace IAEngine.Scenes
{
    // Experto que publica las posiciones de obstáculos detectados en la pizarra
    public class ObstacleDetectedExpert : BB.Expert
    {
        private List<Vector3> _pending = new List<Vector3>();
        private bool _hasNew = false;

        public void SetObstacles(List<Vector3> obstacles)
        {
            _pending = obstacles;
            _hasNew = obstacles.Count > 0;
        }

        public override float GetInsistence(BB.Blackboard bb) => _hasNew ? 1f : 0f;

        public override Action[] Run(BB.Blackboard bb)
        {
            bb.SetData("obstacles", new List<Vector3>(_pending));
            _hasNew = false;
            return Array.Empty<Action>();
        }
    }

    // Experto que limpia los obstáculos de la pizarra cuando ya no hay ninguno cerca
    public class ClearObstaclesExpert : BB.Expert
    {
        private List<CmpFormationAgent> _agents;
        private bool _shouldClear = false;

        public ClearObstaclesExpert(List<CmpFormationAgent> agents) => _agents = agents;
        public void RequestClear() => _shouldClear = true;

        public override float GetInsistence(BB.Blackboard bb)
            => _shouldClear && bb.HasKey("obstacles") ? 0.8f : 0f;

        public override Action[] Run(BB.Blackboard bb)
        {
            bb.RemoveKey("obstacles");
            foreach (var agent in _agents) agent.ClearObstacles();
            _shouldClear = false;
            return Array.Empty<Action>();
        }
    }

    // Controlador de la Escena 3.
    // La formación avanza en Z, detecta obstáculos y los publica en la pizarra.
    // Los agentes leen la pizarra y evaden los obstáculos cuando es necesario.
    public class Scene3Controller : MonoBehaviour
    {
        [Header("Movimiento")]
        [Tooltip("Transform que define el centro de la formación en movimiento")]
        [SerializeField] private Transform formationAnchor;
        [SerializeField] private float moveSpeed = 3f;

        [Header("Destino")]
        [Tooltip("La formación se detiene al llegar a este punto")]
        [SerializeField] private Transform destination;
        [SerializeField] private float stopDistance = 1f;

        [Header("Detección de obstáculos")]
        [Tooltip("Radio de detección de obstáculos alrededor de cada agente")]
        [SerializeField] private float detectionRadius = 5f;
        [SerializeField] private LayerMask obstacleLayer;

        private CmpFormationManager _formationManager;
        private List<CmpFormationAgent> _agents = new List<CmpFormationAgent>();

        private BB.Blackboard _bb;
        private ObstacleDetectedExpert _detectionExpert;
        private ClearObstaclesExpert _clearExpert;

        private bool _stopped = false;

        private void Start()
        {
            _formationManager = FindFirstObjectByType<CmpFormationManager>();

            // Recoger todos los agentes de la escena por tag
            var agentObjects = GameObject.FindGameObjectsWithTag("FormationAgent");
            foreach (var go in agentObjects)
            {
                var agent = go.GetComponent<CmpFormationAgent>();
                if (agent != null) _agents.Add(agent);
            }

            _bb = new BB.Blackboard();
            _detectionExpert = new ObstacleDetectedExpert();
            _clearExpert = new ClearObstaclesExpert(_agents);
            _bb.RegisterExpert(_detectionExpert);
            _bb.RegisterExpert(_clearExpert);
        }

        private void Update()
        {
            // Parar al llegar al destino
            if (!_stopped && destination != null)
            {
                float dist = Vector3.Distance(formationAnchor.position, destination.position);
                if (dist <= stopDistance) _stopped = true;
            }

            // Mover el anchor hacia adelante en Z
            if (!_stopped && formationAnchor != null)
                formationAnchor.position += Vector3.forward * moveSpeed * Time.deltaTime;

            // Detectar obstáculos y publicar en pizarra si los hay
            var detected = DetectObstacles();
            if (detected.Count > 0)
                _detectionExpert.SetObstacles(detected);
            else if (_bb.HasKey("obstacles"))
                _clearExpert.RequestClear();

            _bb.Update();

            // Pasar los obstáculos de la pizarra a cada agente cada frame
            if (_bb.HasKey("obstacles"))
            {
                var obstacles = _bb.GetValue<List<Vector3>>("obstacles");
                foreach (var agent in _agents)
                    agent.SetObstacles(obstacles);
            }
            else
            {
                foreach (var agent in _agents)
                    agent.ClearObstacles();
            }
        }

        // Detecta obstáculos cercanos a cada agente con OverlapSphere
        private List<Vector3> DetectObstacles()
        {
            var detected = new List<Vector3>();
            foreach (var agent in _agents)
            {
                var agentPos = new Vector3(
                    agent.GetAgentData().position.X, 0f,
                    agent.GetAgentData().position.Y);

                Collider[] hits = Physics.OverlapSphere(agentPos, detectionRadius, obstacleLayer);
                foreach (var hit in hits)
                {
                    Vector3 obsPos = hit.transform.position;
                    obsPos.y = 0f;
                    if (!detected.Contains(obsPos))
                        detected.Add(obsPos);
                }
            }
            return detected;
        }
    }
}