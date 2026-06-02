using UnityEngine;
using System;
using IAEngine.Formations;
using BB = IAEngine.Blackboard.Blackboard;
using ExpertBase = IAEngine.Blackboard.Expert;

namespace IAEngine.Scenes
{
    // Experto que detecta la tecla pulsada y publica el patrón en la pizarra
    public class KeyboardExpert : ExpertBase
    {
        private CmpFormationManager.PatternType? _pending = null;

        public void SetRequest(CmpFormationManager.PatternType pattern) => _pending = pattern;

        public override float GetInsistence(BB bb) => _pending.HasValue ? 1f : 0f;

        public override Action[] Run(BB bb)
        {
            if (!_pending.HasValue) return Array.Empty<Action>();
            bb.SetData("requestedPattern", _pending.Value);
            _pending = null;
            return Array.Empty<Action>();
        }
    }

    // Experto que lee el patrón de la pizarra y cambia la formación
    public class FormationChangeExpert : ExpertBase
    {
        private CmpFormationManager _manager;
        public FormationChangeExpert(CmpFormationManager m) => _manager = m;

        public override float GetInsistence(BB bb) => bb.HasKey("requestedPattern") ? 0.9f : 0f;

        public override Action[] Run(BB bb)
        {
            if (!bb.HasKey("requestedPattern")) return Array.Empty<Action>();
            var pattern = bb.GetValue<CmpFormationManager.PatternType>("requestedPattern");
            bb.RemoveKey("requestedPattern");
            _manager.ChangePattern(pattern);
            return Array.Empty<Action>();
        }
    }

    // Controlador de la Escena 1.
    // Teclas 1/2/3 cambian el patrón de formación vía Blackboard.
    public class Scene1Controller : MonoBehaviour
    {
        [SerializeField] private CmpFormationManager formationManager;

        private BB _blackboard;
        private KeyboardExpert _keyboardExpert;
        private FormationChangeExpert _formationExpert;

        private void Start()
        {
            _blackboard = new BB();
            _keyboardExpert = new KeyboardExpert();
            _formationExpert = new FormationChangeExpert(formationManager);
            _blackboard.RegisterExpert(_keyboardExpert);
            _blackboard.RegisterExpert(_formationExpert);
        }

        private void Update()
        {
            // Detectar input y publicar petición en la pizarra
            if (Input.GetKeyDown(KeyCode.Alpha1)) _keyboardExpert.SetRequest(CmpFormationManager.PatternType.Line);
            else if (Input.GetKeyDown(KeyCode.Alpha2)) _keyboardExpert.SetRequest(CmpFormationManager.PatternType.Circle);
            else if (Input.GetKeyDown(KeyCode.Alpha3)) _keyboardExpert.SetRequest(CmpFormationManager.PatternType.V);

            _blackboard.Update();
        }
    }
}