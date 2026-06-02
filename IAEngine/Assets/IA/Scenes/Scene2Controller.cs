using UnityEngine;
using System;
using IAEngine.Formations;
using BB = IAEngine.Blackboard;

namespace IAEngine.Scenes
{
    // Experto que detecta un clic cercano a un agente y publica el rally point
    public class RallyPointExpert : BB.Expert
    {
        private Vector3 _pending;
        private bool _has = false;

        public void Set(Vector3 p) { _pending = p; _has = true; }

        public override float GetInsistence(BB.Blackboard bb) => _has ? 1f : 0f;

        public override Action[] Run(BB.Blackboard bb)
        {
            bb.SetData("rallyPoint", _pending);
            _has = false;
            return Array.Empty<Action>();
        }
    }

    // Experto que lee el rally point de la pizarra y mueve a todos los agentes
    public class RallyResponseExpert : BB.Expert
    {
        private CmpFormationManager _mgr;
        public RallyResponseExpert(CmpFormationManager m) => _mgr = m;

        public override float GetInsistence(BB.Blackboard bb) => bb.HasKey("rallyPoint") ? 0.9f : 0f;

        public override Action[] Run(BB.Blackboard bb)
        {
            var r = bb.GetValue<Vector3>("rallyPoint");
            bb.RemoveKey("rallyPoint");
            _mgr.SetAllFreeTarget(r);
            return Array.Empty<Action>();
        }
    }

    // Controlador de la Escena 2.
    // Click cerca de un agente → todos rompen formación y van al punto.
    // Opcionalmente, al llegar vuelven a la formación.
    public class Scene2Controller : MonoBehaviour
    {
        [Header("Configuración")]
        [Tooltip("Distancia máxima al agente más cercano para activar el rally")]
        [SerializeField] private float proximityThreshold = 5f;
        [SerializeField] private Camera mainCamera;

        [Header("Comportamiento tras llegar al objetivo")]
        [Tooltip("Si true, los agentes vuelven a la formación tras llegar al rally point")]
        [SerializeField] private bool resumeFormationAfterRally = false;
        [SerializeField] private float arrivalThreshold = 2f;

        private CmpFormationManager _formationManager;
        private BB.Blackboard _bb;
        private RallyPointExpert _rEx;
        private RallyResponseExpert _rrEx;

        private bool _rallyActive = false;
        private Vector3 _rallyPoint;

        private void Start()
        {
            _formationManager = FindFirstObjectByType<CmpFormationManager>();
            _bb = new BB.Blackboard();
            _rEx = new RallyPointExpert();
            _rrEx = new RallyResponseExpert(_formationManager);
            _bb.RegisterExpert(_rEx);
            _bb.RegisterExpert(_rrEx);
            if (mainCamera == null) mainCamera = Camera.main;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0)) HandleClick();
            _bb.Update();

            // Comprobar si todos llegaron al rally point para volver a formación
            if (_rallyActive && resumeFormationAfterRally) CheckArrival();
        }

        // Lanza un rayo al plano del suelo y comprueba si hay un agente cerca del clic
        private void HandleClick()
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
            if (!groundPlane.Raycast(ray, out float distance)) return;

            Vector3 clickPoint = ray.GetPoint(distance);
            clickPoint.y = 0f;

            foreach (var slot in _formationManager.GetManager().GetSlots())
            {
                Vector3 agentPos = new Vector3(slot.agent.position.X, 0f, slot.agent.position.Y);
                if (Vector3.Distance(agentPos, clickPoint) <= proximityThreshold)
                {
                    _rEx.Set(clickPoint);
                    _rallyPoint = clickPoint;
                    _rallyActive = true;
                    return;
                }
            }
        }

        // Cuando todos llegan al rally point, mueve el anchor y retoma la formación
        private void CheckArrival()
        {
            foreach (var slot in _formationManager.GetManager().GetSlots())
            {
                Vector3 agentPos = new Vector3(slot.agent.position.X, 0f, slot.agent.position.Y);
                if (Vector3.Distance(agentPos, _rallyPoint) > arrivalThreshold) return;
            }

            _formationManager.transform.position = _rallyPoint;
            _rallyActive = false;
            _formationManager.ResumeFormation();
        }
    }
}