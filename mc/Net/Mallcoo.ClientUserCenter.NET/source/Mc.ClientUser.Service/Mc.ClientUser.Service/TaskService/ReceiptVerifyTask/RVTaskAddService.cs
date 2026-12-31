using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MemberOpenCenter;
using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Status = Mc.Mall.Enum.Status;

namespace Mc.ClientUser.Service.TaskService.ReceiptVerifyTask
{
    public class RVTaskAddService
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
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static RVMallRuleConfigRepo rvMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 众包单审核作业
        /// </summary>
        /// <returns></returns>
        public static async Task RVTaskAddJob()
        {
            try
            {
                //开启配置的商场
                var mallConfigList = await mallConfigRepo.GetListAsync(t => t.IsOpenInvoiceDiscern && t.IsMallcooOutSource);
                if (mallConfigList == null && mallConfigList.Count == 0)
                {
                    return;
                }
                var mallIDList = mallConfigList.Select(t => t.MallID).ToList();
                var config = await receiptVerifyRuleConfigRepo.GetAsync(t => t.Status == Status.Normal);
                if (config == null)
                {
                    return;
                }
                var receiptVerifyNumber = config.ReceiptVerifyNumber;
                List<ReceiptVerifyStatus> rvStatusList = new List<ReceiptVerifyStatus>() { ReceiptVerifyStatus.Approved, ReceiptVerifyStatus.Reject, ReceiptVerifyStatus.AssignMallApprove };
                //获取小票审核记录集合（未生成任务单）
                //var rvRecordList = await receiptVerifyRecordRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && (t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved || t.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject|| t.ReceiptVerifyStatus == ReceiptVerifyStatus.AssignMallApprove) && t.TaskNO == 0, readPreference: ReadPreference.PrimaryPreferred);
                var rvRecord = await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => mallIDList.Contains(t.MallID)
                && rvStatusList.Contains(t.ReceiptVerifyStatus)
                && t.TaskNO == 0
                && t.IsLocked != true,
                ReceiptVerifyRecordRepo.Update.Set(t => t.IsLocked, true)
                , writeConcern: WriteConcern.Acknowledged);

                if (rvRecord == null)
                {
                    return;
                }

                var posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == rvRecord.PosTicketBonusID && t.DelStatus == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (posTicketBonus == null)
                {
                    //未找到拍照积分单，默认TaskNO=PosTicketBonusID，不走后续流程
                    await receiptVerifyRecordRepo.UpdateOneAsync(t => t.ID == rvRecord.ID, ReceiptVerifyRecordRepo.Update.Set(t => t.TaskNO, rvRecord.PosTicketBonusID), writeConcern: WriteConcern.Acknowledged);
                    return;
                }

                var mallRuleConfig = await rvMallRuleConfigRepo.GetAsync(t => t.MallID == rvRecord.MallID && t.Status == Status.Normal && t.IsEnable && t.ReceiptVerifyNumber > 0);
                var mallVerfiyNumber = receiptVerifyNumber;
                if (mallRuleConfig != null)
                {
                    mallVerfiyNumber = mallRuleConfig.ReceiptVerifyNumber;
                }

                var rvTask = await receiptVerifyTaskRepo.GetAsync(t => t.RefID == posTicketBonus.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (rvTask == null)
                {
                    //判断是否创建小票审核任务
                    string key = string.Format("{0}{1}", posTicketBonus.MallID, posTicketBonus.ID);
                    var isExist = await UniqueIndexCache.Instance.Exist(12, key);
                    if (isExist)
                    {
                        await receiptVerifyRecordRepo.UpdateOneAsync(t => t.ID == rvRecord.ID, ReceiptVerifyRecordRepo.Update.Set(t => t.TaskNO, 0).Set(t => t.IsLocked, false), writeConcern: WriteConcern.Acknowledged);
                        Loger.GetInstance.LogInfo("创建小票审核任务记录时触发唯一锁。");
                        return;
                    }

                    var taskno = await autoIncrementedRepo.GetIncValue(0, "ReceiptVerifyTask", "TaskNO");
                    var rvt = new Entity.Task.ReceiptVerifyTask()
                    {
                        MallID = posTicketBonus.MallID,
                        ReceiptVerifyNumber = 1,
                        RefID = posTicketBonus.ID,
                        TaskNO = taskno
                    };

                    if (rvRecord.ReceiptVerifyType == ReceiptVerifyType.AgainVerify || rvRecord.ReceiptVerifyType == ReceiptVerifyType.ErrorVerify)
                    {
                        rvt.ReceiptVerifyNumber = receiptVerifyNumber;
                        rvt.IsComplate = true;
                    }
                    else if (rvt.ReceiptVerifyNumber >= mallVerfiyNumber)
                    {
                        rvt.IsComplate = true;
                    }

                    try
                    {
                        await receiptVerifyRecordRepo.UpdateOneAsync(t => t.ID == rvRecord.ID, ReceiptVerifyRecordRepo.Update.Set(t => t.TaskNO, rvt.TaskNO), writeConcern: WriteConcern.Acknowledged);
                        await receiptVerifyTaskRepo.InsertAsync(rvt);
                    }
                    catch (Exception ex)
                    {
                        Loger.GetInstance.LogError(ex, ex.Message);
                        await receiptVerifyRecordRepo.UpdateOneAsync(t => t.ID == rvRecord.ID, ReceiptVerifyRecordRepo.Update.Set(t => t.TaskNO, 0).Set(t => t.IsLocked, false), writeConcern: WriteConcern.Acknowledged);
                    }
                }
                else
                {
                    await receiptVerifyRecordRepo.UpdateOneAsync(t => t.ID == rvRecord.ID, ReceiptVerifyRecordRepo.Update.Set(t => t.TaskNO, rvTask.TaskNO), writeConcern: WriteConcern.Acknowledged);
                    rvTask.ReceiptVerifyNumber++;
                    bool isComplate = false;
                    if (rvTask.ReceiptVerifyNumber >= mallVerfiyNumber)
                    {
                        isComplate = true;
                    }
                    await receiptVerifyTaskRepo.UpdateOneAsync(t => t.ID == rvTask.ID, ReceiptVerifyTaskRepo.Update.Set("ReceiptVerifyNumber", rvTask.ReceiptVerifyNumber).Set("SyncTimes", 0).Set("LockSate", 0).Set("RunNumber", 0).Set("SyncState", SyncState.Processing).Set(t => t.IsComplate, isComplate));
                }

            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, ex.Message);
            }
        }
    }
}
