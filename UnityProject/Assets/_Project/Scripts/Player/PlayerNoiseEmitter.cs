using GunFight.Combat;
using GunFight.Core;
using GunFight.Surfaces;
using GunFight.Weapons;
using UnityEngine;

namespace GunFight.Player
{
    /// <summary>
    /// 玩家的噪音來源：開槍與腳步時，以玩家目前位置透過 <see cref="INoiseBus"/> 發出噪音。
    /// 玩家死亡後不再發出噪音。
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerNoiseEmitter : MonoBehaviour
    {
        private INoiseBus _noiseBus;
        private Gun _gun;
        private Health _health;
        private FootstepEmitter[] _footstepEmitters;
        private bool _isDead;

        /// <summary>
        /// 注入噪音頻道，並訂閱玩家槍械的開火與所有腳步事件。
        /// </summary>
        /// <param name="noiseBus">發出噪音的頻道。</param>
        public void Initialize(INoiseBus noiseBus)
        {
            if (_noiseBus != null)
            {
                Debug.LogWarning($"{name}：PlayerNoiseEmitter 已初始化過，忽略重複呼叫。", this);
                return;
            }

            if (noiseBus == null)
            {
                Debug.LogError($"{name}：PlayerNoiseEmitter 未取得 INoiseBus，無法初始化。", this);
                return;
            }

            _noiseBus = noiseBus;

            _gun = GetComponent<PlayerController>().Gun;

            if (_gun != null)
                _gun.Fired += OnFired;

            _footstepEmitters = GetComponentsInChildren<FootstepEmitter>();

            foreach (FootstepEmitter footstepEmitter in _footstepEmitters)
            {
                footstepEmitter.Stepped += OnStepped;
            }

            _health = GetComponent<Health>();

            if (_health != null)
            {
                _isDead = _health.IsDead;
                _health.Died += OnDied;
            }
        }

        private void OnDestroy()
        {
            if (_gun != null)
                _gun.Fired -= OnFired;

            if (_footstepEmitters != null)
            {
                foreach (FootstepEmitter footstepEmitter in _footstepEmitters)
                {
                    if (footstepEmitter != null)
                        footstepEmitter.Stepped -= OnStepped;
                }
            }

            if (_health != null)
                _health.Died -= OnDied;
        }

        private void OnFired(ShotInfo shot)
        {
            EmitNoise();
        }

        private void OnStepped(Vector3 groundPoint)
        {
            EmitNoise();
        }

        private void OnDied()
        {
            _isDead = true;
        }

        private void EmitNoise()
        {
            if (_noiseBus == null || _isDead)
                return;

            _noiseBus.Emit(new NoiseInfo(transform.position, gameObject));
        }
    }
}
