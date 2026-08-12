using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class WitnessPoint : MonoBehaviour
{
    public List<PointAndAngle> connectedPointsWithAngles;

    public bool isEndPoint = false;

    [System.Serializable]
    public struct PointAndAngle
    {
        public WitnessPoint point;
        public int angle;
    }

    public WitnessPoint AngleIsPossible(float checkedAngle, out int pairAngle)
    {
        pairAngle = -9999;
        foreach (PointAndAngle anglePair in connectedPointsWithAngles)
        {
            if (checkedAngle >= anglePair.angle - 15 && checkedAngle <= anglePair.angle + 15)
            {
                pairAngle = anglePair.angle;
                return anglePair.point;
            }
        }
        return null;
    }

    public static bool AngleWithinRange(PointAndAngle point, float checkedAngle, out int outAngle) 
    {
        outAngle = -9999;
        if (checkedAngle >= point.angle - 15 && checkedAngle <= point.angle + 15)
        {
            outAngle = point.angle;
            return true;
        }
        return false;
    }

    public int GetAngleFromPoint(WitnessPoint point)
    {
        foreach (PointAndAngle anglePair in connectedPointsWithAngles)
        {
            if(anglePair.point == point)
            {
                return anglePair.angle;
            }
        }
        return -9999;
    }

/*    public bool AngleIsPossible(float checkedAngle, out int outAngle)
    {
        outAngle = -9999;
        foreach (int angle in possibleAngles)
        {
            if(checkedAngle >= angle - 15 && checkedAngle <= angle + 15)
            {
                outAngle = angle;
                return true;
            }
        }
        return false;
    }*/

/*    public WitnessPoint ReturnPossiblePoint(float checkedAngle)
    {
        foreach (WitnessPoint point in connectedPoints)
        {
            if (point.AngleIsPossible()) ;
        }
        return null;
    }*/
}
