using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace GunFight.Surfaces
{
    /// <summary>
    /// 表面命中特效服務：依 ObjectMaterialInfo 查出表面，再播放符合命中類型的物件特效與音效。
    /// 物件與音效都使用物件池，產生的物件放在場景根目錄的「SurfaceEffects」容器底下。
    /// </summary>
    public class SurfaceImpactService : ISurfaceImpactService, IDisposable
    {
        private const string ContainerName = "SurfaceEffects";
        private const float SurfaceOffset = 0.001f;
        private const int PoolDefaultCapacity = 10;
        private const int PoolMaxSize = 50;

        private readonly SurfaceCatalog _catalog;
        private readonly Dictionary<MaterialType, SurfaceType> _surfaceTypes = new Dictionary<MaterialType, SurfaceType>();

        // 用 Prefab 本身當作 Key，對應專屬於它的 ObjectPool
        private readonly Dictionary<GameObject, ObjectPool<GameObject>> _objectEffectPools =
            new Dictionary<GameObject, ObjectPool<GameObject>>();

        private readonly ObjectPool<GameObject> _audioEffectPool;
        private readonly Transform _container;
        private readonly Transform _audioEffectFolder;
        private bool _isDisposed;

        /// <summary>
        /// 建立服務並建立材質查詢表與容器物件。
        /// </summary>
        /// <param name="catalog">材質種類與表面的對應表。</param>
        public SurfaceImpactService(SurfaceCatalog catalog)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));

            foreach (SurfaceType surfaceType in _catalog.Surfaces)
            {
                // 同一材質種類重複設定時以第一筆為準
                if (surfaceType != null && !_surfaceTypes.ContainsKey(surfaceType.MaterialType))
                    _surfaceTypes.Add(surfaceType.MaterialType, surfaceType);
            }

            _container = new GameObject(ContainerName).transform;
            _audioEffectFolder = CreateFolder("AudioEffects Folder");

            _audioEffectPool = new ObjectPool<GameObject>(
                createFunc: CreateAudioEffect,
                actionOnGet: obj => obj.SetActive(true),
                actionOnRelease: obj => obj.SetActive(false),
                actionOnDestroy: DestroyObject,
                collectionCheck: true,                  // 防錯檢查：防止同一個物件被重複歸還兩次
                defaultCapacity: PoolDefaultCapacity,
                maxSize: PoolMaxSize);
        }

        /// <inheritdoc />
        public void HandleImpact(Collider collider, Vector3 point, Vector3 normal, ImpactType impact, float volumeScale = 1f)
        {
            if (_isDisposed || collider == null)
                return;

            Surface surface = FindSurface(collider);

            if (surface == null)
                return;

            PlayImpact(surface, impact, point, normal, volumeScale);
        }

        /// <summary>
        /// 清除所有物件池並刪除容器物件。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;

            foreach (ObjectPool<GameObject> pool in _objectEffectPools.Values)
            {
                pool.Clear();
            }

            _objectEffectPools.Clear();
            _audioEffectPool.Clear();

            // 使用中的物件都在容器底下，會一併刪除
            if (_container != null)
                Object.Destroy(_container.gameObject);
        }

        /// <summary>
        /// 查出 collider 對應的表面；沒有 ObjectMaterialInfo 或查不到時使用預設表面。
        /// </summary>
        private Surface FindSurface(Collider collider)
        {
            ObjectMaterialInfo materialInfo = collider.GetComponentInParent<ObjectMaterialInfo>();

            if (materialInfo != null
                && _surfaceTypes.TryGetValue(materialInfo.MaterialType, out SurfaceType surfaceType)
                && surfaceType.Surface != null)
                return surfaceType.Surface;

            return _catalog.DefaultSurface;
        }

        /// <summary>
        /// 播放表面中所有符合命中類型的特效。
        /// </summary>
        private void PlayImpact(Surface surface, ImpactType impact, Vector3 point, Vector3 normal, float volumeScale)
        {
            foreach (Surface.SurfaceImpactTypeEffect typeEffect in surface.ImpactTypeEffects)
            {
                if (typeEffect == null || typeEffect.ImpactType != impact || typeEffect.SurfaceEffect == null)
                    continue;

                SpawnObjects(typeEffect.SurfaceEffect, point, normal);
                PlayAudio(typeEffect.SurfaceEffect, point, volumeScale);
            }
        }

        private void SpawnObjects(SurfaceEffect surfaceEffect, Vector3 point, Vector3 normal)
        {
            foreach (SpawnObjectEffect spawnObjectEffect in surfaceEffect.SpawnObjectEffects)
            {
                if (spawnObjectEffect == null || spawnObjectEffect.Prefab == null)
                    continue;

                if (spawnObjectEffect.Probability <= Random.value)
                    continue;

                GameObject instance = GetObjectFromEffectPool(spawnObjectEffect.Prefab, spawnObjectEffect.Lifetime);
                Transform instanceTransform = instance.transform;

                // 沿法線稍微浮起，避免與表面 Z-fighting；forward 朝向表面內側
                instanceTransform.position = point + normal * SurfaceOffset;
                instanceTransform.forward = -normal;

                if (spawnObjectEffect.RandomizeRotation)
                {
                    Vector3 multiplier = spawnObjectEffect.RandomizedRotationMultiplier;
                    Vector3 offset = new Vector3(
                        Random.Range(0f, 180f * multiplier.x),
                        Random.Range(0f, 180f * multiplier.y),
                        Random.Range(0f, 180f * multiplier.z));

                    instanceTransform.rotation = Quaternion.Euler(instanceTransform.rotation.eulerAngles + offset);
                }
            }
        }

        private void PlayAudio(SurfaceEffect surfaceEffect, Vector3 point, float volumeScale)
        {
            foreach (PlayAudioEffect playAudioEffect in surfaceEffect.PlayAudioEffects)
            {
                if (playAudioEffect == null || playAudioEffect.AudioClips == null || playAudioEffect.AudioClips.Count == 0)
                    continue;

                AudioClip clip = playAudioEffect.AudioClips[Random.Range(0, playAudioEffect.AudioClips.Count)];

                if (clip == null)
                    continue;

                GameObject audioObject = _audioEffectPool.Get();
                AudioSource audioSource = audioObject.GetComponent<AudioSource>();
                audioSource.transform.position = point;

                // 0 = 2D、1 = 3D，設為 3D 空間音效
                audioSource.spatialBlend = 1f;
                audioSource.minDistance = playAudioEffect.AudioMinDistance;
                audioSource.maxDistance = playAudioEffect.AudioMaxDistance;

                // AudioRolloffMode.Logarithmic 指數衰減，比較接近現實，但無法變成 0，超過 MaxDistance 還是聽得到
                // AudioRolloffMode.Linear      線性衰減
                // AudioRolloffMode.Custom      客製曲線衰減
                audioSource.rolloffMode = AudioRolloffMode.Custom;
                audioSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, playAudioEffect.RolloffCurve);

                Vector2 volumeRange = playAudioEffect.VolumeRange;
                audioSource.PlayOneShot(clip, volumeScale * Random.Range(volumeRange.x, volumeRange.y));

                // 音效播完後自行歸還
                GetPooledObject(audioObject).StartLifetime(_audioEffectPool, clip.length);
            }
        }

        private GameObject GetObjectFromEffectPool(GameObject prefab, float lifetime)
        {
            // 如果這個 Prefab 還沒有建立過專屬物件池，立刻幫它建一個
            if (!_objectEffectPools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
            {
                Transform folder = CreateFolder(prefab.name + "s Folder");

                // 用區域變數把當前的 prefab 鎖定住，給 createFunc 使用
                GameObject prefabKey = prefab;

                pool = new ObjectPool<GameObject>(
                    createFunc: () => Object.Instantiate(prefabKey, folder),
                    actionOnGet: obj => obj.SetActive(true),
                    actionOnRelease: obj => obj.SetActive(false),
                    actionOnDestroy: DestroyObject,
                    collectionCheck: true,
                    defaultCapacity: PoolDefaultCapacity,
                    maxSize: PoolMaxSize);

                _objectEffectPools.Add(prefab, pool);
            }

            // 從該 Prefab 的專屬池子撈出物件，並讓它在 lifetime 秒後自行歸還
            GameObject spawnedObject = pool.Get();
            GetPooledObject(spawnedObject).StartLifetime(pool, lifetime);
            return spawnedObject;
        }

        private GameObject CreateAudioEffect()
        {
            GameObject instance = new GameObject("AudioEffect");
            instance.AddComponent<AudioSource>();
            instance.transform.SetParent(_audioEffectFolder, false);
            return instance;
        }

        private Transform CreateFolder(string folderName)
        {
            Transform folder = new GameObject(folderName).transform;
            folder.SetParent(_container, false);
            return folder;
        }

        private static PooledObject GetPooledObject(GameObject target)
        {
            PooledObject pooledObject = target.GetComponent<PooledObject>();

            if (pooledObject == null)
                pooledObject = target.AddComponent<PooledObject>();

            return pooledObject;
        }

        private static void DestroyObject(GameObject target)
        {
            // 場景卸載時物件可能已先被銷毀
            if (target != null)
                Object.Destroy(target);
        }
    }
}
