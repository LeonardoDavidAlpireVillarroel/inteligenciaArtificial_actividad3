using System;
using UnityEngine;
using IAEngine.Steering;

[Serializable]
public class BehaviorAndWeight
{
    // Usamos el componente de Unity que implementa la interfaz
    public MonoBehaviour behavior;
    public float weight;

    public ISteeringProvider GetProvider()
    {
        return behavior as ISteeringProvider;
    }
}