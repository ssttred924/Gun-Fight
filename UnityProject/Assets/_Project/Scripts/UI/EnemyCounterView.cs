using GunFight.Gameplay;
using TMPro;
using UnityEngine;

namespace GunFight.UI
{
    /// <summary>
    /// 剩餘敵人顯示：「剩餘敵人 X / Y」。
    /// </summary>
    public class EnemyCounterView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        private MatchFlow _matchFlow;

        /// <summary>
        /// 綁定要顯示的對戰流程；重複呼叫時會先解除前一個綁定。
        /// </summary>
        public void Bind(MatchFlow matchFlow)
        {
            Unbind();

            _matchFlow = matchFlow;

            if (_matchFlow == null)
                return;

            _matchFlow.EnemyCountChanged += OnEnemyCountChanged;
            OnEnemyCountChanged(_matchFlow.RemainingEnemies, _matchFlow.TotalEnemies);
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (_matchFlow != null)
                _matchFlow.EnemyCountChanged -= OnEnemyCountChanged;

            _matchFlow = null;
        }

        private void OnEnemyCountChanged(int remaining, int total)
        {
            if (_text != null)
                _text.text = $"Remaining Enemies :{remaining} / {total}";
        }
    }
}
