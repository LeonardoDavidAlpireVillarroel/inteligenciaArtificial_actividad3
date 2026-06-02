using UnityEngine;

namespace IAEngine.Scenes
{
    // Cámara que sigue a un Transform manteniendo un offset fijo.
    // Útil para seguir el anchor de la formación en la Escena 3.
    public class CmpFollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 15f, -10f);

        private void LateUpdate()
        {
            if (target == null) return;
            transform.position = target.position + offset;
            transform.LookAt(target);
        }
    }
}