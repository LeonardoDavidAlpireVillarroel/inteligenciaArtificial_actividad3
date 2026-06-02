using System.Collections.Generic;
using IAEngine.Steering;
using NVec2 = System.Numerics.Vector2;

// Combina múltiples comportamientos de steering con pesos.
// El resultado se limita a la aceleración y rotación máximas.
public class BlendedSteering
{
    public List<BehaviorAndWeight> behaviors;
    public float maxAcceleration;
    public float maxRotation;

    public SteeringOutput GetSteering()
    {
        SteeringOutput sOut = new SteeringOutput();

        foreach (var bw in behaviors)
        {
            var provider = bw.GetProvider();
            if (provider == null) continue;

            SteeringOutput temp = provider.GetSteering();
            sOut.linear += temp.linear * bw.weight;
            sOut.angular += temp.angular * bw.weight;
        }

        // Limitar a los valores máximos
        if (sOut.linear.Length() > maxAcceleration)
            sOut.linear = NVec2.Normalize(sOut.linear) * maxAcceleration;

        if (System.Math.Abs(sOut.angular) > maxRotation)
            sOut.angular = (sOut.angular / System.Math.Abs(sOut.angular)) * maxRotation;

        return sOut;
    }
}