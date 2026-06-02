using System;
using System.Collections.Generic;

namespace IAEngine.Blackboard
{
    // Pizarra compartida. No usa Singleton — se instancia donde se necesite.
    public class Blackboard
    {
        private List<BlackboardData> entries = new List<BlackboardData>();
        private List<Expert> experts = new List<Expert>();

        // Escribe o actualiza un valor en la pizarra
        public void SetData(string key, object value)
        {
            BlackboardData existing = GetDataByKey(key);
            if (existing != null)
            {
                existing.value = value;
                existing.type = value?.GetType();
            }
            else
            {
                entries.Add(new BlackboardData(key, value));
            }
        }

        // Devuelve la entrada completa por clave, o null si no existe
        public BlackboardData GetDataByKey(string key)
        {
            foreach (var entry in entries)
                if (entry.key == key) return entry;
            return null;
        }

        // Devuelve el valor casteado al tipo T
        public T GetValue<T>(string key)
        {
            var data = GetDataByKey(key);
            if (data == null) return default;
            return data.GetValue<T>();
        }

        public bool HasKey(string key) => GetDataByKey(key) != null;

        public void RemoveKey(string key) => entries.RemoveAll(e => e.key == key);

        public void RegisterExpert(Expert expert)
        {
            if (!experts.Contains(expert))
                experts.Add(expert);
        }

        public void UnregisterExpert(Expert expert) => experts.Remove(expert);

        // Árbitro: ejecuta el experto con mayor insistencia (solo si > 0)
        public Action[] Update()
        {
            if (experts.Count == 0) return null;

            Expert bestExpert = null;
            float bestInsistence = float.MinValue;

            foreach (var expert in experts)
            {
                float insistence = expert.GetInsistence(this);
                if (insistence > bestInsistence)
                {
                    bestInsistence = insistence;
                    bestExpert = expert;
                }
            }

            if (bestExpert == null || bestInsistence <= 0f) return null;
            return bestExpert.Run(this);
        }
    }
}
