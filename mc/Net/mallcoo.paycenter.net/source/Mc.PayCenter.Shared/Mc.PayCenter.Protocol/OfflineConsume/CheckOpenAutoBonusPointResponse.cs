namespace Mc.PayCenter.Protocol.OfflineConsume
{
    /// <summary>
    /// 验证是否开启自动积分返回参数
    /// </summary>
    public class CheckOpenAutoBonusPointResponse
    {
        /// <summary>
        /// 状态  1：开启成功，其余失败
        /// </summary>
        public int Status { get; set; }
    }
}
