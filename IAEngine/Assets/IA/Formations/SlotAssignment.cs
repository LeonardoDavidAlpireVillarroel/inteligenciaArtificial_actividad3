using IAEngine.Movement.Agents;

namespace IAEngine.Formations
{
    // Relaciona un agente con su índice dentro de la formación
    public class SlotAssignment
    {
        public AgKinematic agent;
        public int slotIndex;

        public SlotAssignment(AgKinematic agent, int slotIndex = 0)
        {
            this.agent = agent;
            this.slotIndex = slotIndex;
        }
    }
}