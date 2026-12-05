using GunFight.Combat;
using GunFight.Weapons;
using UnityEngine;

namespace GunFight.Gameplay
{
    /// <summary>
    /// 死亡時依機率在腳下掉落彈藥拾取物。自行訂閱同物件的 <see cref="Health.Died"/>。
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class DropOnDeath : MonoBehaviour
    {
        // 向下 Raycast 的起點高度（相對自身位置）
        private const float RayStartHeight = 0.5f;

        [SerializeField] private AmmoPickup _pickupPrefab;

        [SerializeField, Tooltip("掉落彈藥量的範圍（含上下限）")]
        private Vector2Int _amountRange = new Vector2Int(10, 20);

        [SerializeField, Range(0f, 1f), Tooltip("掉落機率")]
        private float _dropChance = 1f;

        [SerializeField, Min(0f), Tooltip("向下尋找地面的 Raycast 長度")]
        private float _groundRayLength = 3f;

        [SerializeField] private LayerMask _groundMask;

        [SerializeField, Tooltip("掉落物距離地面的高度")]
        private float _dropHeightOffset = 0.1f;

        private Health _health;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _health.Died += OnDied;
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.Died -= OnDied;
        }

        private void OnDied()
        {
            // Random.value 介於 0～1（含），dropChance 為 1 時一定掉落、為 0 時一定不掉落
            if (_dropChance <= 0f || Random.value > _dropChance)
                return;

            if (_pickupPrefab == null)
                return;

            // 不指定 parent，放在場景根目錄，避免隨敵人一起被刪除
            AmmoPickup pickup = Instantiate(_pickupPrefab, GetDropPosition(), Quaternion.identity);
            pickup.Initialize(GetRandomAmount());
        }

        private Vector3 GetDropPosition()
        {
            Vector3 origin = transform.position + Vector3.up * RayStartHeight;

            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, _groundRayLength, _groundMask,
                    QueryTriggerInteraction.Ignore))
                return hit.point + Vector3.up * _dropHeightOffset;

            return transform.position;
        }

        private int GetRandomAmount()
        {
            int min = Mathf.Min(_amountRange.x, _amountRange.y);
            int max = Mathf.Max(_amountRange.x, _amountRange.y);

            // Random.Range 的 int 版本不含上限，因此加 1 讓 max 也可能被選到
            return Random.Range(min, max + 1);
        }
    }
}
