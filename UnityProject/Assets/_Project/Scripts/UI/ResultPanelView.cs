using System;
using GunFight.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GunFight.UI
{
    /// <summary>
    /// 結果面板：勝利顯示「任務完成」、失敗顯示「任務失敗」，按下重新開始按鈕時發出 RestartRequested。
    /// </summary>
    public class ResultPanelView : MonoBehaviour
    {
        private const string WonTitle = "MISSION COMPLETED";
        private const string LostTitle = "MISSION FAILED";

        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private Image _background;
        [SerializeField] private Color _wonTitleColor = Color.green;
        [SerializeField] private Color _lostTitleColor = Color.red;
        [SerializeField] private Color _wonBackgroundColor = Color.white;
        [SerializeField] private Color _lostBackgroundColor = Color.black;
        [SerializeField] private Button _restartButton;

        private MatchFlow _matchFlow;
        private bool _isButtonBound;

        /// <summary>按下重新開始按鈕時觸發。</summary>
        public event Action RestartRequested;

        /// <summary>
        /// 綁定對戰流程並先隱藏面板；重複呼叫時會先解除前一個綁定。
        /// </summary>
        public void Bind(MatchFlow matchFlow)
        {
            Unbind();

            _matchFlow = matchFlow;
            SetPanelVisible(false);

            if (_restartButton != null)
            {
                _restartButton.onClick.AddListener(OnRestartClicked);
                _isButtonBound = true;
            }

            if (_matchFlow == null)
                return;

            _matchFlow.Won += OnWon;
            _matchFlow.Lost += OnLost;
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (_matchFlow != null)
            {
                _matchFlow.Won -= OnWon;
                _matchFlow.Lost -= OnLost;
            }

            _matchFlow = null;

            if (_isButtonBound && _restartButton != null)
                _restartButton.onClick.RemoveListener(OnRestartClicked);

            _isButtonBound = false;
        }

        private void OnWon()
        {
            ShowResult(WonTitle, _wonTitleColor,_wonBackgroundColor);
        }

        private void OnLost()
        {
            ShowResult(LostTitle, _lostTitleColor,_lostBackgroundColor);
        }

        private void ShowResult(string title, Color titleColor, Color backgroundColor)
        {
            if (_titleText != null)
            {
                _titleText.text = title;
                _titleText.color = titleColor;
            }

            if (_background != null)
            {
                _background.color = backgroundColor;
            }

            SetPanelVisible(true);
        }

        private void OnRestartClicked()
        {
            RestartRequested?.Invoke();
        }

        private void SetPanelVisible(bool visible)
        {
            if (_panel != null)
                _panel.SetActive(visible);
        }
    }
}
