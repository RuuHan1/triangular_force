using System;
using UnityEngine;

public class BaseController : MonoBehaviour
{
    public static event Action OnGameOver;

    private bool _isDestroyed;

    public void OnBaseHit()
    {
        if (_isDestroyed) return;
        _isDestroyed = true;
        Debug.Log("Base took damaged");
        OnGameOver?.Invoke();
    }
}