
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;
using Mc.Park.Enum.Task;

namespace Mc.Park.Service
{
    public class NormalTaskService : BasicParkService
    {
        /// <summary>
        /// 更新UUIDTask
        /// </summary>
        /// <returns></returns>
        public async Task UUIDInfoUpdate()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            var taskList = await uUIDUpdateTaskRepo.GetOrderList(DateTime.Now.AddHours(-24), list);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await uUIDUpdateTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    #region 订单,发票信息补齐

                    var orderList = await parkFeeOrderRepo.GetListAsync(x => x.MallID == entity.MallID && x.UUID.Equals(entity.UUID) && x.UID == 0, limit: 2000, readPreference: ReadPreference.PrimaryPreferred);
                    if (orderList?.Count > 0)
                    {
                        var ParkMemberInfo = new ParkMemberInfo();
                        try
                        {
                            MallCardGetResponse mallCardRes = new MallCardGetResponse();
                            MallCardCModel mallCardModel = null;
                            mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                            { MallID = entity.MallID, UserID = entity.UID, ISRealBonus = false });
                            mallCardModel = mallCardRes.Data;
                            //当没有会员时，单独取一下用户
                            UserGetResponse user = new UserGetResponse();
                            if (mallCardModel == null || (mallCardModel != null && string.IsNullOrEmpty(mallCardModel.Mobile)))
                            {
                                user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                                { MallID = entity.MallID, UID = entity.UID });
                            }

                            ParkMemberInfo = new ParkMemberInfo(
                                mallCardModel != null ? mallCardModel.Mobile : (user.Code == 1 && user.Data != null ? user.Data.Mobile : ""),
                                mallCardModel != null ? mallCardModel.Mobile : (user.Code == 1 && user.Data != null ? user.Data.Mobile : ""),
                                mallCardModel != null ? mallCardModel.RefID : "",
                                mallCardModel != null ? mallCardModel.CardNo : "",
                                mallCardModel != null ? mallCardModel.CardTitle : "",
                                mallCardModel != null ? mallCardModel.Bonus : 0
                            );
                            foreach (var itemOrder in orderList)
                            {
                                itemOrder.UID = entity.UID;
                                itemOrder.UUIDUpdateTime = DateTime.Now;
                                itemOrder.MemberInfo = ParkMemberInfo;
                                await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == itemOrder.ID, itemOrder, writeConcern: WriteConcern.Acknowledged);

                                // 添加关联日志信息
                                await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(itemOrder, $"该游客订单关联至用户，用户ID：{entity.UID}"));
                            }
                            try
                            {
                                //发票中心， 服务台发票
                                await iCenterRepo.UpdateManyAsync(x => x.MallID == entity.MallID && x.ApplyUUID.Equals(entity.UUID) && x.ApplicantID == 0,
                         x => x.Set(m => m.ApplicantID, entity.UID).Set(m => m.UpdateTime, DateTime.Now));

                                await invoiceRepo.UpdateManyAsync(x => x.MallID == entity.MallID && x.ApplyUUID.Equals(entity.UUID) && x.ApplicantID == 0,
                        x => x.Set(m => m.ApplicantID, entity.UID).Set(m => m.ApplicantCardNo, ParkMemberInfo.CardNo).Set(m => m.ApplicantMobile, ParkMemberInfo.Mobile));
                            }
                            catch (Exception ex)
                            {
                                await HandleErrorInfo(item, ex.Message);
                                continue;
                            }
                        }
                        catch (Exception ex)
                        {
                            await HandleErrorInfo(item, ex.Message);
                            continue;
                        }
                    }

                    #endregion

                    #region 立减优惠规则,UID补齐

                    try
                    {
                        if (!string.IsNullOrWhiteSpace(entity.UUID))
                        {
                            var listUseInfo = await randomReductionUseInfoRepo.GetListByUUID(entity.MallID, entity.UUID);
                            if (listUseInfo?.Count > 0)
                            {
                                await randomReductionUseInfoRepo.UpdateManyAsync(x => x.MallID == entity.MallID && x.UUID == entity.UUID && x.UID == 0 && x.CreateTime > DateTime.Now.AddMonths(-6)
                                , x => x.Set(m => m.UID, entity.UID)
                                .Set(m => m.UpdateTime, DateTime.Now));
                            }
                        }
                    }
                    catch { }

                    #endregion

                    await uUIDUpdateTaskRepo.DeleteOneAsync(entity.ID);
                    if (!string.IsNullOrWhiteSpace(entity.UUIDInfoID))
                    {
                        await _uuidInfoRepo.DeleteOneAsync(entity.UUIDInfoID);
                    } 
                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }

        /// <summary>
        /// 设置UUIDTask重试
        /// </summary>
        /// <param name="item"></param>
        /// <param name="Message"></param>
        /// <returns></returns>
        private async Task HandleErrorInfo(UUIDUpdateTask item, string Message)
        {
            try
            {
                var entityT = await uUIDUpdateTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID,
                                   x => x.Set(u => u.ProcessState, ProcessState.NeedRetry)
                                   .Inc(u => u.RunCount, 1)
                                   .Set(u => u.Error, Message)
                                   .Set(u => u.NextRunTime, item.NextRunTime.AddSeconds(10))
                                   .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                if (entityT.RunCount > 5)
                {
                    await uUIDUpdateTaskRepo.DeleteOneAsync(item.ID);
                }
            }
            catch { }
        }

        
        // <summary>
        /// 更新UUIDTask
        /// </summary>
        /// <returns></returns>
        public async Task OrderInvoiceFixTask()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            var taskList = await orderInvoiceFixTaskRepo.GetOrderList(DateTime.Now.AddHours(-24), list);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await orderInvoiceFixTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    #region

                    try
                    {
                        var request = new InvoiceCenter.ClientApp.Service.ContractModel.QueryInvoiceOrderRequest()
                        {
                            MallID = entity.MallID,
                            UID = entity.UID,
                            InvoiceOrderNo = entity.InvoiceOrderNo
                        };
                        var res = await Mc.InvoiceCenter.Client.APIClient.GetInstance.QueryInvoiceOrderAsync(request);
                        if (res.Code == 1)
                        {
                            var tempStatus = res.Data.InvoiceStatus;
                            int status = (int)tempStatus;
                            // 对应订单进行更新
                            try
                            {
                                for (int i = 0; i < entity.OrderIDs.Count; i++)
                                {
                                    var itemOrder = entity.OrderIDs[i];
                                    await parkFeeOrderRepo.FindOneAndUpdateAsync(y => y.ID == itemOrder && y.InvoiceOrderNo == entity.InvoiceOrderNo && y.InvoiceStatus != Enum.InvoiceStatesType.Success, y => y.Set(m => m.InvoiceStatus, (Enum.InvoiceStatesType)status), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                }
                            }
                            catch { }
                            if (Enum.InvoiceStatesType.Success == (Enum.InvoiceStatesType)status)
                            {
                                // 对应的发票订单更改状态
                                try
                                {
                                    await iCenterRepo.FindOneAndUpdateAsync(y => y.MallID == item.MallID && y.InvoiceOrderNo == item.InvoiceOrderNo && y.InvoiceStatus != Enum.InvoiceStatesType.Success, x => x.Set(m => m.InvoiceStatus, Enum.InvoiceStatesType.Success).Set(m => m.UpdateTime, DateTime.Now));
                                }
                                catch { }
                                await orderInvoiceFixTaskRepo.DeleteOneAsync(entity.ID);
                            }
                            else
                            {
                                await HandleErrorInfo(item, status.ToString());
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                    }

                    #endregion

                                   
                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }

        private async Task HandleErrorInfo(OrderInvoiceFixTask item, string Message)
        {
            try
            {
                var entityT = await orderInvoiceFixTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID,
                                   x => x.Set(u => u.ProcessState, ProcessState.NeedRetry)
                                   .Inc(u => u.RunCount, 1)
                                   .Set(u => u.Error, Message)
                                   .Set(u => u.NextRunTime, item.NextRunTime.AddMinutes(GetNextMinutes(item.RunCount)))
                                   .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                if (entityT.RunCount > 10)
                {
                    await orderInvoiceFixTaskRepo.DeleteOneAsync(item.ID);
                }
            }
            catch { }
        }

        #region
        /// <summary>
        /// 5分钟,10分钟,30分钟,30分钟
        /// </summary>
        private List<int> minutesList = new List<int>()
        {
            5,
            10,
            30,
            30,
            60,
            120,
            120,
            240
        };

        private int GetNextMinutes(int runCount)
        {
            try
            {
                if (runCount > minutesList.Count)
                {
                    return 120;
                }
                return minutesList[runCount];
            }
            catch (Exception ex)
            {
                return 120;
            }
        }

        #endregion
    }
}
