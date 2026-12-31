namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 支付宝会员卡升级状态。十位表示阶段。
    /// </summary>
    public enum AliPayCardUpgradeStatus
    {
        /// <summary>
        /// 未纳入
        /// </summary>
        None = 0,

        /// <summary>
        /// 待检查
        /// </summary>
        PendingCheck = 10,

        /// <summary>
        /// 待配置
        /// </summary>
        WaitingConfig = 11,

        /// <summary>
        /// 已配置
        /// </summary>
        Configured = 12,

        /// <summary>
        /// 升级中
        /// </summary>
        Upgrading = 20,

        /// <summary>
        /// 已暂停
        /// </summary>
        Paused = 21,

        /// <summary>
        /// 升级失败
        /// </summary>
        Failed = 22,

        /// <summary>
        /// 升级完成
        /// </summary>
        Completed = 30,

        RollbackRunning = 40,
        RollbackFailed = 41,
        RollbackCompleted = 42,

        /// <summary>
        /// 本轮取消
        /// </summary>
        Canceled = 90
    }
}
