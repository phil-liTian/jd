using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.Business;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.HF.Staging.Client.Models;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.Service.TaskService
{
    public class AliPayCardUpgradeDeliveryResult
    {
        public IReadOnlyList<long> Succeeded { get; set; } = Array.Empty<long>();
        public IReadOnlyList<long> Failed { get; set; } = Array.Empty<long>();
        public string Error { get; set; }
    }

    public interface IAliPayCardUpgradeDispatcher
    {
        Task<AliPayCardUpgradeDeliveryResult> SendAsync(IReadOnlyList<AliPayCardUpgradeDetail> details);
    }

    public interface IAliPayCardUpgradeOperations
    {
        Task<ResponseModel> PrepareAsync(AliPayCardUpgradeTask task, Func<Task> beforeRemote);
        Task<ResponseModel> ExecuteAsync(AliPayCardUpgradeDetail detail, Func<Task> beforeRemote);
        Task<bool> IsVersionAppliedAsync(AliPayCardUpgradeTask task);
        Task WriteLogAsync(AliPayCardUpgradeTask task, int level, string message);
        Task<ResponseModel> CompensateAsync(int limit);
    }

    public sealed class AliPayCardUpgradeDispatcher : IAliPayCardUpgradeDispatcher
    {
        private readonly string appId;
        public AliPayCardUpgradeDispatcher(string appId) { this.appId = appId; }

        public async Task<AliPayCardUpgradeDeliveryResult> SendAsync(IReadOnlyList<AliPayCardUpgradeDetail> details)
        {
            if (string.IsNullOrWhiteSpace(appId)) throw new InvalidOperationException("未配置TSP.AppID.AliPayCardUpgrade");
            var requests = details.Select(x => new StagingRequestInt64
            {
                AppID = appId, Data = x.ID, MallID = x.MallID, RouteUrl = "/AliPayCardUpgrade/Dequeue"
            }).ToList();
            var result = await StagingServiceFactory.Instance.SendBatchWithParallelAsync(requests);
            return MapDelivery(details, result);
        }

        public static AliPayCardUpgradeDeliveryResult MapDelivery(IReadOnlyList<AliPayCardUpgradeDetail> details,
            TSPAggregateSendResult<long> result)
        {
            if (result == null) return new AliPayCardUpgradeDeliveryResult { Error = "TSP推送无响应" };
            var requested = details.ToDictionary(x => x.ID);
            var rows = result.Results ?? new List<TSPSendResult<long>>();
            var groups = rows.Where(x => x?.Request != null).GroupBy(x => x.Request.Data);
            var succeeded = new List<long>();
            var failed = new List<long>();
            foreach (var group in groups)
            {
                if (group.Count() != 1 || !requested.TryGetValue(group.Key, out var detail)) continue;
                var row = group.Single();
                if (row.Request.MallID != detail.MallID || row.Request.RouteUrl != "/AliPayCardUpgrade/Dequeue") continue;
                if (row.IsSuccess) succeeded.Add(detail.ID);
                else failed.Add(detail.ID);
            }
            var known = succeeded.Count + failed.Count == details.Count && rows.Count == details.Count;
            return new AliPayCardUpgradeDeliveryResult
            {
                Failed = failed,
                Succeeded = succeeded,
                Error = known ? null : "TSP推送结果不完整，等待恢复"
            };
        }
    }

    public sealed class AliPayCardUpgradeOperations : IAliPayCardUpgradeOperations
    {
        public Task<ResponseModel> PrepareAsync(AliPayCardUpgradeTask task, Func<Task> beforeRemote) =>
            AliPayProjectFormSynchronizer.PrepareUpgradeAsync(task.MallID, task.ID, task.TargetTemplateID, beforeRemote);

        public Task<ResponseModel> ExecuteAsync(AliPayCardUpgradeDetail detail, Func<Task> beforeRemote) =>
            AliPayCardMigrationBusiness.ExecuteAsync(detail.MallID, detail.UserID, detail.MallCardSNSID,
                detail.RefID, detail.TargetTemplateID, beforeRemote, detail.TaskID);

        public Task<ResponseModel> CompensateAsync(int limit) => AliPayCardMigrationBusiness.CompensateAsync(limit);

        public async Task<bool> IsVersionAppliedAsync(AliPayCardUpgradeTask task)
        {
            var config = await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(x => x.MallID == task.MallID,
                readPreference: ReadPreference.Primary);
            return config != null && config.UpgradeTaskID == task.ID && config.CardVersion == 31 && config.UpgradeStatus == 30;
        }

        public async Task WriteLogAsync(AliPayCardUpgradeTask task, int level, string message)
        {
            try
            {
                await RepositoryContainer.Resolve<AliPayCardUpgradeLogRepo>().InsertAsync(new AliPayCardUpgradeLog
                {
                    TaskID = task.ID, MallID = task.MallID, Level = level, LogType = 4,
                    Step = task.CurrentStep, Message = message, Operator = "system"
                });
            }
            catch (Exception ex) { LogManager.GetCurrentClassLogger().Error(ex, "记录支付宝升级日志失败"); }
        }
    }
}
