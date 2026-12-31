using System;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Repository.AliPay
{
    public static class AliPayProjectTemplateEditRules
    {
        public static bool IsPreparation(AliPayCRMConfig config) => config != null
            && AliPayCardRules.ResolveCardVersion(true, config.CardVersion) == 30
            && config.UpgradeStatus >= 10 && config.UpgradeStatus <= 12;

        public static string ValidateState(AliPayCRMConfig config, AliPayCardUpgradeTask task, DateTime now)
        {
            if (config == null || config.ID <= 0) return "请先保存开卡配置";
            var version = AliPayCardRules.ResolveCardVersion(true, config.CardVersion);
            if (version != 30 && version != 31) return "模板版本无法识别，请核对配置";
            if (AliPayCardRules.IsSaveBlocked(config.UpgradeStatus)) return "升级处理中，暂不能修改模板ID";
            if (config.UpgradeTaskID == 0)
                return config.UpgradeStatus == 0 && task == null ? null : "升级配置关联未完成，请刷新或重新添加升级商场";
            if (task == null || task.ID != config.UpgradeTaskID || task.MallID != config.MallID
                || task.TaskModelVersion != 2 || task.Status != config.UpgradeStatus)
                return "升级任务或配置已变化，请刷新后重试";
            if (IsPreparation(config))
                return task.CurrentStep != 5 && task.IsActive && string.IsNullOrWhiteSpace(task.TargetTemplateID)
                    ? null : "本轮升级目标已锁定或任务已结束，不能修改模板ID";
            if (version == 31 && config.UpgradeStatus == 30 && !task.IsActive
                && (task.DispatchLease == null || task.LeaseExpiresAt.HasValue && task.LeaseExpiresAt <= now)) return null;
            return "当前升级状态不能修改模板ID，请按现有流程处理升级任务";
        }
    }
}
