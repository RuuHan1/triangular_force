using System.Collections.Generic;
using UnityEngine;

public static class RamerDouglasPeucker
{
    public static List<Vector2> Simplify(List<Vector2> points, float epsilon)
    {
        if (points == null || points.Count < 3)
            return points != null ? new List<Vector2>(points) : new List<Vector2>();

        bool[] keepPoint = new bool[points.Count];
        keepPoint[0] = true;
        keepPoint[points.Count - 1] = true;

        SimplifyRecursive(points, 0, points.Count - 1, epsilon, keepPoint);

        List<Vector2> result = new List<Vector2>();
        for (int i = 0; i < points.Count; i++)
        {
            if (keepPoint[i])
                result.Add(points[i]);
        }

        return result;
    }

    private static void SimplifyRecursive(List<Vector2> points, int startIndex, int endIndex, float epsilon, bool[] keepPoint)
    {
        float maxDistance = 0f;
        int farthestIndex = 0;

        Vector2 startPoint = points[startIndex];
        Vector2 endPoint = points[endIndex];

        for (int i = startIndex + 1; i < endIndex; i++)
        {
            float distance = PerpendicularDistance(points[i], startPoint, endPoint);
            if (distance > maxDistance)
            {
                maxDistance = distance;
                farthestIndex = i;
            }
        }

        if (maxDistance > epsilon)
        {
            keepPoint[farthestIndex] = true;

            SimplifyRecursive(points, startIndex, farthestIndex, epsilon, keepPoint);
            SimplifyRecursive(points, farthestIndex, endIndex, epsilon, keepPoint);
        }
    }

    private static float PerpendicularDistance(Vector2 p, Vector2 a, Vector2 b)
    {
        float dx = b.x - a.x;
        float dy = b.y - a.y;

        float lengthSquared = dx * dx + dy * dy;
        if (lengthSquared == 0f)
            return Vector2.Distance(p, a);

        float t = ((p.x - a.x) * dx + (p.y - a.y) * dy) / lengthSquared;
        t = Mathf.Clamp01(t);

        Vector2 projection = new Vector2(a.x + t * dx, a.y + t * dy);
        return Vector2.Distance(p, projection);
    }
}