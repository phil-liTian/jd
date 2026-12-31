using System;
using System.Threading.Tasks;
using Mc.ClientUser.Repository.AliPay;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public class AliPayCardUpgradeManualSkipBusiness
    {
        private readonly IAliPayCardUpgradeManualSkipStore store;
        private readonly Func<DateTime> clock;

        public AliPayCardUpgradeManualSkipBusiness(IAliPayCardUpgradeManualSkipStore store, Func<DateTime> clock = null)
        {
            this.store = store;
            this.clock = clock ?? (() => DateTime.Now);
        }

        public async Task<string> SkipAsync(long taskId, long detailId, string reason, long operatorId, string operatorName)
        {
            if (taskId <= 0 || detailId <= 0) return "任务或明细参数不正确";
            if (operatorId <= 0 || string.IsNullOrWhiteSpace(operatorName)) return "当前操作人无效，请重新登录";
            var reasonError = AliPayCardUpgradeManualSkipRules.ValidateReason(reason);
            if (reasonError != null) return reasonError;
            var snapshot = await store.GetTaskAsync(taskId);
            if (snapshot == null) return "任务不存在或历史模型不支持人工跳过";
            var config = await store.GetManualSkipConfigAsync(snapshot.MallID);
            if (!AliPayCardUpgradeManualSkipRules.CanControl(snapshot, config))
                return "仅配置仍为3.0的当前升级中、暂停或失败任务支持人工跳过";

            var token = Guid.NewGuid().ToString("N");
            var task = await store.AcquireTaskAsync(taskId, token, clock(), clock().AddMinutes(10));
            if (task == null) return "任务正在调度中，请稍后重试";
            try
            {
                config = await store.GetManualSkipConfigAsync(task.MallID);
                if (!AliPayCardUpgradeManualSkipRules.CanControl(task, config) || task.Status != snapshot.Status)
                    return "任务状态或配置已变化，请刷新后重试";
                var detail = await store.GetDetailAsync(detailId);
                if (detail == null || detail.TaskID != task.ID || detail.MallID != task.MallID || detail.IsRollbackOnly)
                    return "明细不属于当前升级任务";
                if (AliPayCardUpgradeManualSkipRules.IsManualSkip(detail)) return "该明细已人工跳过，请刷新查看操作历史";
                if (AliPayCardUpgradeManualSkipRules.HasPendingBatch(task))
                    return "重推批次或统计回执正在归集，请稍后重试";
                if (!AliPayCardUpgradeManualSkipRules.CanSkip(task, detail, clock()))
                    return "仅无有效执行租约且统计已归集的失败明细可以人工跳过，请刷新后重试";
                var logId = await store.AllocateManualLogIdAsync();
                if (logId <= 0) return "无法预留操作日志，请稍后重试";
                var operation = AliPayCardUpgradeManualSkipRules.CreateOperation(detail, logId, operatorId,
                    operatorName, reason, clock());
                return await store.SkipFailedDetailAsync(task, detail, operation, token, clock())
                    ? null : "状态或租约已变化，请刷新明细确认结果后重试";
            }
            finally
            {
                await store.ReleaseTaskAsync(taskId, token, clock());
            }
        }
    }
}
