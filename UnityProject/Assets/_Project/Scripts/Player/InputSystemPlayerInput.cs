using GunFight.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GunFight.Player
{
    /// <summary>
    /// 以 Input System 實作的玩家輸入。在程式中建立 InputAction 與綁定，不使用 .inputactions 資產。
    /// </summary>
    public class InputSystemPlayerInput : IPlayerInput
    {
        private readonly InputActionMap _map;
        private readonly InputAction _move;
        private readonly InputAction _look;
        private readonly InputAction _run;
        private readonly InputAction _jump;
        private readonly InputAction _fire;
        private readonly InputAction _reload;
        private bool _isDisposed;

        /// <summary>
        /// 建立所有輸入動作與綁定；建立後需呼叫 <see cref="Enable"/> 才會開始接收輸入。
        /// </summary>
        public InputSystemPlayerInput()
        {
            _map = new InputActionMap("Player");

            _move = _map.AddAction ("Move", InputActionType.Value);
            _move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _move.AddBinding("<Gamepad>/leftStick");

            // 視角使用 PassThrough，讓滑鼠與搖桿的輸入都能直接讀取
            _look = _map.AddAction("Look", InputActionType.PassThrough);
            _look.AddBinding("<Mouse>/delta");
            _look.AddBinding("<Gamepad>/rightStick");

            _run = _map.AddAction("Run", InputActionType.Button, "<Keyboard>/leftShift");
            _jump = _map.AddAction("Jump", InputActionType.Button, "<Keyboard>/space");
            _fire = _map.AddAction("Fire", InputActionType.Button, "<Mouse>/leftButton");
            _reload = _map.AddAction("Reload", InputActionType.Button, "<Keyboard>/r");
        }

        /// <inheritdoc />
        public Vector2 Move => _move.ReadValue<Vector2>();

        /// <inheritdoc />
        public Vector2 Look => _look.ReadValue<Vector2>();

        /// <inheritdoc />
        public bool RunPressed => _run.IsPressed();

        /// <inheritdoc />
        public bool JumpPressed => _jump.WasPressedThisFrame();

        /// <inheritdoc />
        public bool FireHeld => _fire.IsPressed();

        /// <inheritdoc />
        public bool FirePressed => _fire.WasPressedThisFrame();

        /// <inheritdoc />
        public bool ReloadPressed => _reload.WasPressedThisFrame();

        /// <inheritdoc />
        public void Enable()
        {
            if (_isDisposed)
                return;

            _map.Enable();
        }

        /// <inheritdoc />
        public void Disable()
        {
            if (_isDisposed)
                return;

            _map.Disable();
        }

        /// <summary>
        /// 停用並釋放所有輸入動作。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
                return;

            _map.Disable();
            _map.Dispose();
            _isDisposed = true;
        }
    }
}
