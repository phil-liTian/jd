using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.MP.Repository.Parking;
using Mc.Custom.Enum.Parking;
using Mc.Custom.Entity.Parking;
using MongoDB.Repository;
using Mc.PayCenter.Protocol;

namespace Mc.Custom.Service.HostWins.Job
{
    public class ParkingReservationJob : IJob
    {
        private string updator = "定制站点服务";
        private long updatorID = 0;
        ParkingAreaRepository parkingAreaRepo => RepositoryContainer.Resolve<ParkingAreaRepository>();
        ParkingReservationOrderRepository parkingReservationOrderRepo => RepositoryContainer.Resolve<ParkingReservationOrderRepository>();

        ParkingReservationStatisticsRepository parkingReservationStatisticsRepo = MongoDB.Repository.RepositoryContainer.Resolve<ParkingReservationStatisticsRepository>();
        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            var parkAreas = await parkingAreaRepo.GetListAsync(o => o.MallID > 0);
            foreach (var parkArea in parkAreas)
            {
                //var orderWhere = LeaseOrderRepository.Filter.Where(o => o.MallID == config.MallID);
                //orderWhere = LeaseOrderRepository.Filter.And(orderWhere, LeaseOrderRepository.Filter.In(o => o.Status, new[] { LeaseOrderStatus.Reservation, LeaseOrderStatus.WaitPay, LeaseOrderStatus.WaitLend, LeaseOrderStatus.WaitRemand }));
                //var orders = await leaseOrderRepository.GetListAsync(orderWhere);

                //foreach (var order in orders)
                //{
                //    switch (order.Status)
                //    {
                //        case LeaseOrderStatus.Reservation:
                //            break;
                //        case LeaseOrderStatus.WaitPay: break;
                //        case LeaseOrderStatus.WaitLend: break;
                //        case LeaseOrderStatus.WaitRemand: break;
                //    }
                //}
                //处理未支付订单
                await NotPayOrder(parkArea);
                //处理逾期订单
                await NotEnterOrder(parkArea);
                //处理离场订单
                await LeaveOrder(parkArea);
                //五分钟订单提醒
                await RemindOrder(parkArea);
            }
        }

        private async Task NotPayOrder(ParkingArea parkArea)
        {
            var tagTime = DateTime.Now.AddMinutes(-5);
            var orders = await parkingReservationOrderRepo.GetListAsync(o => o.MallID == parkArea.MallID && o.Status == ParkingReservationOrderStatus.WaitPay);
            foreach (var order in orders)
            {
                //关闭逾期未支付订单
                if (order.CreateTime < tagTime || order.ReservationTime < DateTime.Now)
                {
                    order.Status = ParkingReservationOrderStatus.Close;
                    order.PayStatus = Mall.Enum.PayOrderStatus.Out;
                    order.Log("业务系统", "支付超时，订单状态变更为:已关闭", updatorID, updator);
                    await RevertInventory(parkArea, order);
                    await parkingReservationOrderRepo.ChangeStatusByOrderNoAsync(order);
                }
            }
            orders = await parkingReservationOrderRepo.GetListAsync(o => o.MallID == parkArea.MallID && o.Status == ParkingReservationOrderStatus.RenewWaitPay);
            foreach (var order in orders)
            {
                //关闭逾期未支付订单
                if (order.RenewCreateTime < tagTime || order.ReservationTime < DateTime.Now)
                {
                    order.Status = ParkingReservationOrderStatus.Reservation;
                    order.RenewPayStatus = Mall.Enum.PayOrderStatus.Out;
                    order.IsRenew = false;
                    order.Log("业务系统", "延长支付超时，订单状态变更为:已预约", updatorID, updator);
                    await parkingReservationOrderRepo.ChangeStatusByOrderNoAsync(order);
                }
            }
        }

        private async Task NotEnterOrder(ParkingArea parkArea)
        {
            var tagTime = DateTime.Now;
            var orders = await parkingReservationOrderRepo.GetListAsync(o => o.MallID == parkArea.MallID && (o.Status == ParkingReservationOrderStatus.Renew || o.Status == ParkingReservationOrderStatus.Reservation));
            foreach (var order in orders)
            {
                ////判断是否超过出借时间
                //var tagTime2 = DateTime.Now.Date + order.LeaseTimeLimit;
                //if (tagTime2 < tagTime)
                //{
                //    tagTime = tagTime2;
                //}
                //关闭逾期未提货订单
                switch (order.Status)
                {

                    case ParkingReservationOrderStatus.Reservation:
                        if (order.ReservationTime < tagTime)
                        {
                            order.Status = ParkingReservationOrderStatus.Close;
                            order.Log("业务系统", "预约时间内车辆未入场，订单状态变更为:已关闭", updatorID, updator);
                            //更新库存
                            await RevertInventory(parkArea, order);
                            //通知
                            var notify = await Mc.Custom.Client.APIClient.GetInstance.ParkingReservationNotEnterOrderNotify(new ClientApp.Service.ContractModel.Parking.ParkingReservationNotEnterOrderNotifyRequest()
                            {
                                UID = order.UID,
                                MallID = order.MallID,
                                OrderNo = order.OrderNo,
                                PlateNo = order.PlateNo,
                                ParkAreaCode = order.AreaCode,
                                Time = order.ReservationTime.Value,
                            });
                            if (notify.Code != 1)
                            {
                                order.Log("业务系统", "通知车场失败，返回信息：" + notify.Message, updatorID, updator);
                                await parkingReservationOrderRepo.ChangeStatusByOrderNoAsync(order);
                            }
                            else
                            {
                                order.Log("业务系统", "通知车场成功", updatorID, updator);
                            }
                            await parkingReservationOrderRepo.ChangeStatusByOrderNoAsync(order);
                            await ParkingReservationSendMessage(order, 5);
                        }
                        break;
                    case ParkingReservationOrderStatus.Renew:
                        if (order.ReservationTime < tagTime)
                        {
                            order.Status = ParkingReservationOrderStatus.Close;
                            order.Log("业务系统", "预约时间内车辆未入场，订单状态变更为:已关闭", updatorID, updator);
                            //更新库存
                            await RevertInventory(parkArea, order);
                            //通知
                            var notify = await Mc.Custom.Client.APIClient.GetInstance.ParkingReservationNotEnterOrderNotify(new ClientApp.Service.ContractModel.Parking.ParkingReservationNotEnterOrderNotifyRequest()
                            {
                                UID = order.UID,
                                MallID = order.MallID,
                                OrderNo = order.OrderNo,
                                PlateNo = order.PlateNo,
                                ParkAreaCode = order.AreaCode,
                                Time = order.ReservationTime.Value,
                            });
                            if (notify.Code != 1)
                            {
                                order.Log("业务系统", "通知车场失败，返回信息：" + notify.Message, updatorID, updator);
                                await parkingReservationOrderRepo.ChangeStatusByOrderNoAsync(order);
                            }
                            else
                            {
                                order.Log("业务系统", "通知车场成功", updatorID, updator);
                            }
                            await parkingReservationOrderRepo.ChangeStatusByOrderNoAsync(order);
                            await ParkingReservationSendMessage(order, 5);
                        }
                        break;
                }
            }
        }

        private async Task LeaveOrder(ParkingArea parkArea)
        {
            var tagTime = DateTime.Now;
            var orders = await parkingReservationOrderRepo.GetListAsync(o => o.MallID == parkArea.MallID && o.Status == ParkingReservationOrderStatus.Leave);
            foreach (var order in orders)
            {
                //关闭已出场订单
                order.Status = ParkingReservationOrderStatus.Success;
                order.Log("业务系统", "车辆已离场，订单状态变更为:已完成", updatorID, updator);
                //更新库存
                await RevertInventory(parkArea, order);
                await parkingReservationOrderRepo.ChangeStatusByOrderNoAsync(order);
                //离场消息已在收到离场通知时发送，此处不再发送
            }
        }

        /// <summary>
        /// 订单提醒
        /// </summary>
        /// <param name="parkArea"></param>
        /// <returns></returns>
        private async Task RemindOrder(ParkingArea parkArea)
        {
            var now = DateTime.Now;
            var tagTimeStart = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0).AddMinutes(9);
            var tagTimeEnd = tagTimeStart.AddMinutes(1);
            var orders = await parkingReservationOrderRepo.GetListAsync(
                o => o.MallID == parkArea.MallID &&
                (o.Status == ParkingReservationOrderStatus.Reservation || o.Status == ParkingReservationOrderStatus.Renew) &&
                !(o.EnterTime.HasValue) &&
                o.ReservationTime.Value >= tagTimeStart &&
                o.ReservationTime.Value < tagTimeEnd
                );
            foreach (var order in orders)
            {
                var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
                {
                    MallID = order.MallID,
                    UID = order.UID,
                });
                if (userRes.Code != 1)
                {
                    continue;
                }
                await ParkingReservationSendMessage(order, 1);
            }
        }

        /// <summary>
        /// 恢复库存
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="parkAreaId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private async Task RevertInventory(ParkingArea parkingArea, ParkingReservationOrder order)
        {
            int num = 1;
            //更新库存
            var parkArea = await parkingAreaRepo.IncInventory(parkingArea.ID, num);
            //更新预约数
            await parkingReservationStatisticsRepo.UpdateReservationCount(parkingArea.MallID, parkingArea.ID, order.UID, -num);
        }


        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="order"></param>
        /// <param name="type">0预约成功，1预约即将到期10分钟提醒,2预约延长,3进场,4离场,5过期</param>
        /// <returns></returns>
        private static async Task ParkingReservationSendMessage(ParkingReservationOrder order, int type)
        {
            var now = DateTime.Now;
            string businessNodeId = "";
            bool sendSMS = true;
            switch (type)
            {
                case 0:
                    //预约成功
                    businessNodeId = "ReservationSuccess";
                    break;
                case 1:
                    //预约即将到期10分钟提醒
                    businessNodeId = "ReservationReminder";
                    break;
                case 2:
                    //预约延长
                    businessNodeId = "ReservationRenew";
                    break;
                case 3:
                    //进场
                    businessNodeId = "ReservationEnter";
                    sendSMS = false;
                    break;
                case 4:
                    //离场
                    businessNodeId = "ReservationLeave";
                    sendSMS = false;
                    break;
                case 5:
                    //过期
                    businessNodeId = "ReservationExpired";
                    sendSMS = false;
                    break;
            }

            var wxRes = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
            {
                MallId = (int)order.MallID,
                UserId = order.UID,
                Channel = MessageCenter.Protocol.MessageChannel.Wechat,
                // 业务模块编号
                BusinessModuleId = "ParkingReservation",
                // 节点编号
                BusinessNodeId = businessNodeId,
                Parameters = new Dictionary<string, string>
                {
                    { "AreaName",order.AreaName},
                    { "PlateNo",order.PlateNo},
                    { "OrderTime",order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                    { "ReservationTime",order.ReservationTime.Value.ToString("yyyy-MM-dd HH:mm:ss")},
                    { "CarEnterTime",order.EnterTime.HasValue?order.EnterTime.Value.ToString("yyyy-MM-dd HH:mm:ss"):""},
                    { "CarLeaveTime",order.LeaveTime.HasValue?order.LeaveTime.Value.ToString("yyyy-MM-dd HH:mm:ss"):""},
                },
            });
            if (sendSMS == true)
            {
                var smsRes = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                {
                    MallId = (int)order.MallID,
                    Mobile = order.Mobile,
                    Channel = MessageCenter.Protocol.MessageChannel.Mobile,
                    // 业务模块编号
                    BusinessModuleId = "ParkingReservation",
                    // 节点编号
                    BusinessNodeId = businessNodeId,
                    // 参数
                    Parameters = new Dictionary<string, string>
                {
                    { "AreaName",order.AreaName},
                    { "PlateNo",order.PlateNo},
                    { "OrderTime",order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                    { "ReservationTime",order.ReservationTime.Value.ToString("yyyy-MM-dd HH:mm:ss")},
                }
                });
            }
        }
    }
}
