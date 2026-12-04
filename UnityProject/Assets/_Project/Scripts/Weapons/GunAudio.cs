using UnityEngine;

namespace GunFight.Weapons
{
    /// <summary>
    /// 槍械音效：訂閱同物件上 Gun 的事件，以 AudioSource 播放開火、換彈與空膛音效。
    /// 空間化、衰減模式與距離由 Inspector 上的 AudioSource 決定。所有音檔欄位皆為選用。
    /// </summary>
    [RequireComponent(typeof(Gun))]
    [RequireComponent(typeof(AudioSource))]
    public class GunAudio : MonoBehaviour
    {
        [Header("開火")]
        [SerializeField] private AudioClip[] _fireClips;
        [SerializeField] private Vector2 _firePitchRange = new Vector2(0.95f, 1.05f);
        [SerializeField] private Vector2 _fireVolumeRange = new Vector2(0.9f, 1f);

        [Header("換彈")]
        [SerializeField] private AudioClip _reloadStartClip;
        [SerializeField] private AudioClip _reloadFinishClip;

        [Header("空膛")]
        [SerializeField] private AudioClip _dryFireClip;

        private Gun _gun;
        private AudioSource _audioSource;

        private void Awake()
        {
            _gun = GetComponent<Gun>();
            _audioSource = GetComponent<AudioSource>();

            _gun.Fired += OnFired;
            _gun.ReloadStarted += OnReloadStarted;
            _gun.ReloadFinished += OnReloadFinished;
            _gun.DryFired += OnDryFired;
        }

        private void OnDisable()
        {
            if (_audioSource != null)
                _audioSource.Stop();
        }

        private void OnDestroy()
        {
            if (_gun == null)
                return;

            _gun.Fired -= OnFired;
            _gun.ReloadStarted -= OnReloadStarted;
            _gun.ReloadFinished -= OnReloadFinished;
            _gun.DryFired -= OnDryFired;
        }

        private void OnFired(ShotInfo shot)
        {
            if (_fireClips == null || _fireClips.Length == 0)
                return;

            AudioClip clip = _fireClips[Random.Range(0, _fireClips.Length)];

            if (clip == null)
                return;

            // PlayOneShot 允許多發音效重疊；每發隨機微調音高與音量，避免連射聽起來太機械
            _audioSource.pitch = Random.Range(_firePitchRange.x, _firePitchRange.y);
            _audioSource.PlayOneShot(clip, Random.Range(_fireVolumeRange.x, _fireVolumeRange.y));
        }

        private void OnReloadStarted()
        {
            PlayReloadClip(_reloadStartClip);
        }

        private void OnReloadFinished()
        {
            Debug.Log($"ReloadFinished {Time.frameCount}");
            PlayReloadClip(_reloadFinishClip);
        }

        private void OnDryFired()
        {
            if (_dryFireClip != null)
                _audioSource.PlayOneShot(_dryFireClip);
        }

        private void PlayReloadClip(AudioClip clip)
        {
            if (clip == null)
                return;

            // 開火時會隨機改變音高，換彈音效以原始音高播放
            _audioSource.pitch = 1f;
            _audioSource.PlayOneShot(clip);
        }
    }
}
