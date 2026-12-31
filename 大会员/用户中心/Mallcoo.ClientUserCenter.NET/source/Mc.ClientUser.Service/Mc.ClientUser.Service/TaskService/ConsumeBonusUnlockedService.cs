using System;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MallCardUpDeCenter;
using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.Service.TaskService
{
    /// <summary>
    /// 消费积分解锁(退货退积分)
    /// </summary>
    public class ConsumeBonusUnlockedService
    {
        private readonly Logger _logger = NLogFactory.Instance;
        private readonly ConsBonusHistoryRepo consBonusHistoryRepo = RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
        private readonly ReturnBonusHistoryRepo returnBonusHistoryRepo = RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
        private readonly ReturnCouponHistoryRepo returnCouponHistoryRepo = RepositoryContainer.Resolve<ReturnCouponHistoryRepo>();

        /// <summary>
        /// 任务执行
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ExecuteAsync(int batchLimit = 200)
        {
            var response = new ResponseModel();
            DateTime time = DateTime.Now.AddMinutes(-10);
            try
            {
                var consList = await consBonusHistoryRepo.GetListAsync(t => t.ReturnLock == true && t.UpdateTime <= time, limit: batchLimit);
                if (consList == null || consList.Count == 0)
                {
                    return response;
                }

                foreach (var item in consList)
                {
                    ///解锁消费积分记录表
                    await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, ConsBonusHistoryRepo.Update.Set(t => t.ReturnLock, false).Set(t => t.CurrentReturnID, 0).Set(t => t.ConsRefundType, ConsRefundType.UnRefund).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                    var rbHistory = await returnBonusHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == item.ID && t.CurrentReturnID == item.CurrentReturnID && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Processing, readPreference: ReadPreference.PrimaryPreferred);
                    if (rbHistory == null)
                    {
                        continue;
                    }
                    //补差价的退货退积分订单
                    if (rbHistory.BonusErrCode == 3103)
                    {
                        await returnBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == rbHistory.ID, ReturnBonusHistoryRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted), writeConcern: WriteConcern.Acknowledged);
                        await returnCouponHistoryRepo.FindOneAndUpdateAsync(t => t.MallID == item.MallID && t.ConsBonusHistoryID == item.ID && t.CurrentReturnID == item.CurrentReturnID && t.Status == Mall.Enum.Status.Normal, ReturnCouponHistoryRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    }
                    else if (rbHistory.BonusErrCode != 1)//其他处理中退积分失败的订单处理为最终失败
                    {
                        await returnBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == rbHistory.ID, ReturnBonusHistoryRepo.Update.Set(t => t.SyncState, SyncState.Fail), writeConcern: WriteConcern.Acknowledged);
                    }
                }

                response.Message = $"推送待执行任务，成功: {consList.Count}";
            }
            catch (Exception ex)
            {
                response.Code = -1;
                response.Message = $"系统异常：{ex.Message} | {ex.StackTrace}";
                _logger.Error(ex, response.Message);
            }

            return response;
        }
    }
}
