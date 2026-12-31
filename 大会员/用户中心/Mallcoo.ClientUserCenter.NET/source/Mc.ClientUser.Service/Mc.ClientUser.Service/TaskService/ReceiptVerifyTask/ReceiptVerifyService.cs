using Mc.ClientUser.Business.MemberOpenCenter;
using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.ReceiptVerifyTask
{
    public class ReceiptVerifyService
    {
        #region repository
        private static ReceiptVerifyTaskRepo receiptVerifyTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyTaskRepo>();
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
        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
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
        private static DateTime? sptime = null;
        private static int receiptVerifyNumber = 0;
        /// <summary>
        /// 众包单审核作业
        /// </summary>
        /// <returns></returns>
        public static async Task ReceiptVerifyJob()
        {
            try
            {
                if (MemberOpenManage.IsTaskMax())
                {
                    System.Threading.Thread.SpinWait(1000);
                    Loger.GetInstance.LogInfo(string.Format("Task最大任务书{0}，Task队列数量{1}", MemberOpenManage.Max, MemberOpenManage.TaskPoll.Count()));
                    return;
                }
                ////获取众包审核配置
                //if (sptime == null || sptime < DateTime.Now.AddMinutes(-10))
                //{
                //    var config = await receiptVerifyRuleConfigRepo.GetAsync(t => t.Status == Status.Normal);
                //    if (config == null)
                //    {
                //        return;
                //    }
                //    receiptVerifyNumber = config.ReceiptVerifyNumber;
                //}
                //var item = await receiptVerifyTaskRepo.FindOneAndUpdateAsync(t => t.SyncState == SyncState.Processing && t.Status == Mall.Enum.Status.Normal && t.ReceiptVerifyNumber >= receiptVerifyNumber && (t.LockSate == 0 || (t.LockSate == 1 && t.StartTime < DateTime.Now.AddMinutes(-5))), ReceiptVerifyTaskRepo.Update.Set("StartTime", DateTime.Now).Set("LockSate", 1));
                var item = await receiptVerifyTaskRepo.FindOneAndUpdateAsync(t => t.SyncState == SyncState.Processing && t.Status == Mall.Enum.Status.Normal && t.IsComplate && (t.LockSate == 0 || (t.LockSate == 1 && t.StartTime < DateTime.Now.AddMinutes(-5))), ReceiptVerifyTaskRepo.Update.Set("StartTime", DateTime.Now).Set("LockSate", 1));
                if (item != null)
                {
                    //await MemberOpenManage.ReceiptVerifyBusiness(item);
                    MemberOpenManage.StartOne<Mc.ClientUser.Entity.Task.ReceiptVerifyTask>(item, MemberOpenManage.ReceiptVerifyBusiness);
                }
                else
                {
                    var starttime = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, ex.Message);
            }
        }
        /// <summary>
        /// 提交众包审核单
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> AddReceiptVerifyRecord(AddReceiptVerifyRecordRequest request)
        {
            ResponseModel res = new ResponseModel();
            var rvr = await receiptVerifyRecordRepo.GetAsync(t => t.ID == request.ID);
            if (rvr == null)
            {
                res.Code = -1;
                res.Message = "审核单不存在，请退出审核重新进入";
                return res;
            }
            rvr.Amount = request.Amount;
            rvr.ApprovedEndTime = DateTime.Now;
            rvr.Desc = request.Desc;
            rvr.DeviceID = request.DeviceID;
            //rvr.IsReVerify = request.IsReVerify;
            rvr.MallID = request.MallID;
            rvr.PosTicketBonusID = request.PosTicketBonusID;
            rvr.ReceiptVerifyStatus = request.ReceiptVerifyStatus;
            rvr.SerialNo = request.SerialNo;
            rvr.ShopID = request.ShopID;
            rvr.ShopName = request.ShopName;
            rvr.TradeTime = request.TradeTime;
            rvr.RejectReason = request.RejectReason;
            rvr.RVReplyMaxType = request.RVReplyMaxType;
            //var rvt = await receiptVerifyTaskRepo.GetAsync(t => t.RefID == request.PosTicketBonusID && t.Status == Status.Normal);
            //if (rvt == null)
            //{
            //    var taskno = await autoIncrementedRepo.GetIncValue(0, "ReceiptVerifyTask", "TaskNO");
            //    rvt = new Entity.Task.ReceiptVerifyTask()
            //    {
            //        MallID = request.MallID,
            //        ReceiptVerifyNumber = 1,
            //        RefID = request.PosTicketBonusID,
            //        TaskNO = taskno
            //    };
            //    rvr.TaskNO = taskno;
            //    await receiptVerifyRecordRepo.UpdateOneAsync(t => t.ID == rvr.ID, rvr, writeConcern: WriteConcern.Acknowledged);
            //    await receiptVerifyTaskRepo.InsertAsync(rvt);
            //}
            //else
            //{
            //    rvr.TaskNO = rvt.TaskNO;
            //    await receiptVerifyRecordRepo.UpdateOneAsync(t => t.ID == rvr.ID, rvr, writeConcern: WriteConcern.Acknowledged);
            //    rvt.ReceiptVerifyNumber++;
            //    await receiptVerifyTaskRepo.UpdateOneAsync(t => t.ID == rvt.ID, ReceiptVerifyTaskRepo.Update.Set("ReceiptVerifyNumber", rvt.ReceiptVerifyNumber).Set("Processing", SyncState.Processing).Set("SyncTimes", 0).Set("LockSate", 0).Set("RunNumber", 0).Set("SyncState", SyncState.Processing));
            //}

            await receiptVerifyRecordRepo.UpdateOneAsync(t => t.ID == rvr.ID, rvr, writeConcern: WriteConcern.Acknowledged);

            //if (rvr.IsReVerify == true)
            if (rvr.ReceiptVerifyType == ReceiptVerifyType.ReVerify)
            {
                var posticketbonus = await posTicketBonusRepo.GetAsync(t => t.ID == rvr.PosTicketBonusID);
                if (posticketbonus != null)
                {
                    posticketbonus.IsReVerify = false;
                    await posTicketBonusRepo.UpdateOneAsync(t => t.ID == posticketbonus.ID, PosTicketBonusRepo.Update.Set("IsReVerify", posticketbonus.IsReVerify), writeConcern: WriteConcern.Acknowledged);
                }
            }

            return res;
        }
    }
}
