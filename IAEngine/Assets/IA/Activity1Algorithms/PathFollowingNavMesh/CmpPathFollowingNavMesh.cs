using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using IAEngine.Steering;
using NetVec2 = System.Numerics.Vector2;

public class CmpPathFollowingNavMesh : MonoBehaviour, ISteeringProvider
{
    public Transform goal;
    public float targetRange = 1.5f;
    public float maxAcceleration = 5f;

    private NavMeshAgent _navAgent;
    private Vector3[] _pathCorners;
    private int _currentNodeIndex = 0;

    private void Awake()
    {
        _navAgent = GetComponent<NavMeshAgent>();
        if (_navAgent != null)
        {
            _navAgent.updatePosition = false;
            _navAgent.updateRotation = false;
        }
    }

    private void Update()
    {
        if (_navAgent != null && goal != null)
        {
            _navAgent.nextPosition = transform.position; // Sincronización manual
            _navAgent.SetDestination(goal.position);

            // Validamos el camino para evitar el IndexOutOfRangeException
            if (_navAgent.path.status == NavMeshPathStatus.PathComplete || _navAgent.path.status == NavMeshPathStatus.PathPartial)
            {
                _pathCorners = _navAgent.path.corners;
                // Si el camino cambió drásticamente, reiniciamos el índice de forma segura
                if (_currentNodeIndex >= _pathCorners.Length) _currentNodeIndex = 0;
            }
        }
        CheckProgress();
    }

    private void CheckProgress()
    {
        if (_pathCorners == null || _pathCorners.Length == 0 || _currentNodeIndex >= _pathCorners.Length) return;

        float distance = Vector3.Distance(transform.position, _pathCorners[_currentNodeIndex]);
        if (distance < targetRange && _currentNodeIndex < _pathCorners.Length - 1)
        {
            _currentNodeIndex++;
        }
    }

    public SteeringOutput GetSteering()
    {
        SteeringOutput sOut = new SteeringOutput();
        // Validación de seguridad para el índice
        if (_pathCorners == null || _pathCorners.Length == 0 || _currentNodeIndex >= _pathCorners.Length)
            return sOut;

        Vector3 targetPos = _pathCorners[_currentNodeIndex];
        Vector2 dirUnity = new Vector2(targetPos.x - transform.position.x, targetPos.z - transform.position.z);

        if (dirUnity.magnitude > 0)
        {
            dirUnity = dirUnity.normalized * maxAcceleration;
            sOut.linear = new NetVec2(dirUnity.x, dirUnity.y);
        }
        return sOut;
    }
}