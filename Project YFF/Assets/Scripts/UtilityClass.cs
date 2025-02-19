using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public static class UtilityClass
{
    public static Vector2 GetForward(Vector2 start, Vector2 end)
    {
        Vector2 forward = Vector2.zero;
        forward.x = end.x - start.x;
        forward.y = end.y - start.y;
        return forward.normalized;
    }
    public static Vector3 ClampVector(Vector3 vector, Vector3 minVector, Vector3 maxVector)
    {
        Vector3 tempVector = Vector3.zero;


        if (vector.x < minVector.x)
        {
            tempVector.x = minVector.x;
        }
        else if (vector.x > maxVector.x)
        {
            tempVector.x = maxVector.x;
        }

        if (vector.y < minVector.y)
        {
            tempVector.y = minVector.y;
        }
        else if (vector.y > maxVector.y)
        {
            tempVector.y = maxVector.y;
        }

        if (vector.x < minVector.x)
        {
            tempVector.x = minVector.x;
        }
        else if (vector.x > maxVector.x)
        {
            tempVector.x = maxVector.x;
        }

        return tempVector;
    }
    public static Vector2 RandomVector2(Vector2 min, Vector2 max)
    {
        Vector2 randomVector = Vector2.zero;
        randomVector.x = Random.Range(min.x, max.x);
        randomVector.y = Random.Range(min.y, max.y);
        return randomVector;
    }
    public static float GetAngleFromDirection(Vector2 direction)
    {
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    public static float AngleBetweenTwoDirections(Vector2 direction1, Vector2 direction2)
    {
        direction1.Normalize();
        direction2.Normalize();

        if (direction1 == Vector2.zero || direction2 == Vector2.zero)
        {
            return 0;
        }

        float dot = Vector2.Dot(direction1, direction2);

        dot = Mathf.Clamp(dot, -1.0f, 1.0f);

        return Mathf.Abs(Mathf.Acos(dot) * Mathf.Rad2Deg);
    }


    public static bool IsBetween(float number, float min, float max)
    {
        if (number >= min && number <= max)
        {
            return true;
        }
        return false;
    }

    public static bool IntToBool(int number)
    {
        if (number == 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
