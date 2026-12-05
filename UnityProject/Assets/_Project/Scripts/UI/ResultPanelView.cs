using System;
using System.Collections;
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
        [SerializeField] private Image _resultBackground;
        [SerializeField] private GameObject _titlePanel;
        [SerializeField] private Color _wonTitleColor = Color.green;
        [SerializeField] private Color _lostTitleColor = Color.red;
        [SerializeField] private Color _wonBackColor = Color.white;
        [SerializeField] private Color _lostBackColor = Color.black;
        [SerializeField] private Button _restartButton;
        [SerializeField] private AudioClip _wonClip;
        [SerializeField] private AudioClip _lostClip;

        private AudioSource _audioSource;
        private MatchFlow _matchFlow;
        private bool _isButtonBound;

        /// <summary>按下重新開始按鈕時觸發。</summary>
        public event Action RestartRequested;

        private void Start()
        {
            _audioSource = GetComponent<AudioSource>();
        }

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
            ShowResult(WonTitle, _wonTitleColor, _wonBackColor, _wonClip);
        }

        private void OnLost()
        {
            ShowResult(LostTitle, _lostTitleColor, _lostBackColor, _lostClip);
        }

        private void ShowResult(string title, Color titleColor, Color backgroundColor,AudioClip clip)
        {
            _audioSource.PlayOneShot(clip);

            if (_resultBackground != null)
                _resultBackground.color = backgroundColor;

            StartCoroutine(ShowTitleAndBtnCoroutine());

            if (_titleText != null)
            {
                _titleText.text = title;
                _titleText.color = titleColor;
            }


            SetPanelVisible(true);
        }

        private void OnRestartClicked()
        {
            RestartRequested?.Invoke();
        }

        private IEnumerator ShowTitleAndBtnCoroutine()
        {
            yield return new WaitForSeconds(2.2f);
            _titlePanel.SetActive(true);
            _titleText.gameObject.SetActive(true);
            _restartButton.gameObject.SetActive(true);
        }

        private void SetPanelVisible(bool visible)
        {
            if (_panel != null)
                _panel.SetActive(visible);
        }
    }
}
