using UnityEngine;
using System.Linq; // Necesario para usar .Select

namespace IAEngine.Utils
{
    public static class VectorExtensions
    {
        // Convierte un array completo de Unity a Numerics
        public static System.Numerics.Vector2[] ToNumericsArray(this Vector2[] unityArray)
        {
            if (unityArray == null) return new System.Numerics.Vector2[0];

            return unityArray.Select(v => new System.Numerics.Vector2(v.x, v.y)).ToArray();
        }

        // Convierte un solo Vector2 de Unity a Numerics
        public static System.Numerics.Vector2 ToNumerics(this Vector2 v)
        {
            return new System.Numerics.Vector2(v.x, v.y);
        }

        // Convierte un solo Vector2 de Numerics a Unity
        public static Vector2 ToUnity(this System.Numerics.Vector2 v)
        {
            return new Vector2(v.X, v.Y);
        }
    }
}