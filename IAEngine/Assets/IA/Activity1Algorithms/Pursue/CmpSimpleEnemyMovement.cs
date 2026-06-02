using UnityEngine;

namespace IAEngine.Movement.Components.Utils
{
    public class CmpSimpleEnemyMovement : MonoBehaviour
    {
        [Header("Configuración de Movimiento")]
        [SerializeField] private float speed = 5f;
        [SerializeField] private bool moveInCircle = false;
        [SerializeField] private float circleRadius = 5f;

        private float _angle;

        void Update()
        {
            if (moveInCircle)
            {
                // Movimiento circular para probar interceptación
                _angle += speed * Time.deltaTime;
                float x = Mathf.Cos(_angle) * circleRadius;
                float z = Mathf.Sin(_angle) * circleRadius;
                transform.position = new Vector3(x, 0, z);
            }
            else
            {
                // Movimiento lineal simple
                transform.Translate(Vector3.forward * speed * Time.deltaTime);
            }
        }
    }
}