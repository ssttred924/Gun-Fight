using UnityEngine;

namespace GunFight.Weapons
{
    /// <summary>
    /// 彈藥拾取物：接收者進入觸發範圍時補充備用彈藥，全部被取走後消失。
    /// 接收者只能部分加入（例如備彈已滿）時，剩餘數量留在原地。
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class AmmoPickup : MonoBehaviour
    {
        [SerializeField, Min(0), Tooltip("未呼叫 Initialize 時的彈藥量")]
        private int _defaultAmount = 15;

        [SerializeField, Min(0f), Tooltip("存在秒數，超過時自動消失；0 代表不消失")]
        private float _lifetime = 30f;

        [SerializeField, Tooltip("拾取音效（選用）")]
        private AudioClip _pickupClip;

        [SerializeField, Tooltip("原地繞 Y 軸旋轉的速度（度／秒）；0 代表不旋轉")]
        private float _rotateSpeed = 90f;

        private int _remainingAmount;
        private float _elapsed;

        /// <summary>剩餘的彈藥量。</summary>
        public int RemainingAmount => _remainingAmount;

        private void Awake()
        {
            _remainingAmount = _defaultAmount;

            Collider pickupCollider = GetComponent<Collider>();

            if (!pickupCollider.isTrigger)
            {
                Debug.LogWarning($"{name}：AmmoPickup 的 Collider 不是 Trigger，已自動設為 Trigger。", this);
                pickupCollider.isTrigger = true;
            }
        }

        /// <summary>
        /// 設定彈藥量；未呼叫時使用 defaultAmount。
        /// </summary>
        /// <param name="amount">彈藥量；小於 0 時視為 0。</param>
        public void Initialize(int amount)
        {
            _remainingAmount = Mathf.Max(0, amount);
        }

        private void Update()
        {
            if (_rotateSpeed != 0f)
                transform.Rotate(0f, _rotateSpeed * Time.deltaTime, 0f, Space.World);

            if (_lifetime <= 0f)
                return;

            _elapsed += Time.deltaTime;

            if (_elapsed >= _lifetime)
                Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            // 同一幀內可能有多個 Collider 觸發，已取完時不再處理
            if (_remainingAmount <= 0)
                return;

            IAmmoReceiver receiver = other.GetComponentInParent<IAmmoReceiver>();

            if (receiver == null)
                return;

            int added = receiver.AddAmmo(_remainingAmount);

            if (added > 0)
            {
                _remainingAmount -= added;

                if (_pickupClip != null)
                    AudioSource.PlayClipAtPoint(_pickupClip, transform.position);
            }

            if (_remainingAmount <= 0)
                Destroy(gameObject);
        }
    }
}
