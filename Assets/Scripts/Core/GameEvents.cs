using System;
using UnityEngine;

namespace TamQuoc.Core
{
    public static class GameEvents
    {
        public static event Action<int, Vector3> CoinCollected;
        public static event Action<Vector3> EnemyKilled;
        public static event Action<int, int> PlayerHealthChanged;
        public static event Action<int, int> ScoreChanged;
        public static event Action<Vector3> PlayerDamaged;
        public static event Action<Vector3> PlayerHealed;
        public static event Action<Vector3> PlayerAttacked;
        public static event Action PlayerDied;
        public static event Action VictoryReached;

        public static void RaiseCoinCollected(int amount, Vector3 position) => CoinCollected?.Invoke(amount, position);
        public static void RaiseEnemyKilled(Vector3 position) => EnemyKilled?.Invoke(position);
        public static void RaisePlayerHealthChanged(int current, int max) => PlayerHealthChanged?.Invoke(current, max);
        public static void RaiseScoreChanged(int coins, int score) => ScoreChanged?.Invoke(coins, score);
        public static void RaisePlayerDamaged(Vector3 position) => PlayerDamaged?.Invoke(position);
        public static void RaisePlayerHealed(Vector3 position) => PlayerHealed?.Invoke(position);
        public static void RaisePlayerAttacked(Vector3 position) => PlayerAttacked?.Invoke(position);
        public static void RaisePlayerDied() => PlayerDied?.Invoke();
        public static void RaiseVictoryReached() => VictoryReached?.Invoke();
    }
}
