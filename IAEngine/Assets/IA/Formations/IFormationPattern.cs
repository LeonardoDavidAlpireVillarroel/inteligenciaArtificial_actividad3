using UnityEngine;

namespace IAEngine.Formations
{
    // Interfaz que todo patrón de formación debe implementar
    public interface IFormationPattern
    {
        // Devuelve el offset local del slot en la formación
        Vector3 GetSlotTransform(int slotIndex, int totalSlots);

        // Devuelve el punto de anclaje (centro) de la formación
        Vector3 GetAnchorPoint();

        // Indica si el patrón soporta n agentes
        bool SupportsSlots(int slotCount);
    }
}