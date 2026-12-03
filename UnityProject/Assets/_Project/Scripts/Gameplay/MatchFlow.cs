using System;
using System.Collections.Generic;
using GunFight.Combat;

namespace GunFight.Gameplay
{
    /// <summary>
    /// 勝負判定：玩家死亡時失敗，敵人全滅時勝利。進入結果狀態後不再改變。
    /// </summary>
    public class MatchFlow : IDisposable
    {
        private readonly Health _player;
        private readonly List<Health> _enemies = new List<Health>();
        private bool _isDisposed;

        /// <summary>目前的對戰狀態。</summary>
        public MatchState State { get; private set; } = MatchState.Playing;

        /// <summary>敵人總數。</summary>
        public int TotalEnemies => _enemies.Count;

        /// <summary>剩餘存活的敵人數。</summary>
        public int RemainingEnemies { get; private set; }

        /// <summary>剩餘敵人數變動時觸發，參數為（剩餘, 總數）。</summary>
        public event Action<int, int> EnemyCountChanged;

        /// <summary>進入勝利狀態時觸發一次。</summary>
        public event Action Won;

        /// <summary>進入失敗狀態時觸發一次。</summary>
        public event Action Lost;

        /// <summary>
        /// 建立勝負判定並訂閱玩家與敵人的死亡事件。
        /// </summary>
        /// <param name="player">玩家的生命值。</param>
        /// <param name="enemies">所有敵人的生命值；null 與重複的項目會被略過。</param>
        public MatchFlow(Health player, IReadOnlyList<Health> enemies)
        {
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _player.Died += OnPlayerDied;

            if (enemies != null)
            {
                foreach (Health enemy in enemies)
                {
                    if (enemy == null || _enemies.Contains(enemy))
                        continue;

                    _enemies.Add(enemy);
                    enemy.Died += OnEnemyDied;

                    if (!enemy.IsDead)
                        RemainingEnemies++;
                }
            }
        }

        /// <summary>
        /// 取消所有訂閱。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
                return;

            if (_player != null)
                _player.Died -= OnPlayerDied;

            foreach (Health enemy in _enemies)
            {
                if (enemy != null)
                    enemy.Died -= OnEnemyDied;
            }

            _isDisposed = true;
        }

        private void OnPlayerDied()
        {
            if (State != MatchState.Playing)
                return;

            State = MatchState.Lost;
            Lost?.Invoke();
        }

        private void OnEnemyDied()
        {
            // Health 的 Died 每個物件只會觸發一次，因此每次呼叫都代表一名敵人死亡
            if (RemainingEnemies > 0)
                RemainingEnemies--;

            EnemyCountChanged?.Invoke(RemainingEnemies, TotalEnemies);

            if (RemainingEnemies > 0 || State != MatchState.Playing)
                return;

            State = MatchState.Won;
            Won?.Invoke();
        }
    }
}
