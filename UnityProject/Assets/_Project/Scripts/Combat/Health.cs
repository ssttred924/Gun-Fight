using System;
using UnityEngine;

namespace GunFight.Combat
{
    /// <summary>
    /// 生命值元件。死亡後不再受到傷害。
    /// </summary>
    public class Health : MonoBehaviour, IDamageable
    {
        [SerializeField] private float _maxHealth = 100f;
        [SerializeField] private float _currentHealth = 100f;

        /// <summary>最大生命值。</summary>
        public float MaxHealth => _maxHealth;

        /// <summary>目前生命值。</summary>
        public float CurrentHealth { get { return _currentHealth; } }

        /// <summary>是否已死亡。</summary>
        public bool IsDead { get; private set; }

        /// <summary>受到傷害時觸發（死亡後不再觸發）。</summary>
        public event Action<DamageInfo> Damaged;

        /// <summary>生命值歸零時觸發一次。</summary>
        public event Action Died;

        private void Awake()
        {
            _currentHealth = _maxHealth;
            IsDead = false;
        }

        /// <summary>
        /// 以指定的最大生命值重新初始化，並補滿生命值。
        /// </summary>
        public void Initialize(float maxHealth)
        {
            _maxHealth = maxHealth;
            _currentHealth = maxHealth;
            IsDead = false;
        }

        /// <inheritdoc />
        public void TakeDamage(DamageInfo info)
        {
            if (IsDead || info.Amount <= 0f)
                return;

            _currentHealth = Mathf.Max(0f, CurrentHealth - info.Amount);
            Damaged?.Invoke(info);

            if (CurrentHealth <= 0f)
            {
                IsDead = true;
                Died?.Invoke();
            }
        }
    }
}
