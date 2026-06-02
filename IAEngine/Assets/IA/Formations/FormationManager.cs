using System.Collections.Generic;
using UnityEngine;
using IAEngine.Movement.Agents;

namespace IAEngine.Formations
{
    // Gestor de formaciones de nivel 2.
    // Los agentes se mueven autónomamente hacia sus slots asignados.
    // No usa Singleton — se instancia en CmpFormationManager.
    public class FormationManager
    {
        private List<SlotAssignment> slots = new List<SlotAssignment>();
        private IFormationPattern pattern;

        public IFormationPattern CurrentPattern => pattern;
        public int AgentCount => slots.Count;

        public FormationManager(IFormationPattern initialPattern)
        {
            this.pattern = initialPattern;
        }

        // Cambia el patrón activo y recalcula los índices
        public void SetPattern(IFormationPattern newPattern)
        {
            pattern = newPattern;
            UpdateSlotAssignments();
        }

        // Añade un agente a la formación si el patrón lo soporta
        public bool AddAgent(AgKinematic agent)
        {
            if (!pattern.SupportsSlots(slots.Count + 1)) return false;
            slots.Add(new SlotAssignment(agent));
            UpdateSlotAssignments();
            return true;
        }

        // Elimina un agente de la formación y recalcula índices
        public bool RemoveAgent(AgKinematic agent)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].agent == agent)
                {
                    slots.RemoveAt(i);
                    UpdateSlotAssignments();
                    return true;
                }
            }
            return false;
        }

        // Reasigna los índices de todos los slots tras cualquier cambio
        private void UpdateSlotAssignments()
        {
            for (int i = 0; i < slots.Count; i++)
                slots[i].slotIndex = i;
        }

        // Calcula la posición mundial de cada slot y la asocia a su agente.
        // Requiere mínimo 2 agentes para considerarse una formación válida.
        public List<(AgKinematic agent, Vector3 targetPosition)> GetSlotTargets()
        {
            var result = new List<(AgKinematic, Vector3)>();
            if (slots.Count <= 1) return result;

            Vector3 anchor = pattern.GetAnchorPoint();

            foreach (var slot in slots)
            {
                Vector3 offset = pattern.GetSlotTransform(slot.slotIndex, slots.Count);
                Vector3 worldPos = anchor + offset;
                result.Add((slot.agent, worldPos));
            }

            return result;
        }

        // Una formación es válida si tiene más de un agente
        public bool IsValid() => slots.Count > 1;

        public List<SlotAssignment> GetSlots() => slots;
    }
}