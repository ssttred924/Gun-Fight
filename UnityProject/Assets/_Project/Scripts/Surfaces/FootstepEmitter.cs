using System;
using UnityEngine;

namespace GunFight.Surfaces
{
    /// <summary>
    /// 腳步聲：依水平移動距離觸發腳步，並在離地一段時間後落地時觸發落地聲，
    /// 透過表面特效服務依地面材質播放。不依賴 CharacterController 或 NavMeshAgent，玩家與敵人皆可使用。
    /// </summary>
    public class FootstepEmitter : MonoBehaviour
    {
        [Tooltip("交給表面特效服務的命中類型（指定 Footstep 資產）。")]
        [SerializeField] private ImpactType _impactType;

        [Header("距離觸發")]
        [Tooltip("關閉後不依距離觸發，可改由動畫事件呼叫 Step()。")]
        [SerializeField] private bool _useDistanceTrigger = true;
        [Tooltip("每走多少公尺觸發一步。")]
        [SerializeField, Min(0f)] private float _strideLength = 1.6f;
        [Tooltip("水平速度低於此值時不累計距離。")]
        [SerializeField, Min(0f)] private float _minSpeed = 0.5f;

        [Header("地面偵測")]
        [Tooltip("未指定時使用自身 Transform。")]
        [SerializeField] private Transform _rayOrigin;
        [SerializeField, Min(0f)] private float _rayUpOffset = 0.3f;
        [SerializeField, Min(0f)] private float _rayLength = 0.6f;
        [SerializeField] private LayerMask _groundMask = ~0;

        [Header("音量")]
        [SerializeField, Min(0f)] private float _minVolume = 0.5f;
        [SerializeField, Min(0f)] private float _maxVolume = 1f;
        [Tooltip("速度達到此值時使用最大音量。")]
        [SerializeField, Min(0f)] private float _speedForMaxVolume = 6f;

        [Header("落地")]
        [Tooltip("離地超過此時間（秒）後落地才播放落地聲。")]
        [SerializeField, Min(0f)] private float _landingMinAirTime = 0.3f;

        private ISurfaceImpactService _impactService;
        private Vector3 _lastPosition;
        private float _currentSpeed;
        private float _distanceAccumulated;
        private float _airTime;

        private Transform RayOriginTransform => _rayOrigin != null ? _rayOrigin : transform;

        /// <summary>每一步偵測到地面時觸發（不論是否已注入表面特效服務），參數為地面命中點。</summary>
        public event Action<Vector3> Stepped;

        /// <summary>
        /// 注入表面特效服務；未注入時不播放腳步聲。
        /// </summary>
        public void SetImpactService(ISurfaceImpactService service)
        {
            _impactService = service;
        }

        /// <summary>
        /// 可由動畫事件呼叫。
        /// /// </summary>
        public void FootStepAudio(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight < 0.5f)
            {
                return;
            }
            FootStep();
        }

        /// <summary>
        /// 觸發一步：向下偵測地面，打到時觸發 Stepped，並依地面材質與目前速度播放腳步聲。
        /// 未打到地面時略過；未注入服務時只觸發 Stepped，不播放腳步聲。
        /// </summary>
        public void FootStep()
        {
            if (!TryGetGround(out RaycastHit hit))
                return;

            Stepped?.Invoke(hit.point);

            if (_impactService == null)
                return;

            _impactService.HandleImpact(hit.collider, hit.point, hit.normal, _impactType, GetVolumeScale());
        }

        private void OnEnable()
        {
            // 重新啟用時從目前位置開始計算，避免把停用期間的位移算成一幀的速度
            _lastPosition = transform.position;
            _currentSpeed = 0f;
            _distanceAccumulated = 0f;
            _airTime = 0f;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            if (deltaTime <= 0f)
                return;

            // 只計算水平方向的位移，上下坡或跳躍的垂直位移不算入步距
            Vector3 position = transform.position;
            Vector3 delta = position - _lastPosition;
            delta.y = 0f;
            _lastPosition = position;

            float distance = delta.magnitude;
            _currentSpeed = distance / deltaTime;

            if (!TryGetGround(out _))
            {
                _airTime += deltaTime;
                return;
            }

            // 離地夠久後重新著地：立即播放落地聲並重新累計步距
            if (_airTime > _landingMinAirTime)
            {
                _airTime = 0f;
                _distanceAccumulated = 0f;
                FootStep();
                return;
            }

            _airTime = 0f;

            if (!_useDistanceTrigger || _strideLength <= 0f || _currentSpeed < _minSpeed)
                return;

            _distanceAccumulated += distance;

            if (_distanceAccumulated < _strideLength)
                return;

            _distanceAccumulated -= _strideLength;
            FootStep();
        }

        /// <summary>
        /// 從射線起點上方 rayUpOffset 處向下偵測地面，長度為 rayUpOffset + rayLength。
        /// </summary>
        private bool TryGetGround(out RaycastHit hit)
        {
            Vector3 origin = RayOriginTransform.position + Vector3.up * _rayUpOffset;
            return Physics.Raycast(origin, Vector3.down, out hit, _rayUpOffset + _rayLength, _groundMask, QueryTriggerInteraction.Ignore);
        }

        /// <summary>
        /// 依速度在 0～speedForMaxVolume 之間的比例，於 minVolume～maxVolume 之間插值。
        /// </summary>
        private float GetVolumeScale()
        {
            float t = _speedForMaxVolume > 0f ? Mathf.Clamp01(_currentSpeed / _speedForMaxVolume) : 1f;
            return Mathf.Lerp(_minVolume, _maxVolume, t);
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 origin = RayOriginTransform.position + Vector3.up * _rayUpOffset;
            Vector3 end = origin + Vector3.down * (_rayUpOffset + _rayLength);

            // 綠色表示偵測到地面，紅色表示沒有
            Gizmos.color = TryGetGround(out RaycastHit hit) ? Color.green : Color.red;
            Gizmos.DrawLine(origin, end);

            if (hit.collider != null)
                Gizmos.DrawWireSphere(hit.point, 0.05f);
        }
    }
}
