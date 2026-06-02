using System.Collections.Generic;
using IAEngine.Steering;

public class PrioritySteering
{
    public List<BlendedSteering> groups;
    public float epsilon;

    public SteeringOutput GetSteering()
    {
        SteeringOutput sOut = new SteeringOutput();

        foreach (var group in groups)
        {
            sOut = group.GetSteering();

            if (sOut.linear.Length() > epsilon || System.Math.Abs(sOut.angular) > epsilon)
                return sOut;
        }

        return sOut;
    }
}