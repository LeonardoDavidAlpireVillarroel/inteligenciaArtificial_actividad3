using UnityEngine;

namespace IAEngine.Steering
{
    public class CollisionDetector
    {
        private LayerMask capa;

        public CollisionDetector(LayerMask wallLayer) => capa = wallLayer;

        public Collision GetCollision(System.Numerics.Vector2 posición, System.Numerics.Vector2 raycast)
        {
            Vector3 origin = new Vector3(posición.X, 0, posición.Y);
            Vector3 direction = new Vector3(raycast.X, 0, raycast.Y);

            if (Physics.Raycast(origin, direction.normalized, out RaycastHit hit, direction.magnitude, capa))
            {
                return new Collision
                {
                    posición = new System.Numerics.Vector2(hit.point.x, hit.point.z),
                    normal = new System.Numerics.Vector2(hit.normal.x, hit.normal.z)
                };
            }
            return null;
        }
    }
}