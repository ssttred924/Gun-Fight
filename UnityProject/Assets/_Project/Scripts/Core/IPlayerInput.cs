using System;
using UnityEngine;

namespace GunFight.Core
{
    /// <summary>
    /// 玩家輸入來源。實作者負責建立與釋放底層輸入資源。
    /// </summary>
    public interface IPlayerInput : IDisposable
    {
        /// <summary>移動方向（x：左右，y：前後）。</summary>
        Vector2 Move { get; }

        /// <summary>本幀的視角位移量。</summary>
        Vector2 Look { get; }

        /// <summary>奔跑鍵是否在本幀按下。</summary>
        bool RunPressed { get; }

        /// <summary>跳躍鍵是否在本幀按下。</summary>
        bool JumpPressed { get; }

        /// <summary>開火鍵是否持續按住。</summary>
        bool FireHeld { get; }

        /// <summary>開火鍵是否在本幀按下。</summary>
        bool FirePressed { get; }

        /// <summary>換彈鍵是否在本幀按下。</summary>
        bool ReloadPressed { get; }

        /// <summary>
        /// 開始接收輸入。
        /// </summary>
        void Enable();

        /// <summary>
        /// 停止接收輸入。
        /// </summary>
        void Disable();
    }
}
