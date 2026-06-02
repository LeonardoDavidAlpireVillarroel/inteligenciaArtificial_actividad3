using System;

namespace IAEngine.Blackboard
{
    // Entrada de datos en la pizarra. Estructura clave-valor genérica.
    public class BlackboardData
    {
        public string key;
        public Type type;
        public object value;

        public BlackboardData(string key, object value)
        {
            this.key = key;
            this.value = value;
            this.type = value?.GetType();
        }

        // Devuelve el valor casteado al tipo T
        public T GetValue<T>()
        {
            if (value is T typed) return typed;
            return default;
        }
    }
}