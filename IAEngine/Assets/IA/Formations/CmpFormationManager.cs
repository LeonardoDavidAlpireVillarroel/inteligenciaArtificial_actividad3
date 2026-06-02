using UnityEngine;
using System.Collections.Generic;
using IAEngine.Movement.Agents;

namespace IAEngine.Formations
{
    // Componente Unity que gestiona la formación en escena.
    // Busca agentes por tag, los registra en el FormationManager
    // y actualiza el anchor cada frame si dynamicAnchor está activo.
    public class CmpFormationManager : MonoBehaviour
    {
        public enum PatternType { Line, Circle, V }

        [Header("Agentes")]
        [Tooltip("Tag que deben tener los GameObjects que participan en la formación")]
        [SerializeField] private string agentTag = "FormationAgent";

        [Header("Patrón inicial")]
        [SerializeField] private PatternType initialPattern = PatternType.Line;

        [Header("Parámetros de patrones")]
        [SerializeField] private float lineSpacing = 2.5f;
        [SerializeField] private float circleRadius = 3.5f;
        [SerializeField] private float vSpacing = 2f;
        [SerializeField] private float vDepth = 1.5f;

        [Header("Anchor")]
        [Tooltip("Transform de referencia para el centro de la formación. Si está vacío usa este GameObject.")]
        [SerializeField] private Transform anchorTransform;
        [Tooltip("Si true, el anchor se actualiza cada frame (útil para formaciones en movimiento)")]
        [SerializeField] private bool dynamicAnchor = false;

        private FormationManager _manager;
        private Vector3 _anchor;
        private bool _agentsRegistered = false;
        private List<CmpFormationAgent> agents = new List<CmpFormationAgent>();

        private void Start()
        {
            // Buscar todos los agentes con el tag indicado
            GameObject[] tagged = GameObject.FindGameObjectsWithTag(agentTag);
            foreach (var go in tagged)
            {
                var agent = go.GetComponent<CmpFormationAgent>();
                if (agent != null) agents.Add(agent);
            }

            _anchor = GetAnchorPosition();
            _manager = new FormationManager(BuildPattern(initialPattern));
        }

        private void Update()
        {
            // Esperar a que todos los agentes estén inicializados antes de registrarlos
            if (!_agentsRegistered) { TryRegisterAgents(); return; }
            if (!_manager.IsValid()) return;

            // Actualizar el anchor solo si la formación se mueve
            if (dynamicAnchor) UpdateAnchor();
        }

        // Intenta registrar los agentes una vez todos tengan su AgKinematic listo
        private void TryRegisterAgents()
        {
            foreach (var a in agents)
            {
                if (a == null) continue;
                if (a.GetAgentData() == null) return;
            }

            foreach (var a in agents)
                if (a != null) _manager.AddAgent(a.GetAgentData());

            _agentsRegistered = true;
        }

        // Cambia el patrón activo — los agentes se dirigen a sus nuevos slots
        public void ChangePattern(PatternType t) => _manager.SetPattern(BuildPattern(t));

        // Saca a todos los agentes de la formación y los envía a un punto libre
        public void SetAllFreeTarget(Vector3 pos)
        {
            foreach (var a in agents) a?.SetFreeTarget(pos);
        }

        // Devuelve a todos los agentes a la formación
        public void ResumeFormation()
        {
            foreach (var a in agents) a?.ResumeFormation();
        }

        public FormationManager GetManager() => _manager;

        // Actualiza el anchor del patrón activo con la posición actual del Transform
        private void UpdateAnchor()
        {
            _anchor = GetAnchorPosition();
            if (_manager.CurrentPattern is LinePattern lp) lp.SetAnchor(_anchor);
            else if (_manager.CurrentPattern is CirclePattern cp) cp.SetAnchor(_anchor);
            else if (_manager.CurrentPattern is VPattern vp) vp.SetAnchor(_anchor);
        }

        private Vector3 GetAnchorPosition()
        {
            Transform t = anchorTransform != null ? anchorTransform : transform;
            return new Vector3(t.position.x, 0f, t.position.z);
        }

        // Construye el patrón indicado con el anchor y parámetros actuales
        private IFormationPattern BuildPattern(PatternType type)
        {
            return type switch
            {
                PatternType.Line => (IFormationPattern)new LinePattern(_anchor, lineSpacing),
                PatternType.Circle => new CirclePattern(_anchor, circleRadius),
                PatternType.V => new VPattern(_anchor, vSpacing, vDepth),
                _ => new LinePattern(_anchor, lineSpacing)
            };
        }
    }
}