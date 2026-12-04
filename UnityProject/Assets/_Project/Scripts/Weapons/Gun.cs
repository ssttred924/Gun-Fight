using System;
using GunFight.Combat;
using GunFight.Data;
using UnityEngine;

namespace GunFight.Weapons
{
    /// <summary>
    /// Hitscan 槍械：由外部呼叫 <see cref="Initialize"/> 注入瞄準起點、持有者與備用彈藥後，
    /// 透過 <see cref="TryFire"/> 與 <see cref="TryReload"/> 操作。
    /// </summary>
    public class Gun : MonoBehaviour
    {
        // 單次射線最多記錄的命中數，用來略過持有者自身的 Collider
        private const int MaxRaycastHits = 16;

        [SerializeField] private WeaponData _data;
        [SerializeField] private LayerMask _hitMask = Physics.DefaultRaycastLayers;

        private readonly RaycastHit[] _hitBuffer = new RaycastHit[MaxRaycastHits];

        private Transform _aimOrigin;
        private GameObject _owner;
        private float _nextFireTime;
        private float _nextDryFireTime;
        private float _reloadEndTime;
        private float _readyTime;

        /// <summary>槍械的數值設定。</summary>
        public WeaponData Data => _data;

        /// <summary>是否已完成初始化。</summary>
        public bool IsInitialized { get; private set; }

        /// <summary>備用彈藥；未初始化時為 null。</summary>
        public AmmoReserve Reserve { get; private set; }

        /// <summary>彈夾內目前的子彈數。</summary>
        public int CurrentAmmo { get; private set; }

        /// <summary>彈夾容量；未指定 WeaponData 時為 0。</summary>
        public int ClipSize => _data != null ? _data.ClipSize : 0;

        /// <summary>是否正在換彈。</summary>
        public bool IsReloading { get; private set; }

        /// <summary>是否可以開火：未在換彈中，且換彈完成後的準備時間已結束。</summary>
        public bool IsReady => !IsReloading && Time.time >= _readyTime;

        /// <summary>是否為全自動武器；未指定 WeaponData 時為 false。</summary>
        public bool IsAutomatic => _data != null && _data.IsAutomatic;

        /// <summary>彈夾內子彈數變動時觸發，參數為（目前子彈數, 彈夾容量）。</summary>
        public event Action<int, int> AmmoChanged;

        /// <summary>每射出一發觸發一次（不論是否命中），參數為該發的射擊結果。傷害在觸發前已計算完成。</summary>
        public event Action<ShotInfo> Fired;

        /// <summary>
        /// 彈夾與備用彈藥都空了仍嘗試開火時觸發（空膛）。觸發間隔不小於射速間隔。
        /// </summary>
        public event Action DryFired;

        /// <summary>開始換彈時觸發。</summary>
        public event Action ReloadStarted;

        /// <summary>換彈完成時觸發。</summary>
        public event Action ReloadFinished;

        /// <summary>
        /// 注入瞄準起點、持有者與備用彈藥，並裝滿彈夾。
        /// </summary>
        /// <param name="aimOrigin">射線起點，沿其 forward 方向射擊。</param>
        /// <param name="owner">持有者，射線會略過其底下的 Collider。</param>
        /// <param name="reserve">備用彈藥，換彈時從中取出子彈。</param>
        public void Initialize(Transform aimOrigin, GameObject owner, AmmoReserve reserve)
        {
            if (_data == null)
            {
                Debug.LogError($"{name}：Gun 未指定 WeaponData，無法初始化。", this);
                return;
            }

            if (aimOrigin == null)
            {
                Debug.LogError($"{name}：Gun 未取得 aimOrigin，無法初始化。", this);
                return;
            }

            if (reserve == null)
            {
                Debug.LogError($"{name}：Gun 未取得 AmmoReserve，無法初始化。", this);
                return;
            }

            _aimOrigin = aimOrigin;
            _owner = owner;
            Reserve = reserve;
            _nextFireTime = 0f;
            _nextDryFireTime = 0f;
            _readyTime = 0f;
            IsReloading = false;
            CurrentAmmo = _data.ClipSize;
            IsInitialized = true;

            AmmoChanged?.Invoke(CurrentAmmo, ClipSize);
        }

        /// <summary>
        /// 嘗試開火。未初始化、換彈中、換彈後準備時間內、射速冷卻中或彈夾為空時不射擊；
        /// 彈夾為空且仍有備用彈藥時自動開始換彈，沒有備用彈藥時觸發 DryFired。
        /// </summary>
        /// <returns>實際射出子彈時為 true。</returns>
        public bool TryFire()
        {
            // 換彈中與準備時間內直接返回，也不觸發 DryFired
            if (!IsInitialized || !IsReady)
                return false;

            if (Time.time < _nextFireTime)
                return false;

            if (CurrentAmmo <= 0)
            {
                if (Reserve.Current > 0)
                {
                    TryReload();
                }
                else
                {
                    TryDryFire();
                }

                return false;
            }

            CurrentAmmo--;
            _nextFireTime = GetNextShotTime();

            ShotInfo shot = Shoot();
            Fired?.Invoke(shot);
            AmmoChanged?.Invoke(CurrentAmmo, ClipSize);

            return true;
        }

        /// <summary>
        /// 觸發空膛事件，間隔不小於射速間隔，避免自動武器按住扳機時每幀觸發。
        /// 使用獨立的計時，不影響實際射擊的冷卻。
        /// </summary>
        private void TryDryFire()
        {
            if (Time.time < _nextDryFireTime)
                return;

            _nextDryFireTime = GetNextShotTime();
            DryFired?.Invoke();
        }

        /// <summary>
        /// 以目前時間加上射速間隔（1 / fireRate）計算下一次可觸發的時間；fireRate 為 0 時不再觸發。
        /// </summary>
        private float GetNextShotTime()
        {
            return _data.FireRate > 0f ? Time.time + 1f / _data.FireRate : float.PositiveInfinity;
        }

        /// <summary>
        /// 嘗試換彈。彈夾已滿、換彈中或沒有備用彈藥時不換彈；經過 reloadTime 後完成。
        /// </summary>
        public void TryReload()
        {
            if (!IsInitialized || IsReloading)
                return;

            if (CurrentAmmo >= ClipSize || Reserve.Current <= 0)
                return;

            IsReloading = true;
            _reloadEndTime = Time.time + _data.ReloadTime;
            ReloadStarted?.Invoke();
        }

        private void Update()
        {
            if (!IsReloading)
                return;

            if (Time.time < _reloadEndTime)
                return;

            IsReloading = false;

            // 換彈完成後開始準備時間，期間不能開火，避免槍聲蓋過上膛音效
            _readyTime = Time.time + _data.ReadyTimeAfterReload;

            // 從備用彈藥取出補滿彈夾所需的數量，備用不足時只補取得的部分
            CurrentAmmo += Reserve.Take(ClipSize - CurrentAmmo);
            AmmoChanged?.Invoke(CurrentAmmo, ClipSize);
            ReloadFinished?.Invoke();
        }

        /// <summary>
        /// 發射一條射線並立即計算傷害，回傳該發的射擊結果。
        /// </summary>
        private ShotInfo Shoot()
        {
            Vector3 origin = _aimOrigin.position;
            Vector3 direction = GetSpreadDirection();

            int hitCount = Physics.RaycastNonAlloc(origin, direction, _hitBuffer, _data.Range, _hitMask,
                QueryTriggerInteraction.Ignore);

            if (!TryGetNearestHit(hitCount, out RaycastHit hit))
                return new ShotInfo(origin, direction, origin + direction * _data.Range, false, default);

            IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();

            if (damageable != null)
                damageable.TakeDamage(new DamageInfo(_data.Damage, hit.point, direction, _owner));

            return new ShotInfo(origin, direction, hit.point, true, hit);
        }

        /// <summary>
        /// 以瞄準方向為中心，在 spreadAngle 範圍內隨機偏移。
        /// </summary>
        private Vector3 GetSpreadDirection()
        {
            if (_data.SpreadAngle <= 0f)
                return _aimOrigin.forward;

            Vector2 offset = UnityEngine.Random.insideUnitCircle * _data.SpreadAngle;
            Quaternion spread = Quaternion.Euler(offset.y, offset.x, 0f);
            return _aimOrigin.rotation * spread * Vector3.forward;
        }

        /// <summary>
        /// 從命中結果中找出最近、且不屬於持有者的命中點。RaycastNonAlloc 的結果不保證依距離排序。
        /// </summary>
        private bool TryGetNearestHit(int hitCount, out RaycastHit nearest)
        {
            nearest = default;
            float nearestDistance = float.PositiveInfinity;
            bool found = false;

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit candidate = _hitBuffer[i];

                if (IsOwnerCollider(candidate.collider))
                    continue;

                if (candidate.distance < nearestDistance)
                {
                    nearest = candidate;
                    nearestDistance = candidate.distance;
                    found = true;
                }
            }

            return found;
        }

        private bool IsOwnerCollider(Collider collider)
        {
            return _owner != null && collider.transform.IsChildOf(_owner.transform);
        }
    }
}
