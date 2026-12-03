using UnityEngine;

namespace GunFight.Player
{
    /// <summary>
    /// 第一人稱視角：身體左右轉（Yaw），cameraPivot 上下轉（Pitch）並限制角度。
    /// </summary>
    public class PlayerLook : MonoBehaviour
    {
        [SerializeField] private Transform _cameraPivot;
        [SerializeField, Min(0f)] private float _sensitivity = 0.1f;
        [SerializeField, Range(-90f, 0f)] private float _minPitch = -80f;
        [SerializeField, Range(0f, 90f)] private float _maxPitch = 80f;

        private float _pitch;

        private void Awake()
        {
            if (_cameraPivot == null)
            {
                Debug.LogError($"{name}：PlayerLook 未指定 cameraPivot。", this);
                return;
            }

            // 以場景中設定的初始角度為起點，localEulerAngles 範圍為 0～360，需轉回 -180～180
            _pitch = Mathf.DeltaAngle(0f, _cameraPivot.localEulerAngles.x);
            _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch);
        }

        /// <summary>
        /// 依視角位移量旋轉身體與 cameraPivot。
        /// </summary>
        /// <param name="delta">視角位移量（x：左右，y：上下）。</param>
        public void Look(Vector2 delta)
        {
            transform.Rotate(0f, delta.x * _sensitivity, 0f, Space.Self);

            if (_cameraPivot == null)
                return;

            // 往上移動時 delta.y 為正，對應 Pitch 減少（抬頭）
            _pitch = Mathf.Clamp(_pitch - delta.y * _sensitivity, _minPitch, _maxPitch);
            _cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        /// <summary>
        /// 鎖定或解除鎖定游標。
        /// </summary>
        public void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
