using UnityEngine;

namespace IAEngine.Formations
{
    // Patrón 1: Línea horizontal centrada en el anchor
    // Escalable — funciona con cualquier número de agentes
    public class LinePattern : IFormationPattern
    {
        private Vector3 anchor;
        private float spacing;

        public LinePattern(Vector3 anchor, float spacing = 2f)
        {
            this.anchor = anchor;
            this.spacing = spacing;
        }

        public void SetAnchor(Vector3 a) => anchor = a;
        public Vector3 GetAnchorPoint() => anchor;
        public bool SupportsSlots(int n) => n >= 1;

        // Calcula el offset de cada slot centrado en el anchor
        public Vector3 GetSlotTransform(int i, int total)
        {
            float offset = (i - (total - 1) / 2f) * spacing;
            return new Vector3(offset, 0f, 0f);
        }
    }

    // Patrón 2: Círculo distribuido uniformemente
    // Escalable — el ángulo entre slots se ajusta al número de agentes
    public class CirclePattern : IFormationPattern
    {
        private Vector3 anchor;
        private float radius;

        public CirclePattern(Vector3 anchor, float radius = 3f)
        {
            this.anchor = anchor;
            this.radius = radius;
        }

        public void SetAnchor(Vector3 a) => anchor = a;
        public Vector3 GetAnchorPoint() => anchor;
        public bool SupportsSlots(int n) => n >= 1;

        // Distribuye los slots en ángulos iguales alrededor del anchor
        public Vector3 GetSlotTransform(int i, int total)
        {
            float angle = (2f * Mathf.PI / total) * i;
            return new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);
        }
    }

    // Patrón 3: V con un agente al frente
    // Escalable — los agentes se alternan izquierda/derecha hacia atrás
    public class VPattern : IFormationPattern
    {
        private Vector3 anchor;
        private float spacing;
        private float depth;

        public VPattern(Vector3 anchor, float spacing = 2f, float depth = 1.5f)
        {
            this.anchor = anchor;
            this.spacing = spacing;
            this.depth = depth;
        }

        public void SetAnchor(Vector3 a) => anchor = a;
        public Vector3 GetAnchorPoint() => anchor;
        public bool SupportsSlots(int n) => n >= 1;

        // Slot 0 va al frente, el resto alterna izquierda/derecha
        public Vector3 GetSlotTransform(int i, int total)
        {
            if (i == 0) return Vector3.zero;
            int rank = (i + 1) / 2;
            float side = (i % 2 == 1) ? -1f : 1f;
            return new Vector3(side * rank * spacing, 0f, -rank * depth);
        }
    }
}