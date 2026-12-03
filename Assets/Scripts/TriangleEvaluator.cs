using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public struct TriangleResult
{
    public bool isValid;
    public Vector2 a, b, c;
    public float equilateralScore;
}
public static class TriangleEvaluator
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static TriangleResult EvaluateTriangle(List<Vector2> rawPoints, float epsilonRatio = 0.04f, float closeRatio = 0.15f)
    {
        TriangleResult result = new TriangleResult { isValid = false };
        if (rawPoints == null || rawPoints.Count < 4) return result;

        float diag = GetBoundingBoxDiagonal(rawPoints);
        if (diag < 1e-3f) return result;

        float epsilon = diag * epsilonRatio;
        float closeThreshold = diag * closeRatio;

        // 1. ZORUNLU KAPANMA KONTROLÜ: Başlangıç ve bitiş noktası birbirine yakın değilse şekil açık bırakılmıştır (V şekli gibi).
        if (Vector2.Distance(rawPoints[0], rawPoints[rawPoints.Count - 1]) > closeThreshold)
        {
            return result;
        }

        // 2. Noktaları Ramer-Douglas-Peucker ile sadeleştir
        List<Vector2> corners = RamerDouglasPeucker.Simplify(rawPoints, epsilon);

        // 3. Başlangıç ve bitiş noktalarını birleştir (son noktayı sil)
        if (corners.Count > 1)
        {
            corners.RemoveAt(corners.Count - 1);
        }

        // Başlangıç noktası kenar ortasındaysa fazladan 4. nokta oluşur, düz açıyı ele
        if (corners.Count == 4)
        {
            RemoveFlattestCorner(corners);
        }

        if (corners.Count != 3) return result;

        Vector2 a = corners[0];
        Vector2 b = corners[1];
        Vector2 c = corners[2];

        float sideA = Vector2.Distance(b, c);
        float sideB = Vector2.Distance(a, c);
        float sideC = Vector2.Distance(a, b);
        float perimeter = sideA + sideB + sideC;

        if (perimeter <= 1e-4f) return result;

        float actualArea = 0.5f * Mathf.Abs((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x));
        if (actualArea <= 1e-4f) return result;

        float minSide = Mathf.Min(sideA, Mathf.Min(sideB, sideC));
        float maxSide = Mathf.Max(sideA, Mathf.Max(sideB, sideC));

        // En kısa kenarın en uzun kenara oranı (0.0 - 1.0)
        float score = Mathf.Clamp01(minSide / maxSide);

        result.isValid = true;
        result.a = a;
        result.b = b;
        result.c = c;
        result.equilateralScore = score;
        return result;
    }
    public static bool IsPointInside(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        float d1 = (p.x - b.x) * (a.y - b.y) - (a.x - b.x) * (p.y - b.y);
        float d2 = (p.x - c.x) * (b.y - c.y) - (b.x - c.x) * (p.y - c.y);
        float d3 = (p.x - a.x) * (c.y - a.y) - (c.x - a.x) * (p.y - a.y);

        bool hasNeg = (d1 < 0f) || (d2 < 0f) || (d3 < 0f);
        bool hasPos = (d1 > 0f) || (d2 > 0f) || (d3 > 0f);
        return !(hasNeg && hasPos);
    }

    private static float GetBoundingBoxDiagonal(List<Vector2> pts)
    {
        float minX = float.MaxValue, minY = float.MaxValue;
        float maxX = float.MinValue, maxY = float.MinValue;

        for (int i = 0; i < pts.Count; i++)
        {
            if (pts[i].x < minX) minX = pts[i].x;
            if (pts[i].y < minY) minY = pts[i].y;
            if (pts[i].x > maxX) maxX = pts[i].x;
            if (pts[i].y > maxY) maxY = pts[i].y;
        }
        return Vector2.Distance(new Vector2(minX, minY), new Vector2(maxX, maxY));
    }

    private static void RemoveFlattestCorner(List<Vector2> corners)
    {
        int flattestIndex = -1;
        float maxDot = -2f; // -1 düz çizgi (180 derece), +1 tam geri dönüş

        for (int i = 0; i < 4; i++)
        {
            Vector2 prev = corners[(i + 3) % 4];
            Vector2 curr = corners[i];
            Vector2 next = corners[(i + 1) % 4];

            Vector2 dir1 = (curr - prev).normalized;
            Vector2 dir2 = (next - curr).normalized;
            float dot = Vector2.Dot(dir1, dir2); // 1'e ne kadar yakınsa o kadar düz bir geçiştir

            if (dot > maxDot)
            {
                maxDot = dot;
                flattestIndex = i;
            }
        }

        // Eğer açı 150 dereceden genişse (dot > 0.866f) burası gerçek bir köşe değildir, başlangıç noktasıdır
        if (flattestIndex != -1 && maxDot > 0.866f)
        {
            corners.RemoveAt(flattestIndex);
        }
    }

}
