using System.Collections.Generic;
using GunFight.Surfaces;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering;

namespace GunFight.Weapons
{
    /// <summary>
    /// 槍械特效：開火時播放槍口火光，並從槍口射出一條子彈軌跡飛向彈道終點，
    /// 抵達後播放彈著特效（有注入表面特效服務時交給服務）並淡出。軌跡以物件池重複使用，以 Update 推進，不使用 Coroutine。
    /// 所有特效欄位皆為選用；未指定 trailMaterial 時不產生軌跡。
    /// </summary>
    [RequireComponent(typeof(Gun))]
    public class GunEffects : MonoBehaviour
    {
        /// <summary>
        /// 一條使用中的軌跡。
        /// </summary>
        private class ActiveTrail
        {
            public TrailRenderer Trail;
            public Vector3 StartPoint;
            public Vector3 EndPoint;
            public ShotInfo Shot;
            public float FadeTimer;
        }

        [Header("槍口")]
        [Tooltip("軌跡起點；未指定時使用自身 Transform。")]
        [SerializeField] private Transform _muzzle;
        [SerializeField] private ParticleSystem _muzzleFlash;

        [Header("軌跡外觀")]
        [Tooltip("未指定時不產生軌跡。")]
        [SerializeField] private Material _trailMaterial;
        [SerializeField] private Gradient _trailColor = new Gradient();
        [SerializeField] private AnimationCurve _trailWidth = AnimationCurve.Linear(0f, 0.05f, 1f, 0f);
        [Tooltip("軌跡淡出時間（秒）。")]
        [SerializeField, Min(0f)] private float _trailTime = 0.1f;
        [SerializeField, Min(0f)] private float _trailMinVertexDistance = 0.1f;

        [Header("軌跡行為")]
        [Tooltip("軌跡每秒前進的距離；小於等於 0 時直接出現在終點。")]
        [SerializeField, Min(0f)] private float _trailSpeed = 200f;

        [Header("物件池")]
        [SerializeField, Min(1)] private int _poolDefaultCapacity = 10;
        [SerializeField, Min(1)] private int _poolMaxSize = 50;

        [Header("彈著")]
        [Tooltip("交給表面特效服務的命中類型。")]
        [SerializeField] private ImpactType _impactType;
        [Tooltip("未注入表面特效服務時才使用。")]
        [SerializeField] private GameObject _impactPrefab;
        [SerializeField, Min(0f)] private float _impactLifetime = 2f;

        private readonly List<ActiveTrail> _flyingTrails = new List<ActiveTrail>();
        private readonly List<ActiveTrail> _fadingTrails = new List<ActiveTrail>();

        private Gun _gun;
        private ISurfaceImpactService _impactService;
        private ObjectPool<TrailRenderer> _trailPool;
        private Transform _trailContainer;

        private Transform MuzzleTransform => _muzzle != null ? _muzzle : transform;

        /// <summary>
        /// 注入表面特效服務；注入後命中時改由服務依材質播放特效，不再使用 impactPrefab。
        /// </summary>
        public void SetImpactService(ISurfaceImpactService service)
        {
            _impactService = service;
        }

        private void Awake()
        {
            _gun = GetComponent<Gun>();
            _gun.Fired += OnFired;

            if (_trailMaterial == null)
                return;

            // 容器放在場景根目錄，軌跡不會跟著槍移動或旋轉
            _trailContainer = new GameObject($"BulletTrails_{name}").transform;

            _trailPool = new ObjectPool<TrailRenderer>(
                CreateTrail,
                OnGetTrail,
                OnReleaseTrail,
                OnDestroyTrail,
                true,
                _poolDefaultCapacity,
                Mathf.Max(_poolDefaultCapacity, _poolMaxSize));
        }

        private void Update()
        {
            UpdateFlyingTrails();
            UpdateFadingTrails();
        }

        private void OnDisable()
        {
            ReleaseAll(_flyingTrails);
            ReleaseAll(_fadingTrails);
        }

        private void OnDestroy()
        {
            if (_gun != null)
                _gun.Fired -= OnFired;

            _trailPool?.Dispose();
            _trailPool = null;

            if (_trailContainer != null)
                Destroy(_trailContainer.gameObject);
        }

        private void OnFired(ShotInfo shot)
        {
            if (_muzzleFlash != null)
                _muzzleFlash.Play();

            if (_trailPool == null)
                return;

            Vector3 startPoint = MuzzleTransform.position;

            // 先移到槍口再清除舊的軌跡點，最後才開始發射，避免從上一次的位置拉出一條線
            TrailRenderer trail = _trailPool.Get();
            trail.transform.position = startPoint;
            trail.Clear();
            trail.emitting = true;

            _flyingTrails.Add(new ActiveTrail
            {
                Trail = trail,
                StartPoint = startPoint,
                EndPoint = shot.EndPoint,
                Shot = shot
            });
        }

        /// <summary>
        /// 飛行中的軌跡朝終點推進，抵達後轉為淡出中。
        /// </summary>
        private void UpdateFlyingTrails()
        {
            for (int i = _flyingTrails.Count - 1; i >= 0; i--)
            {
                ActiveTrail active = _flyingTrails[i];
                Transform trailTransform = active.Trail.transform;

                bool hasArrived = _trailSpeed <= 0f || active.StartPoint == active.EndPoint;

                if (!hasArrived)
                {
                    trailTransform.position = Vector3.MoveTowards(
                        trailTransform.position, active.EndPoint, _trailSpeed * Time.deltaTime);
                    hasArrived = trailTransform.position == active.EndPoint;
                }

                if (!hasArrived)
                    continue;

                trailTransform.position = active.EndPoint;
                SpawnImpact(active.Shot, active.EndPoint);

                active.FadeTimer = _trailTime;
                _flyingTrails.RemoveAt(i);
                _fadingTrails.Add(active);
            }
        }

        /// <summary>
        /// 淡出中的軌跡計時結束後歸還物件池。
        /// </summary>
        private void UpdateFadingTrails()
        {
            for (int i = _fadingTrails.Count - 1; i >= 0; i--)
            {
                ActiveTrail active = _fadingTrails[i];
                active.FadeTimer -= Time.deltaTime;

                if (active.FadeTimer > 0f)
                    continue;

                _trailPool.Release(active.Trail);
                _fadingTrails.RemoveAt(i);
            }
        }

        private void SpawnImpact(ShotInfo shot, Vector3 position)
        {
            if (!shot.HasHit)
                return;

            // 有表面特效服務時交給服務依材質處理
            if (_impactService != null)
            {
                _impactService.HandleImpact(shot.Hit.collider, position, shot.Hit.normal, _impactType);
                return;
            }

            if (_impactPrefab == null)
                return;

            // 特效的 forward 沿著命中面的法線，朝外
            GameObject impact = Instantiate(_impactPrefab, position, Quaternion.LookRotation(shot.Hit.normal));
            Destroy(impact, _impactLifetime);
        }

        private void ReleaseAll(List<ActiveTrail> trails)
        {
            if (_trailPool != null)
            {
                foreach (ActiveTrail active in trails)
                {
                    // 場景卸載時軌跡可能已先被銷毀
                    if (active.Trail != null)
                        _trailPool.Release(active.Trail);
                }
            }

            trails.Clear();
        }

        private TrailRenderer CreateTrail()
        {
            GameObject trailObject = new GameObject("BulletTrail");
            trailObject.transform.SetParent(_trailContainer, false);

            TrailRenderer trail = trailObject.AddComponent<TrailRenderer>();
            trail.sharedMaterial = _trailMaterial;
            trail.colorGradient = _trailColor;
            trail.widthCurve = _trailWidth;
            trail.time = _trailTime;
            trail.minVertexDistance = _trailMinVertexDistance;
            trail.emitting = false;
            trail.shadowCastingMode = ShadowCastingMode.Off;
            trail.receiveShadows = false;

            trailObject.SetActive(false);
            return trail;
        }

        private void OnGetTrail(TrailRenderer trail)
        {
            trail.gameObject.SetActive(true);
        }

        private void OnReleaseTrail(TrailRenderer trail)
        {
            if (trail == null)
                return;

            trail.emitting = false;
            trail.gameObject.SetActive(false);
        }

        private void OnDestroyTrail(TrailRenderer trail)
        {
            if (trail != null)
                Destroy(trail.gameObject);
        }
    }
}
