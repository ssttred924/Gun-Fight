namespace GunFight.Gameplay
{
    /// <summary>
    /// 一場對戰的狀態。
    /// </summary>
    public enum MatchState
    {
        /// <summary>進行中。</summary>
        Playing,

        /// <summary>勝利：敵人全滅。</summary>
        Won,

        /// <summary>失敗：玩家死亡。</summary>
        Lost
    }
}
