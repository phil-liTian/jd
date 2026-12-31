namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 支付宝会员卡 3.1 页面与保存判断
    /// </summary>
    public static class AliPayCardRules
    {
        /// <summary>
        /// 新版形态：已是 3.1，或升级状态处于待配置到升级失败
        /// </summary>
        public static bool IsNewUi(int cardVersion, int upgradeStatus)
        {
            return cardVersion == (int)AliPayCardVersion.V3_1
                || (upgradeStatus >= (int)AliPayCardUpgradeStatus.WaitingConfig
                    && upgradeStatus <= (int)AliPayCardUpgradeStatus.Failed);
        }

        /// <summary>
        /// 执行阶段禁止保存
        /// </summary>
        public static bool IsSaveBlocked(int upgradeStatus)
        {
            return (upgradeStatus >= (int)AliPayCardUpgradeStatus.Upgrading
                && upgradeStatus < (int)AliPayCardUpgradeStatus.Completed)
                || upgradeStatus == (int)AliPayCardUpgradeStatus.RollbackRunning
                || upgradeStatus == (int)AliPayCardUpgradeStatus.RollbackFailed;
        }

        /// <summary>
        /// 仅待配置和已配置允许自动回检改写状态
        /// </summary>
        public static bool CanAutoRecheck(int upgradeStatus)
        {
            return upgradeStatus == (int)AliPayCardUpgradeStatus.WaitingConfig
                || upgradeStatus == (int)AliPayCardUpgradeStatus.Configured;
        }

        /// <summary>
        /// 待检查到升级失败展示升级提示条
        /// </summary>
        public static bool ShowsUpgradeBanner(int upgradeStatus)
        {
            return upgradeStatus >= (int)AliPayCardUpgradeStatus.PendingCheck
                && upgradeStatus <= (int)AliPayCardUpgradeStatus.Failed;
        }

        /// <summary>
        /// 没有配置，或旧文档没有 CardVersion（反序列化为 0）时按 3.0。未知非 0 值原样返回，避免误当成 3.1。
        /// </summary>
        public static int ResolveCardVersion(bool hasConfig, int storedVersion)
        {
            if (!hasConfig || storedVersion == 0)
            {
                return (int)AliPayCardVersion.V3_0;
            }

            return storedVersion;
        }
    }
}
