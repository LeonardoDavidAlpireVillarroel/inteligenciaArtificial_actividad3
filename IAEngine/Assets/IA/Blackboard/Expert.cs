using System;

namespace IAEngine.Blackboard
{
    // Clase base para todos los expertos de la pizarra.
    // Cada experto evalúa el estado de la pizarra y propone acciones
    // con un nivel de insistencia (0 = no actuar, 1 = máxima prioridad).
    public abstract class Expert
    {
        // Devuelve cuánto quiere actuar este experto ahora mismo
        public abstract float GetInsistence(Blackboard blackboard);

        // Ejecuta la lógica del experto y devuelve las acciones resultantes
        public abstract Action[] Run(Blackboard blackboard);
    }
}