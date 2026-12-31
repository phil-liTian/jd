using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Util;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Service.TaskService.ReceiptVerifyRecordCancelTask
{
    public class ReceiptVerifyRecordCancelService
    {
        #region 仓储
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static ReceiptVerifyRuleConfigRepo receiptVerifyRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyRuleConfigRepo>();
            }
        }
        private static ReceiptVerifyRecordRepo receiptVerifyRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyRecordRepo>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 小票审核记录取消Job
        /// </summary>
        /// <returns></returns>
        public static async Task ReceiptVerifyRecordCancelJob()
        {
            ///当前时间-10分钟
            DateTime time = DateTime.Now.AddMinutes(-10);
            try
            {
                //开启配置的商场
                var mallConfigList = await mallConfigRepo.GetListAsync(t => t.IsOpenInvoiceDiscern && t.IsMallcooOutSource);
                if (mallConfigList == null && mallConfigList.Count == 0)
                {
                    return;
                }
                var mallIDList = mallConfigList.Select(t => t.MallID).ToList();
                foreach (var mallid in mallIDList)
                {
                    //审核单修改为取消（状态为处理中，审核开始时间到当前超过10分钟，未生成任务单）
                    var rvRecord = await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => t.MallID == mallid && t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approving && t.ApprovedStartTime <= time,
                            ReceiptVerifyRecordRepo.Update.Set(t => t.ReceiptVerifyStatus, ReceiptVerifyStatus.Cancel)
                            .Set(t => t.ApprovedEndTime, DateTime.Now)
                            .Set(t => t.UpdatorID, 0)
                            .Set(t => t.Updator, "系统")
                            .Set(t => t.UpdateTime, DateTime.Now));

                    if (rvRecord == null)
                    {
                        continue;
                    }

                    //复审
                    if (rvRecord.ReceiptVerifyType == ReceiptVerifyType.ReVerify)
                    {
                        //解除复审锁定
                        await posTicketBonusRepo.UpdateOneAsync(t => t.ID == rvRecord.PosTicketBonusID && t.DelStatus == Status.Normal && t.Status == PosTicketBonusStatus.WaitApprove && t.IsReVerify, PosTicketBonusRepo.Update.Set(t => t.ReVerifyLock, false));
                    }
                    //初审
                    else if(rvRecord.ReceiptVerifyType == ReceiptVerifyType.Verify)
                    {
                        //移除初审审核人
                        await posTicketBonusRepo.UpdateOneAsync(t => t.ID == rvRecord.PosTicketBonusID && t.DelStatus == Status.Normal && t.Status == PosTicketBonusStatus.WaitApprove, PosTicketBonusRepo.Update.Pull(t => t.ApproverList, rvRecord.CreatorID));
                    }
                }
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, ex.Message);
            }
        }
    }
}
