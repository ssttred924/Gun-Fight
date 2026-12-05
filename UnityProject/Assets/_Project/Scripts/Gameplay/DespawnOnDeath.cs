using GunFight.Combat;
using UnityEngine;

namespace GunFight.Gameplay
{
    /// <summary>
    /// 死亡後延遲一段時間移除自己的 GameObject（例如敵人屍體）。自行訂閱同物件的 <see cref="Health.Died"/>。
    /// </summary>
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(Health))]
    public class DespawnOnDeath : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("死亡後經過幾秒移除")]
        private float _delay = 5f;

        private Health _health;
        private Collider _collider;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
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
            _collider.isTrigger = true;
            Destroy(gameObject, _delay);
        }
    }
}
