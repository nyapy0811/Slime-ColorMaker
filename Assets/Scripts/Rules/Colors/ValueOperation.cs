namespace SlimeColorMaker
{
    /// <summary>
    /// 기물이 지금 색에 하는 일. 가까운 값 표시가 값 앞에 기호로 보인다(+ − =).
    /// </summary>
    public enum ValueOperation
    {
        /// <summary>값을 더한다(색 원천).</summary>
        Add,
        /// <summary>지나갈 때 값을 뺀다(레이저 벽).</summary>
        Subtract,
        /// <summary>값이 정확히 같아야 한다(문, 목적지).</summary>
        Match,
    }
}
