using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Repository.AliPay
{
    public static class AliPayCardRollbackRules
    {
        public static string Validate(AliPayCardUpgradeTask task, AliPayCRMConfig config)
        {
            if (task == null || task.TaskModelVersion != 2) return "任务不存在或历史模型不支持回滚";
            if (config == null || config.MallID != task.MallID || config.UpgradeTaskID != task.ID)
                return "此任务已不是当前升级任务，仅可查看";
            if (config.CardVersion != 30) return "商场已切换3.1，不支持升级失败回滚";
            if (task.CurrentStep == (int)AliPayCardUpgradeStep.ApplyingVersion)
                return "版本切换中，不能回滚";
            if (string.IsNullOrWhiteSpace(task.TargetTemplateID)) return "本轮目标模板缺失，不能回滚";
            if (task.Status != 21 && task.Status != 22 && task.Status != 90 && task.Status != 40 && task.Status != 41)
                return "仅暂停、失败或已中止的当前任务可以回滚";
            return null;
        }

        public static bool NeedsRollback(AliPayCardUpgradeTask task, MallCardSNS card, AliPayCardUpgradeDetail detail)
            => card.AliPayAppliedTemplateID == task.TargetTemplateID
                || ((card.AliPayMigrationTaskID == task.ID || card.AliPayMigrationTaskID == 0)
                    && card.AliPayRequiredTemplateID == task.TargetTemplateID)
                || detail?.AttemptCount > 0 || detail?.RollbackRequired == true;

        public static bool HasNoRemoteAttempt(AliPayCardUpgradeTask task, MallCardSNS card,
            AliPayCardUpgradeDetail detail)
            => detail != null && !detail.IsRollbackOnly && detail.TargetTemplateID == task.TargetTemplateID
                && detail.RemoteAttemptCount == 0 && detail.RollbackAttemptCount == 0 && card.AliPaySourceVersion != 31
                && card.AliPayAppliedTemplateID != task.TargetTemplateID && !card.AliPayMigrationPending
                && card.AliPayMigrationTaskID == 0 && string.IsNullOrWhiteSpace(card.AliPayRequiredTemplateID)
                && card.AliPayNextCompensationTime == null;
    }
}
