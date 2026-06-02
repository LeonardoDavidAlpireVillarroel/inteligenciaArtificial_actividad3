using IAEngine.Steering;
using System.Collections.Generic;
using UnityEngine;

// Componente Unity que envuelve BlendedSteering.
// Combina múltiples behaviors con pesos desde el Inspector.
public class CmpBlender : MonoBehaviour, ISteeringProvider
{
    public float maxAcc;
    public float maxRot;
    public List<BehaviorAndWeight> behaviors;

    private BlendedSteering _blender;

    private void Awake()
        => _blender = new BlendedSteering { behaviors = behaviors, maxAcceleration = maxAcc, maxRotation = maxRot };

    // Expone la lógica pura para CmpPriority
    public BlendedSteering GetBlenderLogic()
    {
        if (_blender == null) Awake();
        return _blender;
    }

    public SteeringOutput GetSteering() => _blender.GetSteering();
}