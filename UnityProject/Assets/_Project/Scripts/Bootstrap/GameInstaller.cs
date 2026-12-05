using System.Collections.Generic;
using GunFight.AI.Enemy;
using GunFight.Combat;
using GunFight.Core;
using GunFight.Gameplay;
using GunFight.Player;
using GunFight.Surfaces;
using GunFight.UI;
using GunFight.Weapons;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GunFight.Bootstrap
{
    /// <summary>
    /// 場景中唯一的組裝點（Composition Root）：建立具體的依賴物件，並注入到玩家、敵人、對戰流程與 UI。
    /// 其他元件不自行尋找或建立依賴，一律由此處透過 Initialize / Bind 傳入。
    /// </summary>
    public class GameInstaller : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private EnemyBrain[] _enemies;
        [SerializeField] private SurfaceCatalog _surfaceCatalog;

        [Header("UI")]
        [SerializeField] private HealthBarView _healthBarView;
        [SerializeField] private DamageVignetteView _damageVignetteView;
        [SerializeField] private AmmoView _ammoView;
        [SerializeField] private EnemyCounterView _enemyCounterView;
        [SerializeField] private HitMarkerView _hitMarkerView;
        [SerializeField] private ResultPanelView _resultPanelView;

        private MatchFlow _matchFlow;
        private SurfaceImpactService _impactService;

        private void Awake()
        {
            // 0. 建立表面特效服務；未指定 SurfaceCatalog 時不建立，命中改用 GunEffects 自己的 impactPrefab
            if (_surfaceCatalog != null)
            {
                _impactService = new SurfaceImpactService(_surfaceCatalog);
            }
            else
            {
                Debug.LogWarning($"{name}：GameInstaller 未指定 SurfaceCatalog，不使用表面特效服務。", this);
            }

            if (_player == null)
            {
                Debug.LogError($"{name}：GameInstaller 未指定 PlayerController，無法組裝場景。", this);
                return;
            }

            // 1. 建立輸入來源並啟用；之後由 PlayerController 接管，於其銷毀時 Dispose
            InputSystemPlayerInput input = new InputSystemPlayerInput();
            input.Enable();

            // 2. 依玩家槍械的設定建立備用彈藥
            AmmoReserve ammoReserve = CreateAmmoReserve();

            // 3. 初始化玩家（槍械與游標鎖定在其中完成）
            _player.Initialize(input, ammoReserve);
            InjectImpactService();

            // 3-1. 建立噪音頻道，讓玩家的開槍與腳步能吸引敵人注意
            NoiseBus noiseBus = new NoiseBus();
            PlayerNoiseEmitter playerNoiseEmitter = _player.GetComponent<PlayerNoiseEmitter>();

            if (playerNoiseEmitter != null)
            {
                playerNoiseEmitter.Initialize(noiseBus);
            }
            else
            {
                Debug.LogWarning($"{name}：玩家身上沒有 PlayerNoiseEmitter，玩家不會發出噪音。", this);
            }

            // 4. 以玩家的瞄準點作為敵人的目標並注入噪音頻道，同時收集敵人的生命值
            List<Health> enemyHealths = new List<Health>();

            if (_enemies != null)
            {
                foreach (EnemyBrain enemy in _enemies)
                {
                    // 已被 Destroy 的敵人直接略過
                    if (enemy == null)
                        continue;

                    enemy.Initialize(_player.AimPoint, noiseBus);
                    enemyHealths.Add(enemy.GetComponent<Health>());
                }
            }

            // 5. 建立對戰流程，結果確定時停止所有角色
            Health playerHealth = _player.GetComponent<Health>();
            _matchFlow = new MatchFlow(playerHealth, enemyHealths);
            _matchFlow.Won += OnMatchEnded;
            _matchFlow.Lost += OnMatchEnded;

            // 6. 綁定所有 View
            BindViews(playerHealth);
        }

        /// <summary>
        /// 依玩家槍械的 WeaponData 建立備用彈藥；玩家沒有槍械或未指定 WeaponData 時回傳 null。
        /// </summary>
        private AmmoReserve CreateAmmoReserve()
        {
            Gun gun = _player.Gun;

            if (gun == null || gun.Data == null)
                return null;

            return new AmmoReserve(gun.Data.StartingReserveAmmo, gun.Data.MaxReserveAmmo);
        }

        /// <summary>
        /// 將表面特效服務注入玩家槍上的 GunEffects，以及玩家身上所有的 FootstepEmitter。
        /// </summary>
        private void InjectImpactService()
        {
            if (_impactService == null)
                return;

            if (_player.Gun != null)
            {
                GunEffects gunEffects = _player.Gun.GetComponent<GunEffects>();

                if (gunEffects != null)
                    gunEffects.SetImpactService(_impactService);
            }

            foreach (FootstepEmitter footstepEmitter in _player.GetComponentsInChildren<FootstepEmitter>())
            {
                footstepEmitter.SetImpactService(_impactService);
            }

            foreach (EnemyBrain enemy in _enemies)
            {
                // 已被 Destroy 的敵人直接略過
                if (enemy == null)
                    continue;

                GunEffects gunEffects = enemy.Gun.GetComponent<GunEffects>();

                if (gunEffects != null)
                    gunEffects.SetImpactService(_impactService);

                foreach (FootstepEmitter footstepEmitter in enemy.transform.GetComponentsInChildren<FootstepEmitter>())
                {
                    footstepEmitter.SetImpactService(_impactService);
                }
            }
        }

        private void OnDestroy()
        {
            if (_resultPanelView != null)
                _resultPanelView.RestartRequested -= OnRestartRequested;

            _impactService?.Dispose();
            _impactService = null;

            if (_matchFlow == null)
                return;

            _matchFlow.Won -= OnMatchEnded;
            _matchFlow.Lost -= OnMatchEnded;
            _matchFlow.Dispose();
            _matchFlow = null;
        }

        private void BindViews(Health playerHealth)
        {
            if (_healthBarView != null)
                _healthBarView.Bind(playerHealth);

            if (_damageVignetteView != null)
                _damageVignetteView.Bind(playerHealth);

            if (_ammoView != null)
                _ammoView.Bind(_player.Gun);

            if (_enemyCounterView != null)
                _enemyCounterView.Bind(_matchFlow);

            if (_hitMarkerView != null)
                _hitMarkerView.Bind(_player.Gun);

            if (_resultPanelView != null)
            {
                _resultPanelView.Bind(_matchFlow);
                _resultPanelView.RestartRequested += OnRestartRequested;
            }
        }

        private void OnMatchEnded()
        {
            _player.SetControlEnabled(false);

            if (_enemies == null)
                return;

            foreach (EnemyBrain enemy in _enemies)
            {
                // 已被 Destroy 的敵人（例如屍體已移除）直接略過
                if (enemy != null)
                    enemy.Stop();
            }
        }

        private void OnRestartRequested()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
