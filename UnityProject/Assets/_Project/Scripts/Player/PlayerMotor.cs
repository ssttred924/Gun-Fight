using UnityEngine;

namespace GunFight.Player
{
    /// <summary>
    /// 以 CharacterController 處理玩家的水平移動、跳躍與重力。
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        // 著地時維持的向下速度，讓 CharacterController 穩定判定為著地
        private const float GroundedVerticalVelocity = -2f;

        [SerializeField, Min(0f)] private float _moveSpeed = 5f;
        [SerializeField, Min(0f)] private float _runSpeed = 7.5f;
        [SerializeField, Min(0f)] private float _jumpHeight = 1.2f;
        [Tooltip("重力加速度，負值代表向下。")]
        [SerializeField] private float _gravity = -20f;

        private CharacterController _controller;
        private float _verticalVelocity;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        /// <summary>
        /// 依輸入移動一幀。
        /// </summary>
        /// <param name="input">移動方向（x：左右，y：前後），以自身朝向為基準。</param>
        /// <param name="jump">本幀是否要求跳躍；只在著地時生效。</param>
        /// <param name="deltaTime">本幀經過的秒數。</param>
        public void Move(Vector2 input, bool run, bool jump, float deltaTime)
        {
            bool isGrounded = _controller.isGrounded;

            if (isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = GroundedVerticalVelocity;

            // v = sqrt(2gh)，_gravity 為負值所以乘上 -2
            if (isGrounded && jump)
                _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);

            _verticalVelocity += _gravity * deltaTime;

            Vector3 horizontal = transform.right * input.x + transform.forward * input.y;

            if (!run)
            {
                horizontal = Vector3.ClampMagnitude(horizontal, 1f) * _moveSpeed;
            }
            else
            {
                horizontal = Vector3.ClampMagnitude(horizontal, 1f) * _runSpeed;
            }

            Vector3 velocity = horizontal + Vector3.up * _verticalVelocity;
            _controller.Move(velocity * deltaTime);
        }
    }
}
