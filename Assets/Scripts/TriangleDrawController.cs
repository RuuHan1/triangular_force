using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // New Input System kütüphanesi

[RequireComponent(typeof(LineRenderer))]
public class TriangleDrawController : MonoBehaviour
{
    [Header("Çizim Ayarları")]
    [SerializeField] private float _minPointDistance = 0.1f;
    [SerializeField] private float _maxLineLength = 15f;
    [SerializeField] private float _lineWidth = 0.08f;

    [Header("Üçgen Değerlendirme Parametreleri")]
    [SerializeField] private float _epsilonRatio = 0.04f;
    [SerializeField] private float _closeRatio = 0.15f;
    [SerializeField] private float _comboThreshold = 0.80f;

    [Header("Görsel Efekt Renkleri")]
    [SerializeField] private Color _drawingLineColor = Color.white;
    [SerializeField] private Color _normalFillColor = new Color(0.3f, 0.8f, 1f, 0.35f);
    [SerializeField] private Color _perfectFillColor = new Color(1f, 0.85f, 0.2f, 0.55f);
    [SerializeField] private float _flashDuration = 0.35f;
    [SerializeField] private string _effectSortingLayer = "Default";

    public static event Action<TriangleResult, int> OnTriangleCompleted;
    public static event Action<float> OnInkUpdated;

    private LineRenderer _lineRenderer;
    private Camera _mainCamera;
    private readonly List<Vector2> _rawPoints = new List<Vector2>(256);

    private bool _isDrawing;
    private float _currentLineLength;
    private int _comboCount;

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _mainCamera = Camera.main;

        ConfigureLineRenderer();
    }

    private void ConfigureLineRenderer()
    {
        _lineRenderer.useWorldSpace = true;
        _lineRenderer.startWidth = _lineWidth;
        _lineRenderer.endWidth = _lineWidth;
        _lineRenderer.positionCount = 0;
        _lineRenderer.numCapVertices = 4;
        _lineRenderer.numCornerVertices = 4;

        if (_lineRenderer.material == null)
        {
            _lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        }
        _lineRenderer.startColor = _drawingLineColor;
        _lineRenderer.endColor = _drawingLineColor;
    }

    private void Update()
    {
        // Sahne başında aktif bir işaretçi (Mouse, Touch veya Pen) yoksa işlem yapma
        Pointer pointer = Pointer.current;
        if (pointer == null) return;

        if (pointer.press.wasPressedThisFrame)
        {
            StartDrawing(pointer);
        }
        else if (pointer.press.isPressed && _isDrawing)
        {
            ContinueDrawing(pointer);
        }
        else if (pointer.press.wasReleasedThisFrame && _isDrawing)
        {
            FinishDrawing();
        }
    }

    private void StartDrawing(Pointer pointer)
    {
        _isDrawing = true;
        _currentLineLength = 0f;
        _rawPoints.Clear();
        _lineRenderer.positionCount = 0;

        Vector2 startPos = GetPointerWorldPosition(pointer);
        AddPoint(startPos);
        OnInkUpdated?.Invoke(1f);
    }

    private void ContinueDrawing(Pointer pointer)
    {
        if (_currentLineLength >= _maxLineLength)
            return;

        Vector2 currentPos = GetPointerWorldPosition(pointer);
        Vector2 lastPos = _rawPoints[_rawPoints.Count - 1];
        float segmentLength = Vector2.Distance(lastPos, currentPos);

        if (segmentLength < _minPointDistance)
            return;

        if (_currentLineLength + segmentLength > _maxLineLength)
        {
            float remaining = _maxLineLength - _currentLineLength;
            Vector2 direction = (currentPos - lastPos).normalized;
            currentPos = lastPos + direction * remaining;
            segmentLength = remaining;
        }

        _currentLineLength += segmentLength;
        AddPoint(currentPos);

        float remainingRatio = Mathf.Clamp01(1f - (_currentLineLength / _maxLineLength));
        OnInkUpdated?.Invoke(remainingRatio);
    }

    private void FinishDrawing()
    {
        _isDrawing = false;
        _lineRenderer.positionCount = 0;
        OnInkUpdated?.Invoke(1f);

        TriangleResult result = TriangleEvaluator.EvaluateTriangle(_rawPoints, _epsilonRatio, _closeRatio);

        if (result.isValid)
        {
            HandleValidTriangle(result);
            Debug.Log($"<color=green><b>[GEÇERLİ ÜÇGEN]</b></color> Eşkenar Skoru: <b>%{result.equilateralScore * 100f:F1}</b> ({result.equilateralScore:F2}) | Kombo: <b>{_comboCount}x</b> | Ham Nokta: {_rawPoints.Count}");
        }
        else
        {
            _comboCount = 0;
            GameSounds.Play(SfxType.TriangleInvalid);
            Debug.Log($"<color=red><b>[GEÇERSİZ ŞEKİL]</b></color> Üçgen algılanamadı (Kombo sıfırlandı) | Ham Nokta: {_rawPoints.Count}");
        }
    }

    private void HandleValidTriangle(TriangleResult result)
    {
        if (result.equilateralScore >= _comboThreshold)
        {
            _comboCount++;
        }
        else
        {
            _comboCount = 0;
        }

        SpawnFlashEffect(result);
        if (_comboCount >= 2) // Eşkenar / kombo tuttuysa (yeni eklediğimiz süreli kombo sesi)
            GameSounds.PlayCombo(SfxType.TrianglePerfect, _comboCount);
        else
            GameSounds.Play(SfxType.TriangleValid);
        OnTriangleCompleted?.Invoke(result, _comboCount);
    }

    private void SpawnFlashEffect(TriangleResult result)
    {
        GameObject flashObj = new GameObject("TriangleFlash");
        TriangleFlashEffect effect = flashObj.AddComponent<TriangleFlashEffect>();

        Color targetColor = result.equilateralScore >= _comboThreshold
            ? _perfectFillColor
            : _normalFillColor;
        effect.Play(result.a, result.b, result.c, targetColor, _flashDuration, _effectSortingLayer);
    }

    private void AddPoint(Vector2 point)
    {
        _rawPoints.Add(point);
        int index = _rawPoints.Count - 1;
        _lineRenderer.positionCount = _rawPoints.Count;
        _lineRenderer.SetPosition(index, new Vector3(point.x, point.y, 0f));
    }

    private Vector2 GetPointerWorldPosition(Pointer pointer)
    {
        Vector2 screenPos2D = pointer.position.ReadValue();
        Vector3 screenPos = new Vector3(screenPos2D.x, screenPos2D.y, Mathf.Abs(_mainCamera.transform.position.z));
        Vector3 worldPos = _mainCamera.ScreenToWorldPoint(screenPos);
        return new Vector2(worldPos.x, worldPos.y);
    }
}