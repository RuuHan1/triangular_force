using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class TriangleFlashEffect : MonoBehaviour
{
    private MeshFilter _meshFilter;
    private MeshRenderer _meshRenderer;
    private Mesh _mesh;
    private Material _material;

    private static readonly int ColorProp = Shader.PropertyToID("_Color");

    private void Awake()
    {
        _meshFilter = GetComponent<MeshFilter>();
        _meshRenderer = GetComponent<MeshRenderer>();

        _mesh = new Mesh { name = "ProceduralTriangleMesh" };
        _meshFilter.mesh = _mesh;

        // 2D URP ve Built-in projelerde şeffaflığı ve vertex/material rengini doğrudan destekler
        _material = new Material(Shader.Find("Sprites/Default"));
        _meshRenderer.material = _material;
    }

    /// <summary>
    /// Verilen 3 köşeden üçgen oluşturur ve solma efektini başlatır.
    /// </summary>
    public void Play(Vector2 a, Vector2 b, Vector2 c, Color baseColor, float duration = 0.35f, string sortingLayerName = "Default", int sortingOrder = 5)
    {
        _meshRenderer.sortingLayerName = sortingLayerName;
        _meshRenderer.sortingOrder = sortingOrder;

        BuildTriangleMesh(a, b, c);

        StopAllCoroutines();
        StartCoroutine(FadeOutRoutine(baseColor, duration));
    }

    private void BuildTriangleMesh(Vector2 a, Vector2 b, Vector2 c)
    {
        _mesh.Clear();

        Vector3[] vertices = new Vector3[3]
        {
            new Vector3(a.x, a.y, 0f),
            new Vector3(b.x, b.y, 0f),
            new Vector3(c.x, c.y, 0f)
        };

        // 2D kameraya (Z yönüne) bakan üçgenlerin görünmesi için saat yönünde (Clockwise) sarım gerekir.
        // Cross product negatifse noktalar saat yönündedir; pozitifse sırayı ters çeviririz.
        float cross = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
        int[] triangles = cross < 0f
            ? new int[] { 0, 1, 2 }
            : new int[] { 0, 2, 1 };

        _mesh.vertices = vertices;
        _mesh.triangles = triangles;
        _mesh.RecalculateNormals();
        _mesh.RecalculateBounds();
    }

    private IEnumerator FadeOutRoutine(Color startColor, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Başlangıçtaki alfa değerinden (örneğin 0.5f) 0'a yumuşak geçiş (Ease-Out)
            float currentAlpha = Mathf.Lerp(startColor.a, 0f, t * t);
            _material.SetColor(ColorProp, new Color(startColor.r, startColor.g, startColor.b, currentAlpha));

            yield return null;
        }

        Destroy(gameObject); // Pool kullanıyorsanız gameObject.SetActive(false) yapabilirsiniz
    }

    private void OnDestroy()
    {
        // Bellek sızıntısını (memory leak) önlemek için çalışma zamanı üretilen varlıkları temizle
        if (_mesh != null) Destroy(_mesh);
        if (_material != null) Destroy(_material);
    }
}