using GunFight.Combat;
using GunFight.Core;
using GunFight.Weapons;
using UnityEngine;

namespace GunFight.Player
{
    /// <summary>
    /// 玩家的進入點：由外部呼叫 <see cref="Initialize"/> 注入輸入來源後，
    /// 每幀讀取輸入並分派給 Motor、Look 與 Gun。
    /// </summary>
    [RequireComponent(typeof(PlayerMotor))]
    [RequireComponent(typeof(PlayerLook))]
    [RequireComponent(typeof(Health))]
    public class PlayerController : MonoBehaviour, IAmmoReceiver
    {
        [SerializeField] private Gun _gun;
        [Tooltip("敵人瞄準與追擊的位置；未指定時使用自身 Transform。")]
        [SerializeField] private Transform _aimPoint;

        private PlayerMotor _motor;
        private PlayerLook _look;
        private Health _health;
        private IPlayerInput _input;
        private AmmoReserve _ammoReserve;
        private bool _isDead;
        private bool _isControlEnabled = true;

        /// <summary>敵人瞄準與追擊的位置。</summary>
        public Transform AimPoint => _aimPoint != null ? _aimPoint : transform;

        /// <summary>玩家持有的槍械；未指定時為 null。</summary>
        public Gun Gun => _gun;

        /// <summary>
        /// 注入輸入來源與備用彈藥、初始化槍械並鎖定游標。輸入來源的生命週期由此元件接管，銷毀時會 Dispose。
        /// </summary>
        /// <param name="input">玩家輸入來源。</param>
        /// <param name="ammoReserve">槍械使用的備用彈藥。</param>
        public void Initialize(IPlayerInput input, AmmoReserve ammoReserve)
        {
            if (_input != null)
            {
                Debug.LogWarning($"{name}：PlayerController 已初始化過，忽略重複呼叫。", this);
                return;
            }

            if (input == null)
            {
                Debug.LogError($"{name}：PlayerController 未取得輸入來源，無法初始化。", this);
                return;
            }

            _input = input;
            _ammoReserve = ammoReserve;
            _motor = GetComponent<PlayerMotor>();
            _look = GetComponent<PlayerLook>();
            _health = GetComponent<Health>();
            _health.Died += OnDied;

            if (_gun != null)
            {
                Camera playerCamera = GetComponentInChildren<Camera>();

                if (playerCamera != null)
                {
                    _gun.Initialize(playerCamera.transform, gameObject, ammoReserve);
                }
                else
                {
                    Debug.LogError($"{name}：PlayerController 子物件中找不到 Camera，槍械無法初始化。", this);
                }
            }
            else
            {
                Debug.LogWarning($"{name}：PlayerController 未指定 Gun。", this);
            }

            _look.SetCursorLocked(_isControlEnabled);
        }

        /// <summary>
        /// 啟用或停用玩家操控。停用時不處理輸入並解除游標鎖定；啟用時重新鎖定游標（已死亡時不鎖定）。
        /// </summary>
        public void SetControlEnabled(bool enabled)
        {
            _isControlEnabled = enabled;

            // 尚未 Initialize 時只記錄狀態，鎖定游標留到 Initialize 時處理
            if (_look == null)
                return;

            _look.SetCursorLocked(enabled && !_isDead);
        }

        /// <summary>
        /// 補充備用彈藥。未初始化、沒有備用彈藥或已死亡時不加入。
        /// </summary>
        /// <returns>實際加入的數量。</returns>
        public int AddAmmo(int amount)
        {
            if (_input == null || _ammoReserve == null || _isDead)
                return 0;

            return _ammoReserve.Add(amount);
        }

        private void Update()
        {
            if (_input == null || _isDead || !_isControlEnabled)
                return;

            _motor.Move(_input.Move, _input.RunPressed, _input.JumpPressed, Time.deltaTime);
            _look.Look(_input.Look);

            if (_gun == null)
                return;

            // 全自動武器按住連射，半自動武器每按一次射一發
            bool wantsFire = _gun.IsAutomatic ? _input.FireHeld : _input.FirePressed;

            if (wantsFire)
                _gun.TryFire();

            if (_input.ReloadPressed)
                _gun.TryReload();
        }

        private void OnDied()
        {
            _isDead = true;
            _look.SetCursorLocked(false);
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.Died -= OnDied;

            _input?.Dispose();
        }
    }
}
