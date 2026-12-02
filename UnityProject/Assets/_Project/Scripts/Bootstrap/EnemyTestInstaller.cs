using GunFight.AI.Enemy;
using UnityEngine;

namespace GunFight.Bootstrap
{
    /// <summary>
    /// 測試用組裝點：在正式的 Bootstrap（Composition Root）完成前，
    /// 暫時由此元件把目標注入場景中的敵人。正式 Bootstrap 完成後應移除。
    /// </summary>
    public class EnemyTestInstaller : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private EnemyBrain[] _enemies;

        private void Start()
        {
            if (_target == null)
                Debug.LogWarning($"{name}：EnemyTestInstaller 未指定 target，敵人將無法追擊。", this);

            if (_enemies == null)
                return;

            foreach (EnemyBrain enemy in _enemies)
            {
                if (enemy != null)
                    enemy.Initialize(_target);
            }
        }
    }
}
