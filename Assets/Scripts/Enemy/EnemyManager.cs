using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [Header("Hasar Dengesi")]
    [SerializeField] private float _baseDamage = 100f;
    [SerializeField] private float _comboBonusPerStack = 0.25f; // Her kombo +%25 ekstra hasar
    [Header("Puan Dengesi")]
    [SerializeField]
    private float _overkillScoreMultiplier = 1f;
    private readonly List<Enemy> _activeEnemies = new List<Enemy>(64);
    public static event System.Action<Vector2, float> OnEnemyDamaged;
    // Toplam Puan değiştiğinde: (Yeni Toplam Puan)
    public static event System.Action<int> OnScoreUpdated;

    private int _totalScore;
    private void OnEnable()
    {
        Enemy.OnEnemySpawned += RegisterEnemy;
        Enemy.OnEnemyKilled += HandleEnemyKilled;
        TriangleDrawController.OnTriangleCompleted += EvaluateTriangleHit;
    }

    private void OnDisable()
    {
        Enemy.OnEnemySpawned -= RegisterEnemy;
        Enemy.OnEnemyKilled -= HandleEnemyKilled;
        TriangleDrawController.OnTriangleCompleted -= EvaluateTriangleHit;
    }

    private void RegisterEnemy(Enemy enemy)
    {
        if (!_activeEnemies.Contains(enemy))
            _activeEnemies.Add(enemy);
    }

    private void UnregisterEnemy(Enemy enemy, bool killedByPlayer)
    {
        _activeEnemies.Remove(enemy);
    }

    private void EvaluateTriangleHit(TriangleResult triangle, int comboCount)
    {
        if (!triangle.isValid || _activeEnemies.Count == 0) return;

        // Eşkenar skorunun karesi: kusursuz çizimi ödüllendirir, bozuk üçgenlerin hasarını sert düşürür
        float accuracyMultiplier = triangle.equilateralScore * triangle.equilateralScore;
        float comboMultiplier = 1f + (comboCount * _comboBonusPerStack);
        float finalDamage = _baseDamage * accuracyMultiplier * comboMultiplier;

        // Döngü sırasında düşman ölüp listeden silineceği için sondan başa doğru tara
        for (int i = _activeEnemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = _activeEnemies[i];
            if (enemy == null) continue;

            if (TriangleEvaluator.IsPointInside(enemy.transform.position, triangle.a, triangle.b, triangle.c))
            {
                enemy.TakeDamage(finalDamage);
            }
        }
    }
    private void HandleEnemyKilled(Enemy enemy, bool killedByPlayer)
    {
        _activeEnemies.Remove(enemy);

        if (killedByPlayer)
        {
            int overkillBonus = Mathf.RoundToInt(enemy.OverkillDamage * _overkillScoreMultiplier);
            int earnedPoints = enemy.ScoreValue + overkillBonus;

            _totalScore += earnedPoints;
            OnScoreUpdated?.Invoke(_totalScore);

            // Kazanılan puanı ekranda (düşmanın öldüğü yerde) göster
            FeedbackManager.SpawnScorePopup(enemy.transform.position, earnedPoints);
        }
    }
}