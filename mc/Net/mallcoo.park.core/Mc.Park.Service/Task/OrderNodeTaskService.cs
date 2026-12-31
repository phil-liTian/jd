using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.Service.Open.ContractModel;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class OrderNodeTaskService : BasicParkService
    {
        protected PorscheService porscheService = RepositoryContainer.Resolve<PorscheService>();
        protected ShopReductionTaskService shopReductionTaskService = RepositoryContainer.Resolve<ShopReductionTaskService>();
        protected AliPayOrderNodeTaskService aliPayOrderNodeTaskService = RepositoryContainer.Resolve<AliPayOrderNodeTaskService>();
        protected ParkUserService parkUserService = RepositoryContainer.Resolve<ParkUserService>();

        /// <summary>
        /// 添加节点日志
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task AddOrderNodeTask(ParkFeeOrder order)
        {
            try
            {
                OrderNodeTask orderNodeTask = new OrderNodeTask();
                orderNodeTask.MallID = order.MallID;
                orderNodeTask.OrderTradeNo = order.OrderTradeNo;
                orderNodeTask.OrderStatus = order.ParkOrderStatus;
                orderNodeTask.PlateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
                // 判重添加任务节点
                var taskModel = await orderNodeTaskRepo.GetAsync(x => x.MallID == orderNodeTask.MallID && x.OrderTradeNo == orderNodeTask.OrderTradeNo && x.OrderStatus == orderNodeTask.OrderStatus, readPreference: ReadPreference.Primary);
                if (taskModel == null)
                {
                    await orderNodeTaskRepo.FindOneAndUpdateAsync(x => x.MallID == orderNodeTask.MallID && x.OrderTradeNo == orderNodeTask.OrderTradeNo && x.OrderStatus == orderNodeTask.OrderStatus, orderNodeTask, true);
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 订单任务节点周期任务
        /// </summary>
        /// <returns></returns>
        public async Task OrderNodeTask()
        {
            var taskList = await orderNodeTaskRepo.GetListAsync(x => x.ProcessState == Enum.Task.ProcessState.Wait);
            StringBuilder sbStr = new StringBuilder();
            foreach (var item in taskList)
            {
                sbStr.Clear();
                var curItem = await orderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.ProcessState == Enum.Task.ProcessState.Wait, x => x.Set(m => m.ProcessState, Enum.Task.ProcessState.Running));
                if (curItem == null)
                {
                    continue;
                }
                var order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == item.OrderTradeNo, readPreference: ReadPreference.Primary);
                if (order == null)
                {
                    continue;
                }
                // 检查节点与订单状态是否一致，否则不进行
                if (order.ParkOrderStatus != curItem.OrderStatus)
                {
                    await orderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.ProcessState, Enum.Task.ProcessState.Completed).Set(m => m.Memo, sbStr.ToString()));
                    continue;
                }
                //事件节点，成功订单
                if (order.ParkOrderStatus == Enum.ParkOrderStatus.Success)
                {
                    #region 主动无感核销流水号
                    // 主动无感核销流水号
                    try
                    {
                        if (CommonUtil.IsNosecPayType(order.PayType) && order.PayChannel == 0
                                        && !string.IsNullOrWhiteSpace(order.PlateNo) && CommonUtil.IsVehicleNumber(order.PlateNo))
                        {
                            await enterInfoRepo.FindOneAndUpdateAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.PlateNo == order.PlateNo && x.GlobalSerialNumber == order.SerialNumber,
                    x => x.Set(m => m.verifyStatus, Enum.VerifyStatus.VerifySuccess).Set(m => m.VSUpdateTime, DateTime.Now));
                        }
                    }
                    catch { }
                    #endregion

                    #region  添加优惠信息 
                    try
                    {
                        if (order.TotalDiscount > 0)
                        {
                            #region 对目前20个（20190814）保留字段进行循环操作
                            StringBuilder sb_id = new StringBuilder();
                            StringBuilder sb_name = new StringBuilder();
                            StringBuilder sb_amount = new StringBuilder();
                            StringBuilder sb_time = new StringBuilder();
                            List<DeductionLog> dList = new List<DeductionLog>();
                            DeductionLog deductionLog = null;
                            for (int i = 1; i < 21; i++)
                            {
                                sb_id.Clear();
                                sb_name.Clear();
                                sb_amount.Clear();
                                sb_time.Clear();
                                if (i <= 10)
                                {
                                    sb_id.Append(CommonUtil.GetModelValue($"StandardFeeIDs{i}", order));
                                    sb_name.Append(CommonUtil.GetModelValue($"StandardFeeName{i}", order));
                                    sb_amount.Append(CommonUtil.GetModelValue($"StandardFeeAmountOffest{i}", order));
                                    sb_time.Append(CommonUtil.GetModelValue($"StandardFeeTimeOffset{i}", order));
                                }
                                else
                                {
                                    sb_id.Append(CommonUtil.GetModelValue($"CustomFeeIDs{i}", order));
                                    sb_name.Append(CommonUtil.GetModelValue($"CustomFeeName{i}", order));
                                    sb_amount.Append(CommonUtil.GetModelValue($"CustomFeeAmountOffest{i}", order));
                                    sb_time.Append(CommonUtil.GetModelValue($"CustomFeeTimeOffset{i}", order));
                                }
                                if (!string.IsNullOrWhiteSpace(sb_amount.ToString()) || !string.IsNullOrWhiteSpace(sb_time.ToString()))
                                {
                                    int amount = 0;
                                    int.TryParse(sb_amount.ToString(), out amount);
                                    int time = 0;
                                    int.TryParse(sb_time.ToString(), out time);
                                    if (amount > 0 || time > 0)
                                    {
                                        int bonus = 0;
                                        int.TryParse(sb_id.ToString(), out bonus);
                                        Enum.DiscountType discountType = Enum.DiscountType.None;
                                        // 根据使用的优惠信息取获取对应的类型
                                        var modelDis = await discountSettingRepo.GetAsync(x => x.MallID == order.MallID && x.BusiID == order.ParkID.ToString() 
                                        && x.OrderRecord == i.ToString() && x.BusiType == 0);
                                        if (modelDis != null)
                                        {
                                            discountType = modelDis.DiscountType;
                                        }
                                        deductionLog = new DeductionLog()
                                        {
                                            Identify = sb_id.ToString(),
                                            Name = sb_name.ToString(),
                                            Amount = sb_amount.ToString(),
                                            Time = sb_time.ToString(),
                                            CreateTime = DateTime.Now,
                                            UID = order.UID,
                                            PlateNo = order.PlateNo,
                                            PayType = order.PayType,
                                            PayChannel = order.PayChannel,
                                            OrderCreateTime = order.CreateTime,
                                            MallID = order.MallID,
                                            OrderID = order.ID,
                                            ParkID = order.ParkID,
                                            ParkName = order.ParkName,
                                            Bonus = bonus,
                                            DiscountType = discountType
                                        };
                                        dList.Add(deductionLog);
                                    }
                                }
                            }
                            await deductionLogRepo.InsertBatchAsync(dList);

                            #endregion
                        }
                    }
                    catch { }
                    #endregion

                    #region 消息中心
                    var InTime = string.Empty;
                    var OutTime = string.Empty;
                    try
                    {
                        InTime = string.IsNullOrWhiteSpace(order.EntryTime) ? "" : DateTime.Parse(order.EntryTime).ToString("yyyy年MM月dd日 HH:mm:ss");
                        OutTime = order.OutTime.HasValue ? order.OutTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss") : "";
                    }
                    catch{ }

                    try
                    {
                        await eventUnitRepo.InsertAsync(new EventUnit()
                        {
                            MallID = order.MallID,
                            ParkID = order.ParkID,
                            ParkName = order.ParkName,
                            UID = order.UID,
                            PlateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode,
                            Type = Enum.EventUnit.EventUnitType.OrderSuccess,
                            HandleInfo = Newtonsoft.Json.JsonConvert.SerializeObject(new
                            {
                                CardNo = order.MemberInfo != null ? order.MemberInfo.CardNo : "",
                                Mobile = order.MemberInfo != null ? order.MemberInfo.Mobile : "",
                                Name = "",
                                OrderId = order.ID,
                                InTime = InTime,
                                OutTime = OutTime,
                                ParkMinutes = order.ParkingMinutes,
                                ParkingFee = order.ParkingFee,
                                TotalFreeAmount = (order.ParkingFee - order.OrderPrice),
                                OrderPrice = order.OrderPrice,
                                AuthApplyId = order.AuthApplyId,
                                Uuid = order.UUID
                            })
                        });
                    }
                    catch (Exception ex)
                    {
                        sbStr.Append(ex.Message);
                    }
                    #endregion
                    #region 支付宝订单任务
                    // 支付宝订单任务
                    await aliPayOrderNodeTaskService.AddTask(order);
                    #endregion
                    #region 保时捷任务
                    await porscheService.AddTask(order);
                    #endregion
                    #region 添加缴费车牌记录
                    await parkUserService.AddPayedPlate(order);
                    #endregion
                }
                else if (order.ParkOrderStatus == Enum.ParkOrderStatus.Fail)
                {
                    //订阅入队
                    try
                    {
                        PayParkFeeNotifyPubMsgModel enterOrExitNotifyPubMsgModel = new PayParkFeeNotifyPubMsgModel
                        {
                            MallID = order.MallID,
                            ParkName = order.ParkName,
                            PlateNo = order.PlateNo,
                            Time = DateTime.Now,
                            UID = order.UID,
                            OrderPrice = order.OrderPrice / 100.0,
                            FreeAmount = order.FreeAmount / 100.0,
                            Action = (order.PayChannel == 0 ? 1 : 2),
                            OrderTradeNo = order.OrderTradeNo,
                            ParkingMinutes = order.ParkingMinutes,
                            InTime = order.EntryTime,
                            Barcode = order.Barcode,
                            CarType = CommonUtil.GetCarType(order.PlateNo).GetValue(),
                            ParkOrderStatus = order.ParkOrderStatus.GetValue(),
                            PayStatus = order.PayStatus.GetValue()
                        };
                        var publishResult = RabbitMqHelper.RabbitClient.Publish(enterOrExitNotifyPubMsgModel, ConfigUtil.RabbitMq_PayParkFee_RouteKey, ConfigUtil.RabbitMq_PayParkFee);
                    }
                    catch { }
                }
                // 记录出错情况，以便排查
                var ProcessState = Enum.Task.ProcessState.Completed;
                if (sbStr.Length > 0)
                {
                    ProcessState = Enum.Task.ProcessState.Running;
                }
                await orderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.ProcessState, ProcessState).Set(m => m.Memo, sbStr.ToString()));
            }
        }

        /// <summary>
        /// 清理已完成订单
        /// </summary>
        /// <returns></returns>
        public async Task OrderNodeTaskClear()
        {
            var taskList = await orderNodeTaskRepo.GetClearOrderList(DateTime.Now.AddDays(-3));
            if (taskList?.Count > 0)
            {
                var ids = taskList.Select(x => x.ID).ToList();
                await orderNodeTaskRepo.DeleteManyAsync(x => ids.Contains(x.ID));
            }
        }


    }
}
