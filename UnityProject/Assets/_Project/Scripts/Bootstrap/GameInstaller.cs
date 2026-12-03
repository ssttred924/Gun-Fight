using GunFight.AI.Enemy;
using GunFight.Player;
using UnityEngine;

namespace GunFight.Bootstrap
{
    /// <summary>
    /// 場景中唯一的組裝點（Composition Root）：建立具體的依賴物件，並注入到玩家與敵人。
    /// 其他元件不自行尋找或建立依賴，一律由此處透過 Initialize 傳入。
    /// </summary>
    public class GameInstaller : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private EnemyBrain[] _enemies;

        private void Awake()
        {
            if (_player == null)
            {
                Debug.LogError($"{name}：GameInstaller 未指定 PlayerController，無法組裝場景。", this);
                return;
            }

            // 1. 建立輸入來源並啟用；之後由 PlayerController 接管，於其銷毀時 Dispose
            InputSystemPlayerInput input = new InputSystemPlayerInput();
            input.Enable();

            // 2. 初始化玩家（槍械與游標鎖定在其中完成）
            _player.Initialize(input);

            // 3. 以玩家的瞄準點作為敵人的目標
            if (_enemies == null)
                return;

            foreach (EnemyBrain enemy in _enemies)
            {
                if (enemy != null)
                    enemy.Initialize(_player.AimPoint);
            }
        }
    }
}
