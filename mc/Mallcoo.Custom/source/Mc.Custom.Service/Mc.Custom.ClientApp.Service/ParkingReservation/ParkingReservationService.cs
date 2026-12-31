using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.Parking;
using Mc.Custom.ClientApp.Repository.XC;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.NoPlateCar;
using Mc.Custom.ClientApp.Service.ContractModel.Parking;
using Mc.Custom.Entity;
using Mc.Custom.Entity.Parking;
using Mc.Custom.Enum.Parking;
using Mc.Custom.Enum.XC;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.PayCenter.Client;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 车位预约
    /// </summary>
    public class ParkingReservationService
    {
        const string ExConfig_ParkingReservationEnterExitNotify = "ParkingReservation_EnterExitNotify";
        const string ExConfig_ParkingReservation_McOpen10App_ToBI = "ParkingReservation_McOpen10App_ToBI";
        /// <summary>
        /// 车辆预约区域
        /// </summary>
        private ParkingAreaRepo parkingAreaRepo => RepositoryContainer.Resolve<ParkingAreaRepo>();
        /// <summary>
        /// 车位预约订单
        /// </summary>
        private ParkingReservationOrderRepo parkingReservationOrderRepo => RepositoryContainer.Resolve<ParkingReservationOrderRepo>();
        /// <summary>
        /// 车位预约记录
        /// </summary>
        private ParkingReservationStatisticsRepo parkingReservationStatisticsRepo => RepositoryContainer.Resolve<ParkingReservationStatisticsRepo>();

        private AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();

        private NoPlateNoRecordRepo noPlateNoRecordRepo => RepositoryContainer.Resolve<NoPlateNoRecordRepo>();

        Lazy<TrdData.KeytopService> keytopService = new Lazy<TrdData.KeytopService>();

        #region 车位预约

        #region 第三方系统交互接口

        /// <summary>
        /// 车辆入场出场通知接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ParkingReservationEnterExitNotify(EnterExitNotify request)
        {

            var exConfigs = await MallExtentionConfigService.GetMallExtentionConfigValue<Dictionary<string, IEnumerable<long>>>(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = 10000,
                ConfigKey = ExConfig_ParkingReservationEnterExitNotify,
            });
            if (exConfigs.Item1)
            {
                foreach (var item in exConfigs.Item2)
                {
                    if (item.Value.Contains(request.MallID))
                    {
                        switch (item.Key)
                        {
                            case "XTD":
                                //判断是否是新天地的
                                return await XTDService.ParkingEnterExitNotify(request);
                            case "BBG":
                                Func<Entity.Parking.ParkingReservationOrder, int, Task> func = async (order, type) =>
                                {
                                    //入场即完成订单
                                    if (type == 1)
                                    {
                                        await BBGParkingReservationEnter(order);
                                    }
                                    return;
                                };
                                return await ParkingReservationEnterExit(request, func: func);
                            case "Default":
                                return await ParkingReservationEnterExit(request);
                        }
                    }
                }
                return new ResponseModel() { Code = -1, Message = "未配置此功能" };
            }
            else
            {
                return new ResponseModel() { Code = -1, Message = "系统配置错误" };
            }
        }

        /// <summary>
        /// 车辆入场出场通知接口 - 步步高
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task BBGParkingReservationEnter(ParkingReservationOrder order)
        {
            //普通退款
            var refundOrderNo = "PR_refund_" + order.OrderNo;
            order.RefundOrderNo = refundOrderNo;
            if (order.PayMethod == ParkingReservationPayMethod.Amount && order.Status != ParkingReservationOrderStatus.WaitPay)
            {
                var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                {
                    Amount = (decimal)order.Amount,
                    OperatorName = updator,
                    OperatorUserId = updatorID,
                    OrderNo = order.PayOrderID,
                    RefundDes = "预约完成退款",
                    RefundNo = refundOrderNo
                });
                if (refundRes.Code == 1)
                {
                    order.Status = ParkingReservationOrderStatus.Refunding;
                    order.PayStatus = Mall.Enum.PayOrderStatus.Refunding;
                    order.UpdateTime = DateTime.Now;
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = "业务系统 ---> 创建退款单成功",
                        UpdateTime = DateTime.Now,
                        Updator = updator,
                        UpdatorID = updatorID
                    });
                }
                else
                {
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = $"业务系统--->创建退款单失败,{refundRes.Message}",
                        UpdateTime = DateTime.Now,
                        Updator = updator,
                        UpdatorID = updatorID
                    });
                }
            }
            if (order.PayMethod == ParkingReservationPayMethod.Bonus)
            {
                //积分
                var bonusRes = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    MallID = order.MallID,
                    UserID = order.UID,
                    RefID = order.RefundOrderNo,
                    TradeSerialNo = order.RefundOrderNo,
                    BonusAction = ClientUser.Enum.BonusAction.BookParking_Return,
                    Bonus = order.Bonus,
                    Reason = "车位预约完成退还积分",
                    BonusTime = DateTime.Now,
                });
                if (bonusRes.Code != 1)
                {
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = $"业务系统 ---> 预约退积分失败，{bonusRes.Message}",
                        UpdateTime = DateTime.Now,
                        Updator = updator,
                        UpdatorID = updatorID
                    });
                }
                else
                {
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = "业务系统 ---> 预约退积分成功",
                        UpdateTime = DateTime.Now,
                        Updator = updator,
                        UpdatorID = updatorID
                    });
                    order.RenewPayStatus = Mall.Enum.PayOrderStatus.RefundSuccess;
                    order.Status = ParkingReservationOrderStatus.Success;
                }
                var parkingArea = await GetParkingAreaAsync(order.MallID, id: order.AreaID);
                await ChangeInventory(order.MallID, order.AreaID, order.UID, 1, parkingArea.IsTrdInventory);
            }
            await parkingReservationOrderRepo.UpdateOne(order);
        }

        /// <summary>
        /// 车辆入场出场通知接口 - 标准流程
        /// </summary>
        /// <param name="request"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        private async Task<ResponseModel> ParkingReservationEnterExit(EnterExitNotify request, Func<ParkingReservationOrder, int, Task> func = null)
        {
            if (string.IsNullOrWhiteSpace(request.ParkAreaCode) || string.IsNullOrWhiteSpace(request.PlateNo) || string.IsNullOrWhiteSpace(request.Time))
            {
                return new ResponseModel() { Code = 2, Message = "参数异常" };
            }

            if (!await parkingAreaRepo.ExistsAsync(o => o.MallID == request.MallID && o.ParkAreaCode == request.ParkAreaCode))
            {
                return new ResponseModel() { Code = 1101, Message = "没有找到相关预约区域" };
            }

            var order = await parkingReservationOrderRepo.GetAsync(o => o.MallID == request.MallID && o.AreaCode == request.ParkAreaCode && o.PlateNo == request.PlateNo, sortExp: o => o.CreateTime, sortType: SortType.Descending);

            if (order == null || (order.Status != ParkingReservationOrderStatus.Reservation && order.Status != ParkingReservationOrderStatus.Renew && order.Status != ParkingReservationOrderStatus.RenewWaitPay && order.Status != ParkingReservationOrderStatus.Enter))
            {
                return new ResponseModel() { Code = 1102, Message = "未找到有效的预约订单" };
            }

            if (request.Type == 0 && order.Status != ParkingReservationOrderStatus.Enter)
            {
                return new ResponseModel() { Code = 1102, Message = "未找到有效的预约订单" };
            }

            //进场时判断预约是否已过期
            if (request.Type == 1 && order.ReservationTime.Value < DateTime.Now)
            {
                return new ResponseModel() { Code = 1102, Message = "未找到有效的预约订单" };
            }
            //重复出入场判断
            if (request.Type == 1 && order.Status == ParkingReservationOrderStatus.Enter)
            {
                return new ResponseModel() { Code = 2, Message = "车辆已入场" };
            }
            if (request.Type == 0 && order.Status == ParkingReservationOrderStatus.Leave)
            {
                return new ResponseModel() { Code = 2, Message = "车辆已离场" };
            }

            //处理预约操作
            switch (request.Type)
            {
                case 0:
                    order.Status = ParkingReservationOrderStatus.Leave;
                    order.ParkingStatus = order.Status.GetDesc();
                    order.LeaveTime = DateTime.Now;
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = "业务系统 ---> 车场推送出场通知，订单状态变更为:已离场",
                        UpdateTime = DateTime.Now,
                        Updator = "业务系统",
                    });

                    break;
                case 1:
                    order.Status = ParkingReservationOrderStatus.Enter;
                    order.EnterTime = DateTime.Now;
                    order.ParkingStatus = order.Status.GetDesc();
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = "业务系统 ---> 车场推送入场通知，订单状态变更为:已入场",
                        UpdateTime = DateTime.Now,
                        Updator = "业务系统",
                    });
                    break;
            }

            await parkingReservationOrderRepo.FindOneAndUpdateAsync(ParkingReservationOrderRepo.Filter.Where(e => e.ID == order.ID), ParkingReservationOrderRepo.Update
            .Set(e => e.Status, order.Status)
            .Set(e => e.ParkingStatus, order.ParkingStatus)
            .Set(e => e.EnterTime, order.EnterTime)
            .Set(e => e.LeaveTime, order.LeaveTime)
            .Set(e => e.Logs, order.Logs)
            .Set(e => e.UpdateTime, DateTime.Now));

            if (func != null)
            {
                await func(order, request.Type);
            }
            //发送消息
            switch (request.Type)
            {
                case 0:
                    //离场
                    await ParkingReservationSendMessage(order, 4);
                    break;
                case 1:
                    //入场
                    await ParkingReservationSendMessage(order, 3);
                    break;
            }
            return new ResponseModel() { Code = 1, Message = "成功" };
        }

        /// <summary>
        /// 预约订单逾期通知接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ParkingReservationNotEnterOrderNotify(ParkingReservationNotEnterOrderNotifyRequest request)
        {
            var result = await NotifyParking(request.MallID, request.OrderNo, ParkingReservationNotifyType.Cancel, request.Time, isNeedUpdateOrder: true);
            if (!result.Success)
            {
                return new ResponseModel { Code = 0, Message = result.Message };
            }
            return new ResponseModel { Code = 1 };
        }

        /// <summary>
        /// 载入第三方车场车位信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkArea"></param>
        /// <returns></returns>
        private async Task LoadTrdParkingAreaInventoryAsync(long mallId, ParkingArea parkArea)
        {
            switch (parkArea.TrdParkingType)
            {
                case TrdParkingType.Keytop:
                    var trdRes = await keytopService.Value.GetAreaFreeSpaceNum(mallId, DateTime.Now);
                    if (trdRes.areaInfo != null)
                    {
                        var tagAreaInfo = trdRes.areaInfo.FirstOrDefault(o => o.areaCode.ToString() == parkArea.TrdAreaId);
                        if (tagAreaInfo == null)
                        {
                            //"停车场找不到匹配的预约区域信息";
                        }
                        else
                        {
                            parkArea.Inventory = tagAreaInfo.freeSpaceNum;
                        }
                    }
                    //获取剩余车位数
                    //res.Data.Inventory = trdRes.
                    break;
                default:
                    throw new NotSupportedException("不支持此车场");
            }
        }

        /// <summary>
        /// 预约通知接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <param name="reservationTime"></param>
        /// <param name="type"></param>
        /// <param name="parkingArea"></param>
        /// <param name="order"></param>
        /// <param name="isNeedUpdateOrder">是否需要更新订单信息</param>
        /// <returns></returns>
        public async Task<FuncResult> NotifyParking(long mallId, string orderNo, ParkingReservationNotifyType type, DateTime? reservationTime = null, ParkingArea parkingArea = null, ParkingReservationOrder order = null, bool isNeedUpdateOrder = false)
        {
            var result = new FuncResult();
            bool orderInNull = false;
            if (order is null)
            {
                orderInNull = true;
                order = await parkingReservationOrderRepo.GetAsync(o => o.MallID == mallId && o.OrderNo == orderNo);
            }
            if (parkingArea is null)
            {
                parkingArea = await GetParkingAreaAsync(mallId, order.AreaID);
            }
            if (!reservationTime.HasValue)
            {
                reservationTime = order.ReservationTime;
            }

            ParkingReservation.ITrdParkingReservation trdParkingReservation;
            switch (parkingArea.TrdParkingType)
            {
                case TrdParkingType.Keytop:
                    trdParkingReservation = keytopService.Value;
                    break;
                default:
                    trdParkingReservation = new TNWYParkingReservationService();
                    break;
            }
            var res = await trdParkingReservation.NotifyParking(mallId, type, parkingArea, order);
            result.Success = res.Success;
            if (res.Success)
            {
                order.Logs.Add(new ParkingReservationOrderLog()
                {
                    Operation = "业务系统 ---> 通知车场成功",
                    UpdateTime = DateTime.Now,
                    Updator = "业务系统",
                });
            }
            else
            {
                order.Logs.Add(new ParkingReservationOrderLog()
                {
                    Operation = $"业务系统 ---> 通知车场失败，返回信息：“{res.Message}”",
                    UpdateTime = DateTime.Now,
                    Updator = "业务系统",
                });
            }
            //是否需要更新订单信息
            if (res.Data || (orderInNull && isNeedUpdateOrder))
            {
                await parkingReservationOrderRepo.UpdateOne(order);
            }
            return res;
        }

        #region 第三方系统
        /// <summary>
        /// 天宁吾悦车位预约
        /// </summary>
        public class TNWYParkingReservationService : ParkingReservation.ITrdParkingReservation
        {
            public async Task<FuncResult<bool>> NotifyParking(long mallId, ParkingReservationNotifyType type, ParkingArea parkArea, ParkingReservationOrder order)
            {
                var response = await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(
                    new MVip.Contract.Param.AnyParam()
                    {
                        MallID = mallId,
                        Method = "OrderParkByVIP",
                        Args = new List<string>() {
                        mallId.ToString(),
                        order.OrderNo,
                        order.PlateNo,
                        parkArea.ParkAreaCode,
                        order.ReservationTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                        type.GetValue().ToString()
                        }
                    });
                if (response.Code == 1)
                {
                    return new FuncResult<bool>() { Success = true, Message = response.Message };
                }

                return new FuncResult<bool>() { Success = false, Message = response.Message };
            }
        }
        #endregion

        #region 第三方系统接口处理

        #endregion

        #endregion

        #region 标准流程
        /// <summary>
        /// 获取预约区域配置信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="parkAreaCode"></param>
        /// <returns></returns>
        private async Task<ParkingArea> GetParkingAreaAsync(long mallId, long id = 0, string parkAreaCode = "")
        {
            ParkingArea parkArea = await parkingAreaRepo.GetAsync(mallId, id, parkAreaCode);
            //如果为第三方车位管理，读取第三方库存
            if (parkArea.IsTrdInventory)
            {
                await LoadTrdParkingAreaInventoryAsync(mallId, parkArea);
            }

            return parkArea;
        }

        /// <summary>
        /// 预约订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ParkingReservationOrderDetailResponse> ParkingReservationOrderDetail(ParkingReservationOrderDetailRequest request)
        {
            //if (request.MallID < 1 || request.UID < 1 || string.IsNullOrWhiteSpace(request.OrderNo))
            if (request.MallID < 1 || request.UID < 1)
            {
                return new ParkingReservationOrderDetailResponse() { Code = 2, Message = "参数异常" };
            }

            ParkingReservationOrder order = null;
            if (string.IsNullOrEmpty(request.OrderNo))
            {
                order = await parkingReservationOrderRepo.GetAsync(o => o.MallID == request.MallID && o.UID == request.UID, sortExp: o => o.CreateTime, sortType: SortType.Descending);
            }
            else
            {
                order = await parkingReservationOrderRepo.GetAsync(o => o.MallID == request.MallID && o.UID == request.UID && o.OrderNo == request.OrderNo);
            }
            if (order == null)
            {
                return new ParkingReservationOrderDetailResponse() { Code = 0, Message = "订单不存在" };
            }
            var area = await GetParkingAreaAsync(request.MallID, order.AreaID);
            if (area == null)
            {
                return new ParkingReservationOrderDetailResponse() { Code = 0, Message = "订单信息有误，没有找到相关的预约区域" };
            }
            return new ParkingReservationOrderDetailResponse()
            {
                Data = new ParkingReservationOrderDetailModel()
                {
                    OrderNo = order.OrderNo,
                    Time = order.ReservationTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    Plate = order.PlateNo,
                    Amount = order.Amount,
                    Bonus = order.Bonus,
                    PayMethod = order.PayMethod.GetDesc(),
                    PayType = order.PayType.GetDesc(),
                    CreateTime = order.CreateTime.ToString("yyyy.MM.dd HH:mm"),
                    Status = order.Status.GetValue(),
                    Image = area.Image,
                    RuleLink = area.RuleLink,
                    IsRenew = order.IsRenew,
                    AreaName = order.AreaName,
                    ReservationMinute = order.ReservationMinute,
                    ReservationTimeLimitNear = order.ReservationTimeLimitNear,
                    ParkingStatus = order.ParkingStatus,
                    RenewMinute = area.RenewConfig.Minute,
                    IsEnter = order.EnterTime.HasValue,
                }
            };
        }

        /// <summary>
        /// 预约延长信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ParkingReservationOrderDetailResponse> ParkingReservationRenewInfo(ParkingReservationOrderDetailRequest request)
        {
            //if (request.MallID < 1 || request.UID < 1 || string.IsNullOrWhiteSpace(request.OrderNo))
            if (request.MallID < 1 || request.UID < 1)
            {
                return new ParkingReservationOrderDetailResponse() { Code = 2, Message = "参数异常" };
            }

            ParkingReservationOrder order = null;
            if (string.IsNullOrEmpty(request.OrderNo))
            {
                order = await parkingReservationOrderRepo.GetAsync(o => o.MallID == request.MallID && o.UID == request.UID, sortExp: o => o.CreateTime, sortType: SortType.Descending);
            }
            else
            {
                order = await parkingReservationOrderRepo.GetAsync(o => o.MallID == request.MallID && o.UID == request.UID && o.OrderNo == request.OrderNo);
            }
            if (order == null)
            {
                return new ParkingReservationOrderDetailResponse() { Code = 0, Message = "订单不存在" };
            }
            var area = await GetParkingAreaAsync(request.MallID, order.AreaID);
            if (area == null)
            {
                return new ParkingReservationOrderDetailResponse() { Code = 0, Message = "订单信息有误，没有找到相关的预约区域" };
            }
            return new ParkingReservationOrderDetailResponse()
            {
                Data = new ParkingReservationOrderDetailModel()
                {
                    OrderNo = order.OrderNo,
                    Time = order.ReservationTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    Plate = order.PlateNo,
                    Amount = area.RenewConfig.Amount,
                    Bonus = area.RenewConfig.Bonus,
                    RenewMinute = area.RenewConfig.Minute,
                    CreateTime = order.CreateTime.ToString("yyyy.MM.dd HH:mm"),
                    Status = order.Status.GetValue(),
                    IsRenew = order.IsRenew,
                    AreaName = order.AreaName,
                    ReservationMinute = order.ReservationMinute,
                    ReservationTimeLimitNear = order.ReservationTimeLimitNear,
                    ParkingStatus = order.ParkingStatus,
                    RenewPayOrderID = order.RenewPayOrderID,
                    MPOperationMessage = order.MPOperationMessage,
                }
            };
        }

        /// <summary>
        /// 预约区域信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ParkingReservationAreaInfoResponse> ParkingReservationAreaInfo(ParkingReservationAreaInfoRequest request)
        {
            var areaInfo = await GetParkingAreaAsync(request.MallID, request.AreaConfigId);
            var order = await parkingReservationOrderRepo.GetListAsync(o => o.MallID == request.MallID && o.UID == request.UID, sortExp: o => o.CreateTime, sortType: SortType.Descending, limit: 1);

            if (areaInfo != null)
            {
                var result = new ParkingReservationAreaInfoResponse()
                {
                    Data = new ParkingReservationAreaInfoModel()
                    {
                        ID = areaInfo.ID,
                        AreaCode = areaInfo.ParkAreaCode,
                        Name = areaInfo.Name,
                        Address = areaInfo.Address,
                        Inventory = areaInfo.Inventory,
                        TimeConfig = areaInfo.ReservationTimeConfig.Select(o => new ContractModel.Parking.ReservationTimeConfigModel()
                        {
                            Amount = o.Amount,
                            Bonus = o.Bonus,
                            Minute = o.Minute
                        }),
                        RenewTimeConfig = new ContractModel.Parking.ReservationTimeConfigModel()
                        {
                            Amount = areaInfo.RenewConfig.Amount,
                            Bonus = areaInfo.RenewConfig.Bonus,
                            Minute = areaInfo.RenewConfig.Minute,
                        },
                        //Plates = orders.Select(o => o.PlateNo).Distinct(),
                        RuleLink = areaInfo.RuleLink,
                    }
                };
                if (order != null && order.Count == 1 && order[0] != null)
                {
                    result.Data.LastOrderStatus = order[0].Status;
                    result.Data.PayOrderID = order[0].PayOrderID;
                    result.Data.PlateNo = order[0].PlateNo;
                    result.Data.Amount = order[0].Amount;
                    result.Data.OrderNo = order[0].OrderNo;
                }
                return result;
            }
            return new ParkingReservationAreaInfoResponse()
            {
                Code = 0,
                Message = "无预约区域信息"
            };
        }

        ///// <summary>
        ///// 预约区域信息 - 第三方车场车位数据
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="trdType"></param>
        ///// <returns></returns>
        //public async Task<ParkingReservationAreaInfoResponse> ParkingReservationTrdAreaInfo(ParkingReservationAreaInfoRequest request, ParkingTrdType trdType)
        //{

        //    //获取标准预约区域信息
        //    var res = await ParkingReservationAreaInfo(request);
        //    //获取第三方车场信息
        //    switch (trdType)
        //    {
        //        case ParkingTrdType.Keytop:
        //            var trdRes = await keytopService.Value.GetReservableInfo(request.MallID, DateTime.Now);
        //            if (trdRes.reserveList != null)
        //            {
        //                var tagAreaInfo = trdRes.reserveList.FirstOrDefault(o => o.type == 1 && o.addrId == res.Data.AreaId);
        //                if (tagAreaInfo == null)
        //                {
        //                    res.Message = "停车场找不到匹配的预约区域信息";
        //                }
        //                else
        //                {
        //                    res.Data.Inventory = tagAreaInfo.free;
        //                }
        //            }
        //            //获取剩余车位数
        //            //res.Data.Inventory = trdRes.
        //            break;
        //        default:
        //            throw new NotSupportedException("不支持此车场");
        //    }
        //    return res;
        //}

        /// <summary>
        /// 预约订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ParkingReservationOrderListResponse> ParkingReservationOrderList(ParkingReservationOrderListRequest request)
        {
            var result = new ParkingReservationOrderListResponse();
            System.Linq.Expressions.Expression<Func<ParkingReservationOrder, bool>> whereExp = o => o.MallID == request.MallID && o.UID == request.UID;
            var count = await parkingReservationOrderRepo.CountAsync(whereExp);
            var list = await parkingReservationOrderRepo.GetListAsync(whereExp, sortExp: o => o.ID, sortType: SortType.Descending, limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            if (list != null)
            {
                result.Data = list.Select(o => new ParkingReservationOrderListModel()
                {
                    Time = o.CreateTime.ToString("yyyy.MM.dd HH:mm"),
                    Status = o.Status.GetValue(),
                    StatusName = o.Status.GetDesc(),
                    OrderNo = o.OrderNo,
                    Plate = o.PlateNo,
                    AreaName = o.AreaName,
                    ReservationMinute = o.ReservationMinute,
                    PayMethod = o.PayMethod.GetDesc(),
                    PayType = o.PayType.GetDesc(),
                    Amount = o.Amount,
                    Bonus = o.Bonus,
                    PayOrderID = o.PayOrderID,
                    RenewPayOrderID = o.RenewPayOrderID,
                    MPOperationMessage = o.MPOperationMessage,
                });
            }
            return result;
        }

        /// <summary>
        /// 预约车位
        /// </summary>
        /// <returns></returns>
        public async Task<ParkingReservationCreateOrderResponse> ParkingReservationCreateOrder(ParkingReservationCreateOrderRequest request)
        {
            var result = new ParkingReservationCreateOrderResponse();
            #region 参数校验

            if (string.IsNullOrWhiteSpace(request.ParkAreaCode))
            {
                result.Code = 0;
                result.Message = "停车场区域编号不能为空";
                return result;
            }
            if (request.PayMethod == Enum.Parking.ParkingReservationPayMethod.none)
            {
                result.Code = 0;
                result.Message = "支付方式不存在";
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.PlateNo))
            {
                result.Code = 0;
                result.Message = "车牌号不能为空";
                return result;
            }
            if (request.Minute < 1)
            {
                result.Code = 0;
                result.Message = "预留时长有误";
                return result;
            }

            #endregion

            var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
            {
                MallID = request.MallID,
                UID = request.UID,
            });
            if (userRes.Code != 1)
            {
                result.Code = userRes.Code;
                result.Message = userRes.Message;
                return result;
            }

            var mallcardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcardRes.Code != 1)
            {
                result.Code = mallcardRes.Code;
                result.Message = mallcardRes.Message;
                return result;
            }

            //空余车位判断
            var parkingArea = await GetParkingAreaAsync(request.MallID, parkAreaCode: request.ParkAreaCode);
            if (parkingArea == null)
            {
                result.Code = 0;
                result.Message = "停车场信息有误，预约失败";
                return result;
            }

            if (parkingArea.IsGranted)
            {

                //获取付费会员信息
                var memberProRes = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID,
                });
                if (memberProRes.Code != 1)
                {
                    result.Code = memberProRes.Code;
                    result.Message = memberProRes.Message;
                    return result;
                }
                if (memberProRes.Data.MemberPlusStatus != MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                {
                    result.Code = 0;
                    result.Message = "未开通付费会员，暂不支持预约";
                    return result;
                }
            }
            var _order = await parkingReservationOrderRepo.GetListAsync(o => o.MallID == request.MallID && o.UID == request.UID, sortExp: o => o.CreateTime, sortType: SortType.Descending, limit: 1);
            if (_order != null && _order.Count == 1 && _order[0] != null)
            {
                if (_order[0].Status == ParkingReservationOrderStatus.WaitPay)
                {
                    result.Code = 6;
                    result.Message = ParkingReservationOrderStatus.WaitPay.GetDesc();
                    return result;
                }
            }

            //是否允许预约
            if (!mallcardRes.Data.CardTypeID.HasValue || !parkingArea.MallCardTypes.Contains(mallcardRes.Data.CardTypeID.Value))
            {
                result.Code = 0;
                result.Message = "当前会员等级不支持预约车位";
                return result;
            }

            var reservationTimeConfig = parkingArea.ReservationTimeConfig.SingleOrDefault(o => o.Minute == request.Minute);
            if (reservationTimeConfig == null)
            {
                result.Code = 0;
                result.Message = "预留时长有误";
                return result;
            }
            //剩余车位数据判断
            if (parkingArea.Inventory < 1)
            {
                result.Code = 2;
                result.Message = "无空余车位";
                return result;
            }

            //是否已预约
            var statistic = await parkingReservationStatisticsRepo.GetAsync(o => o.MallID == request.MallID && o.AreaID == parkingArea.ID && o.UID == request.UID);
            if (statistic != null)
            {
                if (statistic.Count >= parkingArea.ReservationLimit)
                {
                    result.Code = 3;
                    result.Message = "当前已预约，无法重复预约";
                    return result;
                }
            }

            //预约流程

            // 生成订单号
            var orderNo = "PR" + await autoIncrementedRepo.GetSerialNumberWidthMallID("ParkingReservationOrder", "ID", request.MallID);
            var order = new ParkingReservationOrder()
            {
                MallID = request.MallID,
                OrderNo = orderNo,
                UID = request.UID,
                AreaID = parkingArea.ID,
                AreaCode = parkingArea.ParkAreaCode,
                AreaName = parkingArea.Name,
                Mobile = mallcardRes.Data.Mobile,
                CardNo = mallcardRes.Data.CardNo,
                PlateNo = request.PlateNo,
                Status = Enum.Parking.ParkingReservationOrderStatus.NewCreate,
                PayMethod = request.PayMethod,
                ReservationMinute = request.Minute,
                ReservationTime = DateTime.Now.AddMinutes(request.Minute),
                ReservationTimeLimitNear = parkingArea.ReservationTimeLimitNear,
                Logs = new List<ParkingReservationOrderLog>(),

            };
            if (request.PayMethod == Enum.Parking.ParkingReservationPayMethod.Amount)
            {
                order.Amount = reservationTimeConfig.Amount;
            }
            else
            {
                order.Bonus = reservationTimeConfig.Bonus;
            }

            await parkingReservationOrderRepo.InsertAsync(order);

            //库存变更
            try
            {
                await ChangeInventory(request.MallID, parkingArea.ID, request.UID, -1, parkingArea.IsTrdInventory);
            }
            catch (ArgumentOutOfRangeException)
            {
                order.Status = Enum.Parking.ParkingReservationOrderStatus.Close;
                await parkingReservationOrderRepo.FindOneAndUpdateAsync(ParkingReservationOrderRepo.Filter.Where(e => e.ID == order.ID), ParkingReservationOrderRepo.Update
                .Set(e => e.Status, order.Status)
                .Set(e => e.PayStatus, order.PayStatus)
                .Set(e => e.PayOrderID, order.PayOrderID)
                .Set(e => e.Logs, order.Logs)
                .Set(e => e.UpdateTime, DateTime.Now));
                return result;
            }

            var logs = new List<ParkingReservationOrderLog> {
                new ParkingReservationOrderLog {
                    Operation = "业务系统 ---> 用户预约成功，成功创建车位预约订单",
                    UpdateTime = DateTime.Now,
                    Updator = userRes.Data.UserName,
                    UpdatorID = request.UID
                }
            };
            order.Logs = logs;
            if (request.PayMethod == Enum.Parking.ParkingReservationPayMethod.Amount)
            {
                //order.PayType = 1;
                var payOrder = new PayOrderRequest
                {
                    OrderNo = order.OrderNo,
                    Amount = (decimal)order.Amount,
                    MallId = request.MallID,
                    OrderDes = $"车位预约-{parkingArea.Name}",
                    UserId = request.UID,
                    ExpireMintues = 5,//订单过期时间
                    PayTarget = 13,
                    ReturnUrl = request.CallbackUrl + order.OrderNo,
                    CreateTime = DateTime.Now,
                };
                var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                if (createPayOrder.Code != 1)
                {
                    // 创建支付中心支付单
                    logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = $"业务系统 ---> 创建支付中心支付单失败，{createPayOrder.Message},订单状态变更为:订单关闭",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                    order.Status = Enum.Parking.ParkingReservationOrderStatus.Close;
                    // 还原库存
                    await ChangeInventory(request.MallID, parkingArea.ID, request.UID, 1, parkingArea.IsTrdInventory);
                    result.Code = createPayOrder.Code;
                    result.Message = createPayOrder.Message;
                    //return result;
                }
                else
                {
                    logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = "业务系统 ---> 创建支付订单成功，订单状态变更为:待支付",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                    order.PayOrderID = createPayOrder.Data.PayOrderId;
                    order.PayStatus = Mall.Enum.PayOrderStatus.WaitPay;
                    order.Status = Enum.Parking.ParkingReservationOrderStatus.WaitPay;

                    result.Data = new ParkingReservationCreateOrderModel
                    {
                        PayOrderID = order.PayOrderID
                    };
                }
            }
            else
            {
                //积分支付
                var bonusRes = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID,
                    RefID = order.OrderNo,
                    TradeSerialNo = order.OrderNo,
                    Bonus = -order.Bonus,
                    BonusAction = ClientUser.Enum.BonusAction.BookParking,
                    Reason = "车位预约" + parkingArea.Name,
                    BonusTime = DateTime.Now,
                });
                if (bonusRes.Code != 1)
                {
                    logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = $"业务系统 ---> 积分支付失败，{bonusRes.Message},订单状态变更为:订单关闭",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                    order.Status = Enum.Parking.ParkingReservationOrderStatus.Close;
                    // 还原库存
                    await ChangeInventory(request.MallID, parkingArea.ID, request.UID, 1, parkingArea.IsTrdInventory);
                    result.Code = bonusRes.Code;
                    result.Message = bonusRes.Message;
                    //return result;
                }
                else
                {
                    logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = "业务系统 ---> 积分支付成功，订单状态变更为:已预约",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                    order.PayStatus = Mall.Enum.PayOrderStatus.Payed;
                    order.PayTime = DateTime.Now;
                    order.Status = Enum.Parking.ParkingReservationOrderStatus.Reservation;
                    order.ParkingStatus = "未入场";
                    order.IsReservation = true;

                    //通知车场
                    var notifyRes = await NotifyParking(request.MallID, order.OrderNo, ParkingReservationNotifyType.Success, parkingArea: parkingArea, order: order);
                    //通知失败，取消订单
                    if (!notifyRes.Success)
                    {
                        //order.Status = ParkingReservationOrderStatus.CanceledMP;
                        //积分支付，同步取消
                        await ParkingReservationCreateOrderErrorSystemCancel(order, parkingArea, userRes, mallcardRes);
                        result.Code = 0;
                        result.Message = "车位预约失败";
                        return result;
                    }
                }
            }

            await parkingReservationOrderRepo.FindOneAndUpdateAsync(ParkingReservationOrderRepo.Filter.Where(e => e.ID == order.ID), ParkingReservationOrderRepo.Update
                .Set(e => e.Status, order.Status)
                .Set(e => e.TrdOrderNo, order.TrdOrderNo)
                .Set(e => e.IsReservation, order.IsReservation)
                .Set(e => e.ParkingStatus, order.ParkingStatus)
                .Set(e => e.PayStatus, order.PayStatus)
                .Set(e => e.PayTime, order.PayTime)
                .Set(e => e.PayOrderID, order.PayOrderID)
                .Set(e => e.Logs, order.Logs)
                .Set(e => e.UpdateTime, DateTime.Now));

            //发送模板消息
            if (order.Status == ParkingReservationOrderStatus.Reservation)
            {
                await ParkingReservationSendMessage(order, 0);
            }

            return result;

        }


        /// <summary>
        /// 延长预约
        /// </summary>
        /// <returns></returns>
        public async Task<ParkingReservationRenewResponse> ParkingReservationRenewOrder(ParkingReservationRenewRequest request)
        {
            var result = new ParkingReservationRenewResponse();
            #region 参数校验

            if (string.IsNullOrWhiteSpace(request.OrderNo))
            {
                result.Code = 0;
                result.Message = "订单编号不能为空";
                return result;
            }
            if (request.PayMethod == Enum.Parking.ParkingReservationPayMethod.none)
            {
                result.Code = 0;
                result.Message = "支付方式不存在";
                return result;
            }

            #endregion
            //用户信息
            var mallcardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcardRes.Code != 1)
            {
                result.Code = mallcardRes.Code;
                result.Message = mallcardRes.Message;
                return result;
            }
            var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
            {
                MallID = request.MallID,
                UID = request.UID,
            });
            if (userRes.Code != 1)
            {
                result.Code = userRes.Code;
                result.Message = userRes.Message;
                return result;
            }

            //订单信息
            var order = await parkingReservationOrderRepo.GetAsync(o => o.MallID == request.MallID && o.UID == request.UID && o.OrderNo == request.OrderNo);
            if (order == null)
            {
                result.Code = 0;
                result.Message = "未找到此订单";
                return result;
            }

            if (order.Status == ParkingReservationOrderStatus.RenewWaitPay)
            {
                result.Code = 8;
                result.Message = ParkingReservationOrderStatus.RenewWaitPay.GetDesc();
                return result;
            }

            if (!order.ReservationTime.HasValue || order.ReservationTime.Value <= DateTime.Now)
            {
                result.Code = 0;
                result.Message = "订单已逾期";
                return result;
            }

            //是否已延长
            if (order.IsRenew == true)
            {
                result.Code = 0;
                result.Message = "只能延长一次";
                return result;
            }
            if (order.Status == ParkingReservationOrderStatus.Enter)
            {
                result.Code = 0;
                result.Message = "车辆已入场，无法延长预约";
                return result;
            }

            if (order.Status != ParkingReservationOrderStatus.Reservation)
            {
                result.Code = 0;
                result.Message = "订单信息有误";
                return result;
            }

            var parkingArea = await GetParkingAreaAsync(request.MallID, id: order.AreaID);
            if (parkingArea == null)
            {
                result.Code = 0;
                result.Message = "停车场信息有误，延长失败";
                return result;
            }

            var reservationTimeConfig = parkingArea.RenewConfig;
            //加入延长时间
            order.RenewMinute = reservationTimeConfig.Minute;
            //if (reservationTimeConfig == null || reservationTimeConfig.Minute != request.Minute)
            //{
            //    result.Code = 0;
            //    result.Message = "延长时长有误";
            //    return result;
            //}


            //延长流程

            // 生成延长订单号
            if (string.IsNullOrEmpty(order.RenewOrderNo))
            {
                order.RenewOrderNo = order.OrderNo + "-r";
            }
            else
            {
                var renewOrderNo = order.RenewOrderNo;
                // 生成延长订单号
                var _index = 1;
                if (renewOrderNo.Split('-').Length == 3)
                {
                    renewOrderNo = renewOrderNo.Substring(0, renewOrderNo.Length - 2);
                    _index = int.Parse(renewOrderNo.Substring(renewOrderNo.LastIndexOf("-") + 1));
                    _index++;
                }
                renewOrderNo = $"{order.OrderNo}-{_index}-r";
                order.RenewOrderNo = renewOrderNo;
            }

            order.RenewPayMethod = request.PayMethod;
            if (request.PayMethod == Enum.Parking.ParkingReservationPayMethod.Amount)
            {
                order.RenewAmount = reservationTimeConfig.Amount;
            }
            else
            {
                order.RenewBonus = reservationTimeConfig.Bonus;
            }

            var logs = order.Logs;
            logs.Add(new ParkingReservationOrderLog
            {
                Operation = "业务系统 ---> 用户延长预约",
                UpdateTime = DateTime.Now,
                Updator = userRes.Data.UserName,
                UpdatorID = request.UID
            });
            if (request.PayMethod == Enum.Parking.ParkingReservationPayMethod.Amount)
            {
                var payOrder = new PayOrderRequest
                {
                    OrderNo = order.RenewOrderNo,
                    Amount = (decimal)order.RenewAmount,
                    MallId = request.MallID,
                    OrderDes = $"车位预约延长-{parkingArea.Name}",
                    UserId = request.UID,
                    ExpireMintues = 5,//订单过期时间
                    PayTarget = 13,
                    ReturnUrl = request.CallbackUrl + order.OrderNo,
                    CreateTime = DateTime.Now,
                };
                var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                if (createPayOrder.Code != 1)
                {
                    // 创建支付中心支付单
                    logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = $"业务系统 ---> 创建支付中心预约延长支付单失败，{createPayOrder.Message},订单状态不变",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                }
                else
                {
                    logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = "业务系统 ---> 创建支付订单成功，订单状态变更为:延长预约待支付",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                    order.RenewPayOrderID = createPayOrder.Data.PayOrderId;
                    order.RenewPayStatus = Mall.Enum.PayOrderStatus.WaitPay;
                    order.Status = Enum.Parking.ParkingReservationOrderStatus.RenewWaitPay;
                    order.RenewCreateTime = DateTime.Now;
                    //order.IsRenew = true;

                    result.Data = new ParkingReservationRenewModel()
                    {
                        PayOrderID = order.RenewPayOrderID
                    };
                }
            }
            else
            {
                //积分支付
                var bonusRes = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID,
                    RefID = order.RenewOrderNo,
                    BonusAction = ClientUser.Enum.BonusAction.BookParkingExtend,
                    TradeSerialNo = order.RenewOrderNo,
                    Bonus = -reservationTimeConfig.Bonus,
                    Reason = "车位预约延长" + parkingArea.Name,
                    BonusTime = DateTime.Now,
                });
                if (bonusRes.Code != 1)
                {
                    logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = $"业务系统 ---> 积分支付失败，{bonusRes.Message},订单状态不变",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                    result.Code = bonusRes.Code;
                    result.Message = bonusRes.Message;
                }
                else
                {
                    logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = "业务系统 ---> 积分支付成功，订单状态变更为:已延长",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                    order.RenewPayStatus = Mall.Enum.PayOrderStatus.Payed;
                    order.RenewPayTime = DateTime.Now;
                    order.Status = Enum.Parking.ParkingReservationOrderStatus.Renew;
                    order.RenewCreateTime = DateTime.Now;
                    order.IsRenew = true;
                    //预约时间增加
                    order.ReservationTime = order.ReservationTime.Value.AddMinutes(order.RenewMinute);

                    //通知车场
                    await NotifyParking(request.MallID, order.OrderNo, ParkingReservationNotifyType.Renew, order: order, parkingArea: parkingArea);

                    //发送消息
                    await ParkingReservationSendMessage(order, 2);
                }
            }

            await parkingReservationOrderRepo.FindOneAndUpdateAsync(ParkingReservationOrderRepo.Filter.Where(e => e.ID == order.ID), ParkingReservationOrderRepo.Update
                .Set(e => e.Status, order.Status)
                .Set(e => e.RenewOrderNo, order.RenewOrderNo)
                .Set(e => e.Logs, order.Logs)
                .Set(e => e.RenewMinute, order.RenewMinute)
                .Set(e => e.RenewAmount, order.RenewAmount)
                .Set(e => e.RenewBonus, order.RenewBonus)
                .Set(e => e.RenewPayMethod, order.RenewPayMethod)
                .Set(e => e.RenewPayOrderID, order.RenewPayOrderID)
                .Set(e => e.RenewPayStatus, order.RenewPayStatus)
                .Set(e => e.RenewPayType, order.RenewPayType)
                .Set(e => e.RenewPayTime, order.RenewPayTime)
                .Set(e => e.RenewCreateTime, order.RenewCreateTime)
                .Set(e => e.ReservationTime, order.ReservationTime)
                .Set(e => e.IsRenew, order.IsRenew)
                .Set(e => e.UpdateTime, DateTime.Now));

            return result;

        }

        /// <summary>
        /// 取消预约
        /// </summary>
        /// <returns></returns>
        public async Task<ParkingReservationCancelResponse> ParkingReservationCancel(ParkingReservationCancelRequest request)
        {
            var result = new ParkingReservationCancelResponse();
            #region 参数校验

            if (string.IsNullOrWhiteSpace(request.OrderNo))
            {
                result.Code = 0;
                result.Message = "订单编号不能为空";
                return result;
            }

            #endregion
            //用户信息
            var mallcardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcardRes.Code != 1)
            {
                result.Code = mallcardRes.Code;
                result.Message = mallcardRes.Message;
                return result;
            }
            var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
            {
                MallID = request.MallID,
                UID = request.UID,
            });
            if (userRes.Code != 1)
            {
                result.Code = userRes.Code;
                result.Message = userRes.Message;
                return result;
            }

            //订单信息
            var order = await parkingReservationOrderRepo.GetAsync(o => o.MallID == request.MallID && o.UID == request.UID && o.OrderNo == request.OrderNo);
            if (order == null)
            {
                result.Code = 0;
                result.Message = "未找到此订单";
                return result;
            }
            if (order.Status == ParkingReservationOrderStatus.Enter)
            {
                result.Code = 0;
                result.Message = "车辆已入场，无法取消预约";
                return result;
            }
            if (order.Status != ParkingReservationOrderStatus.WaitPay && order.Status != ParkingReservationOrderStatus.Reservation && order.Status != ParkingReservationOrderStatus.Renew)
            {
                result.Code = 0;
                result.Message = "订单信息有误";
                return result;
            }

            if (order.ReservationTime.Value.AddMinutes(-order.ReservationTimeLimitNear) < DateTime.Now)
            {
                result.Code = 2;
                result.Message = "超过可取消预约时间";
                return result;
            }

            if (!order.ReservationTime.HasValue || order.ReservationTime.Value <= DateTime.Now)
            {
                result.Code = 0;
                result.Message = "订单已逾期";
                return result;
            }

            var parkingArea = await GetParkingAreaAsync(request.MallID, id: order.AreaID);
            if (parkingArea == null)
            {
                result.Code = 0;
                result.Message = "停车场信息有误，取消失败";
                return result;
            }
            order.IsCancel = true;
            order.Logs.Add(new ParkingReservationOrderLog
            {
                Operation = "用户 ---> 取消订单",
                UpdateTime = DateTime.Now,
                Updator = userRes.Data.UserName,
                UpdatorID = request.UID
            });
            var filter = ParkingReservationOrderRepo.Filter.Where(e => e.OrderNo == order.OrderNo && e.MallID == order.MallID && e.UID == request.UID);
            //是否延长
            if (order.IsRenew)
            {
                //延长退款
                var _refundOrderNo = "PR_refund_" + order.OrderNo + "-r";
                order.RenewRefundOrderNo = _refundOrderNo;
                //金额
                if (order.RenewPayMethod == ParkingReservationPayMethod.Amount)
                {
                    var _refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                    {
                        Amount = (decimal)order.RenewAmount,
                        OperatorName = userRes.Data.UserName,
                        OperatorUserId = mallcardRes.Data.UID,
                        OrderNo = order.RenewPayOrderID,
                        RefundDes = "取消订单",
                        RefundNo = _refundOrderNo
                    });
                    if (_refundRes.Code == 1)
                    {
                        order.Status = ParkingReservationOrderStatus.Refunding;
                        order.RenewPayStatus = Mall.Enum.PayOrderStatus.Refunding;
                        order.UpdateTime = DateTime.Now;
                        order.Logs.Add(new ParkingReservationOrderLog()
                        {
                            Operation = "业务系统 ---> 用户创建预约延长退款单成功",
                            UpdateTime = DateTime.Now,
                            Updator = userRes.Data.UserName,
                            UpdatorID = mallcardRes.Data.UID
                        });
                        await parkingReservationOrderRepo.UpdateOneAsync(filter, order);
                        result.Code = 1;
                        result.Message = "预约延长退款单创建成功";
                    }
                    else
                    {
                        order.Logs.Add(new ParkingReservationOrderLog()
                        {
                            Operation = $"业务系统--->用户创建预约延长退款单失败,{_refundRes.Message}",
                            UpdateTime = DateTime.Now,
                            Updator = userRes.Data.UserName,
                            UpdatorID = mallcardRes.Data.UID
                        });
                        await parkingReservationOrderRepo.UpdateOneAsync(filter, order);
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "预约延长退款单创建失败-" + _refundRes.Message;
                        return result;
                    }
                }
                else
                {
                    //积分
                    var bonusRes = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        RefID = order.RenewRefundOrderNo,
                        BonusAction = ClientUser.Enum.BonusAction.BookParkingExtend_Return,
                        TradeSerialNo = order.RenewRefundOrderNo,
                        Bonus = order.RenewBonus,
                        Reason = "车位预约延长取消-" + parkingArea.Name,
                        BonusTime = DateTime.Now,
                    });
                    if (bonusRes.Code != 1)
                    {
                        order.Logs.Add(new ParkingReservationOrderLog
                        {
                            Operation = $"业务系统 ---> 预约延长退积分失败，{bonusRes.Message}",
                            UpdateTime = DateTime.Now,
                            Updator = userRes.Data.UserName,
                            UpdatorID = request.UID
                        });
                    }
                    else
                    {
                        order.Logs.Add(new ParkingReservationOrderLog
                        {
                            Operation = "业务系统 ---> 预约延长退积分成功",
                            UpdateTime = DateTime.Now,
                            Updator = userRes.Data.UserName,
                            UpdatorID = request.UID
                        });
                        order.RenewPayStatus = Mall.Enum.PayOrderStatus.RefundSuccess;
                    }
                }
            }

            //普通退款
            var refundOrderNo = "PR_refund_" + order.OrderNo;
            order.RefundOrderNo = refundOrderNo;
            if (order.PayMethod == ParkingReservationPayMethod.Amount && order.Status != ParkingReservationOrderStatus.WaitPay)
            {
                var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                {
                    Amount = (decimal)order.Amount,
                    OperatorName = userRes.Data.UserName,
                    OperatorUserId = mallcardRes.Data.UID,
                    OrderNo = order.PayOrderID,
                    RefundDes = "取消订单",
                    RefundNo = refundOrderNo
                });
                if (refundRes.Code == 1)
                {
                    order.Status = ParkingReservationOrderStatus.Refunding;
                    order.PayStatus = Mall.Enum.PayOrderStatus.Refunding;
                    order.UpdateTime = DateTime.Now;
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = "业务系统 ---> 用户创建退款单成功",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = mallcardRes.Data.UID
                    });
                    await parkingReservationOrderRepo.UpdateOneAsync(filter, order);
                    result.Code = 1;
                    result.Message = "退款单创建成功";
                }
                else
                {
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = $"业务系统--->用户创建退款单失败,{refundRes.Message}",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = mallcardRes.Data.UID
                    });
                    await parkingReservationOrderRepo.UpdateOneAsync(filter, order);
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "退款单创建失败-" + refundRes.Message;
                    return result;
                }
            }
            if (order.PayMethod == ParkingReservationPayMethod.Bonus)
            {
                //积分
                var bonusRes = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID,
                    RefID = order.RefundOrderNo,
                    TradeSerialNo = order.RefundOrderNo,
                    BonusAction = ClientUser.Enum.BonusAction.BookParking_Return,
                    Bonus = order.Bonus,
                    Reason = "车位预约取消-" + parkingArea.Name,
                    BonusTime = DateTime.Now,
                });
                if (bonusRes.Code != 1)
                {
                    result.Code = bonusRes.Code;
                    result.Message = bonusRes.Message;
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = $"业务系统 ---> 预约退积分失败，{bonusRes.Message}",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                }
                else
                {
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = "业务系统 ---> 预约退积分成功",
                        UpdateTime = DateTime.Now,
                        Updator = userRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                    order.RenewPayStatus = Mall.Enum.PayOrderStatus.RefundSuccess;
                    order.Status = ParkingReservationOrderStatus.Canceled;
                }
            }
            if (order.Status == ParkingReservationOrderStatus.Canceled)
            {
                await ChangeInventory(order.MallID, order.AreaID, order.UID, 1, parkingArea.IsTrdInventory);

                //通知车场
                await NotifyParking(request.MallID, order.OrderNo, ParkingReservationNotifyType.Cancel, order: order, parkingArea: parkingArea);

            }

            //待支付订单取消
            if (order.Status == ParkingReservationOrderStatus.WaitPay)
            {
                order.Status = ParkingReservationOrderStatus.Canceled;
                await ChangeInventory(order.MallID, order.AreaID, order.UID, 1, parkingArea.IsTrdInventory);
            }
            await parkingReservationOrderRepo.UpdateOneAsync(filter, order);

            if (order.Status == ParkingReservationOrderStatus.Canceled)
            {
                //推送到BI
                await SendOrderToBIAsync(order);
            }
            return result;
        }

        /// <summary>
        /// 取消延长
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ParkingReservationRenewResponse> ParkingReservationCancelRenew(ParkingReservationRenewRequest request)
        {
            var result = new ParkingReservationRenewResponse();
            #region 参数校验

            if (string.IsNullOrWhiteSpace(request.OrderNo))
            {
                result.Code = 0;
                result.Message = "订单编号不能为空";
                return result;
            }
            if (request.PayMethod == Enum.Parking.ParkingReservationPayMethod.none)
            {
                result.Code = 0;
                result.Message = "支付方式不存在";
                return result;
            }

            #endregion
            //用户信息
            var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
            {
                MallID = request.MallID,
                UID = request.UID,
            });
            if (userRes.Code != 1)
            {
                result.Code = userRes.Code;
                result.Message = userRes.Message;
                return result;
            }

            //订单信息
            var order = await parkingReservationOrderRepo.GetAsync(o => o.MallID == request.MallID && o.UID == request.UID && o.OrderNo == request.OrderNo);
            if (order == null)
            {
                result.Code = 0;
                result.Message = "未找到此订单";
                return result;
            }
            if (order.Status != ParkingReservationOrderStatus.RenewWaitPay)
            {
                result.Code = 0;
                result.Message = "订单信息有误";
                return result;
            }
            if (!order.ReservationTime.HasValue || order.ReservationTime.Value <= DateTime.Now)
            {
                result.Code = 0;
                result.Message = "订单已逾期";
                return result;
            }
            //是否已延长
            if (order.IsRenew == false)
            {
                result.Code = 0;
                result.Message = "订单未延长";
                return result;
            }

            var parkingArea = await GetParkingAreaAsync(request.MallID, id: order.AreaID);
            if (parkingArea == null)
            {
                result.Code = 0;
                result.Message = "停车场信息有误，取消失败";
                return result;
            }

            //if (!string.IsNullOrEmpty(order.RenewOrderNo))
            //{
            //    var renewOrderNo = order.RenewOrderNo;
            //    // 生成延长订单号
            //    var _index = 1;
            //    if (renewOrderNo.Split('-').Length == 3)
            //    {
            //        renewOrderNo = renewOrderNo.Substring(0, renewOrderNo.Length - 2);
            //        _index = int.Parse(renewOrderNo.Substring(renewOrderNo.LastIndexOf("-") + 1));
            //        _index++;
            //    }
            //    renewOrderNo = $"{order.OrderNo}-r-{_index}";
            //    order.RenewOrderNo = renewOrderNo;
            //}
            //else
            //{
            //    order.RenewOrderNo = order.RenewOrderNo + "-r";
            //}
            order.Status = ParkingReservationOrderStatus.Reservation;
            order.Logs.Add(new ParkingReservationOrderLog()
            {
                Operation = "用户操作 ---> 放弃延长",
                UpdateTime = DateTime.Now,
                Updator = userRes.Data.UserName,
                UpdatorID = request.UID,
            });
            await parkingReservationOrderRepo.FindOneAndUpdateAsync(ParkingReservationOrderRepo.Filter.Where(e => e.ID == order.ID), ParkingReservationOrderRepo.Update
                .Set(e => e.Status, order.Status)
                .Set(e => e.RenewOrderNo, order.RenewOrderNo)
                .Set(e => e.Logs, order.Logs)
                .Set(e => e.UpdateTime, DateTime.Now));

            return result;
        }

        #region 回调接口
        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayBookOrderNotify(AppPayNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            ParkingReservationOrder order;
            if (notify.OrderNo.EndsWith("-r"))
            {
                order = await parkingReservationOrderRepo.GetAsync(e => e.RenewOrderNo == notify.OrderNo && e.RenewPayOrderID == notify.PayOrderId);
                string desc = string.Empty;
                if (order == null)
                {
                    desc = $"支付中心 ---> 延长订单号:{notify.OrderNo},延长支付单号:{notify.PayOrderId}的延长预约待支付订单未找到";
                    result.Code = 0;
                    result.Message = desc;
                    return result;
                }

                if (order.Status != ParkingReservationOrderStatus.RenewWaitPay)
                {
                    desc = $"支付中心 ---> 订单状态不为延长预约待支付";
                    result.Code = 0;
                    result.Message = desc;
                    return result;
                }

                if ((decimal)order.RenewAmount != notify.Amount)
                {
                    desc = $"支付中心 ---> 支付完成,但订单支付金额{notify.Amount}不等于订单金额{order.RenewAmount}";
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = desc,
                        UpdateTime = DateTime.Now,
                        Updator = "支付回调"
                    });
                    order.PayStatus = Mall.Enum.PayOrderStatus.Payed;
                    await parkingReservationOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.Logs, order.Logs));
                    result.Code = 0;
                    result.Message = desc;
                    return result;
                }

                order.Logs.Add(new ParkingReservationOrderLog
                {
                    Operation = "支付中心 ---> 支付完成,订单状态变更内容变更为:已延长",
                    UpdateTime = DateTime.Now,
                    Updator = "支付回调"
                });
                order.RenewPayStatus = Mall.Enum.PayOrderStatus.Payed;
                order.RenewPayType = (Mc.Mall.Enum.PayType)notify.PayChannel;
                order.RenewPayTime = notify.PaymentTime;
                order.Status = ParkingReservationOrderStatus.Renew;
                order.IsRenew = true;
                //预约时间增加
                order.ReservationTime = order.ReservationTime.Value.AddMinutes(order.RenewMinute);

                //通知车场
                await NotifyParking(order.MallID, order.OrderNo, ParkingReservationNotifyType.Renew, order: order);

                await parkingReservationOrderRepo.FindOneAndUpdateAsync(ParkingReservationOrderRepo.Filter.Where(e => e.ID == order.ID), ParkingReservationOrderRepo.Update
                    .Set(e => e.RenewPaymentPlatformTradeNo, notify.TransactionId)
                    .Set(e => e.ReservationTime, order.ReservationTime)
                    .Set(e => e.Status, order.Status)
                    .Set(e => e.IsRenew, order.IsRenew)
                    .Set(e => e.Logs, order.Logs)
                    .Set(e => e.RenewPayStatus, order.RenewPayStatus)
                    .Set(e => e.RenewPayType, order.RenewPayType)
                    .Set(e => e.RenewPayTime, order.RenewPayTime)
                    .Set(e => e.UpdateTime, DateTime.Now));
                result.Code = 1;

                //发送消息
                await ParkingReservationSendMessage(order, 2);
            }
            else
            {
                order = await parkingReservationOrderRepo.GetAsync(e => e.OrderNo == notify.OrderNo && e.PayOrderID == notify.PayOrderId);
                string desc = string.Empty;
                if (order == null)
                {
                    desc = $"支付中心 ---> 订单号:{notify.OrderNo},支付单号:{notify.PayOrderId}的待支付订单未找到";
                    result.Code = 0;
                    result.Message = desc;
                    return result;
                }

                if (order.Status != ParkingReservationOrderStatus.WaitPay)
                {
                    desc = $"支付中心 ---> 订单状态不为待支付";
                    result.Code = 0;
                    result.Message = desc;
                    return result;
                }

                if ((decimal)order.Amount != notify.Amount)
                {
                    desc = $"支付中心 ---> 支付完成,但订单支付金额{notify.Amount}不等于订单金额{order.Amount}";
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = desc,
                        UpdateTime = DateTime.Now,
                        Updator = "支付回调"
                    });
                    order.PayStatus = Mall.Enum.PayOrderStatus.Payed;
                    await parkingReservationOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.Logs, order.Logs));
                    result.Code = 0;
                    result.Message = desc;
                    return result;
                }

                order.Logs.Add(new ParkingReservationOrderLog
                {
                    Operation = "支付中心 ---> 支付完成,订单状态变更内容变更为:已预约",
                    UpdateTime = DateTime.Now,
                    Updator = "支付回调"
                });
                order.Status = ParkingReservationOrderStatus.Reservation;
                order.IsReservation = true;
                order.PayStatus = Mall.Enum.PayOrderStatus.Payed;
                order.PayType = (Mc.Mall.Enum.PayType)notify.PayChannel;
                order.PayTime = notify.PaymentTime;
                order.ParkingStatus = "未入场";
                //switch (notify.PayChannel)
                //{
                //    case 1:
                //        order.PayType = "微信";
                //        break;
                //    case 2:
                //        order.PayType = "支付宝";
                //        break;
                //    case 3:
                //        order.PayType = "微信";
                //        break;
                //    case 4:
                //        order.PayType = "支付宝";
                //        break;
                //}

                //通知车场
                var notifyRes = await NotifyParking(order.MallID, order.OrderNo, ParkingReservationNotifyType.Success, order: order);

                //通知失败，取消订单
                if (!notifyRes.Success)
                {
                    //order.Status = ParkingReservationOrderStatus.CanceledMP;
                    //异步取消订单
                    var _ = Task.Run(async () =>
                    {
                        await ParkingReservationCreateOrderErrorSystemCancel(order);
                    });
                    result.Code = 1;
                    return result;
                }

                var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
                {
                    MallID = order.MallID,
                    UID = order.UID,
                });
                if (userRes.Code != 1)
                {
                    result.Code = userRes.Code;
                    result.Message = userRes.Message;
                    return result;
                }
                //通知用户
                await ParkingReservationSendMessage(order, 0);

                await parkingReservationOrderRepo.FindOneAndUpdateAsync(ParkingReservationOrderRepo.Filter.Where(e => e.ID == order.ID), ParkingReservationOrderRepo.Update
                    .Set(e => e.PaymentPlatformTradeNo, notify.TransactionId)
                    .Set(e => e.Status, order.Status)
                    .Set(e => e.IsReservation, order.IsReservation)
                    .Set(e => e.ParkingStatus, order.ParkingStatus)
                    .Set(e => e.Logs, order.Logs)
                    .Set(e => e.PayTime, order.PayTime)
                    .Set(e => e.PayType, order.PayType)
                    .Set(e => e.UpdateTime, DateTime.Now));
                result.Code = 1;

            }
            //var DeliveryDeadline = 2;
            //var config = await parkingReservationOrderRepo.GetAsync(e => e.MallID == order.MallID);
            //if (config != null)
            //{
            //    DeliveryDeadline = config.DeliveryDeadline;
            //}
            return result;

        }

        /// <summary>
        /// 退款 回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallBackNotify(AppRefundNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            if (string.IsNullOrEmpty(notify.RefundNo))
            {
                result.Code = 0;// CodeEnum.Fail.GetValue();
                result.Message = "无效的参数";
                return result;
            }

            //var order = await parkingReservationOrderRepo.GetAsync(ParkingReservationOrderRepo.Filter.Where(e => e.RenewRefundOrderNo == notify.RefundNo));
            //var parkArea = await GetParkingAreaAsync(order.MallID, id: order.AreaID);
            var desc = string.Empty;
            if (notify.RefundNo.EndsWith("-r"))
            {
                var order = await parkingReservationOrderRepo.GetAsync(ParkingReservationOrderRepo.Filter.Where(e => e.RenewRefundOrderNo == notify.RefundNo));
                var parkArea = await GetParkingAreaAsync(order.MallID, id: order.AreaID);
                //延长订单退款
                if (order == null)
                {
                    desc = string.Format("退款单号为:{0}的预约延长退款订单未找到", notify.RefundNo);
                    result.Code = 0;// CodeEnum.Fail.GetValue();
                    result.Message = desc;
                    return result;
                }
                if (notify.Success)
                {
                    order.RenewPayStatus = Mall.Enum.PayOrderStatus.RefundSuccess;
                    if (order.Status != ParkingReservationOrderStatus.Refunding)
                    {
                        result.Message = "订单状态不是退款中";
                        result.Code = 0;
                        return result;
                    }
                    //如果预约订单已完成退款，则关闭订单
                    if (order.PayStatus == Mall.Enum.PayOrderStatus.RefundSuccess)
                    {
                        if (string.IsNullOrWhiteSpace(order.MPOperationMessage))
                        {
                            if (order.IsCancel)
                            {
                                order.Status = ParkingReservationOrderStatus.Canceled;
                            }
                            else
                            {
                                order.Status = ParkingReservationOrderStatus.Close;
                            }
                        }
                        else
                        {
                            order.Status = ParkingReservationOrderStatus.CanceledMP;
                        }
                    }
                    order.UpdateTime = DateTime.Now;
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = "支付中心 ---> 预约延长订单退款完成,收到支付中心退款结果通知，退款结果：成功",
                        UpdateTime = DateTime.Now,
                        Updator = "退款回调",
                    });

                    await parkingReservationOrderRepo.UpdateOneAsync(e => e.RenewRefundOrderNo == notify.RefundNo, e => e
                    .Set(o => o.Status, order.Status)
                    .Set(o => o.UpdateTime, order.UpdateTime)
                    .Set(o => o.RenewPayStatus, order.RenewPayStatus)
                    .Set(o => o.Logs, order.Logs)
                    );
                    //已关闭或已取消订单，返还库存
                    if (order.Status == ParkingReservationOrderStatus.Close || order.Status == ParkingReservationOrderStatus.Canceled || order.Status == ParkingReservationOrderStatus.CanceledMP)
                    {
                        await ChangeInventory(order.MallID, order.AreaID, order.UID, 1, parkArea.IsTrdInventory);
                    }

                    if (order.Status == ParkingReservationOrderStatus.Canceled || order.Status == ParkingReservationOrderStatus.CanceledMP)
                    {
                        //推送到BI
                        await SendOrderToBIAsync(order);
                    }

                }
                else
                {
                    order.RenewPayStatus = Mall.Enum.PayOrderStatus.RefundFail;
                    var fail_body = Newtonsoft.Json.JsonConvert.SerializeObject(notify);
                    desc = string.Format("退款失败,支付中心退款报文：{0}", fail_body);
                    order.Status = ParkingReservationOrderStatus.RefundFailed;
                    order.UpdateTime = DateTime.Now;
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = $"支付中心 ---> {desc}",
                        UpdateTime = DateTime.Now,
                        Updator = "退款回调",
                    });
                    await parkingReservationOrderRepo.UpdateOneAsync(e => e.RefundOrderNo == notify.RefundNo, e => e
                    .Set(o => o.Status, order.Status)
                    .Set(o => o.UpdateTime, order.UpdateTime)
                    .Set(o => o.RenewPayStatus, order.RenewPayStatus)
                    .Set(o => o.Logs, order.Logs)
                    );
                }
            }
            else
            {
                var order = await parkingReservationOrderRepo.GetAsync(ParkingReservationOrderRepo.Filter.Where(e => e.RefundOrderNo == notify.RefundNo));
                var parkArea = await GetParkingAreaAsync(order.MallID, id: order.AreaID);
                //预约订单退款
                if (order == null)
                {
                    desc = string.Format("退款单号为:{0}的预约退款订单未找到", notify.RefundNo);
                    result.Code = 0;// CodeEnum.Fail.GetValue();
                    result.Message = desc;
                    return result;
                }
                if (notify.Success)
                {
                    if (order.Status != ParkingReservationOrderStatus.Refunding)
                    {
                        result.Message = "订单状态不是退款中";
                        result.Code = 0;
                        return result;
                    }
                    //如果预约延长订单已完成退款，则关闭订单
                    if (order.IsRenew == false || order.RenewPayStatus == Mall.Enum.PayOrderStatus.RefundSuccess)
                    {
                        if (string.IsNullOrWhiteSpace(order.MPOperationMessage))
                        {
                            if (order.IsCancel)
                            {
                                order.Status = ParkingReservationOrderStatus.Canceled;
                            }
                            else
                            {
                                order.Status = ParkingReservationOrderStatus.Close;
                            }
                        }
                        else
                        {
                            order.Status = ParkingReservationOrderStatus.CanceledMP;
                        }
                    }
                    order.UpdateTime = DateTime.Now;
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = "支付中心 ---> 预约订单退款完成,收到支付中心退款结果通知，退款结果：成功",
                        UpdateTime = DateTime.Now,
                        Updator = "退款回调",
                    });

                    if (order.Status == ParkingReservationOrderStatus.Close || order.Status == ParkingReservationOrderStatus.Canceled || order.Status == ParkingReservationOrderStatus.CanceledMP)
                    {
                        await ChangeInventory(order.MallID, order.AreaID, order.UID, 1, parkArea.IsTrdInventory);
                        //通知车场
                        await NotifyParking(order.MallID, order.OrderNo, ParkingReservationNotifyType.Cancel, order: order, parkingArea: parkArea);
                    }
                    await parkingReservationOrderRepo.UpdateOneAsync(e => e.RefundOrderNo == notify.RefundNo, e => e
                    .Set(o => o.Status, order.Status)
                    .Set(o => o.UpdateTime, order.UpdateTime)
                    .Set(o => o.PayStatus, order.PayStatus)
                    .Set(o => o.Logs, order.Logs)
                    );

                    if (order.Status == ParkingReservationOrderStatus.Canceled || order.Status == ParkingReservationOrderStatus.CanceledMP)
                    {
                        //推送到BI
                        await SendOrderToBIAsync(order);
                    }
                }
                else
                {
                    var fail_body = Newtonsoft.Json.JsonConvert.SerializeObject(notify);
                    desc = string.Format("退款失败,支付中心退款报文：{0}", fail_body);
                    order.Status = ParkingReservationOrderStatus.RefundFailed;
                    order.PayStatus = Mall.Enum.PayOrderStatus.RefundFail;
                    order.UpdateTime = DateTime.Now;
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = $"支付中心 ---> {desc}",
                        UpdateTime = DateTime.Now,
                        Updator = "退款回调",
                    });
                    await parkingReservationOrderRepo.UpdateOneAsync(e => e.RefundOrderNo == notify.RefundNo, e => e
                    .Set(o => o.Status, order.Status)
                    .Set(o => o.UpdateTime, order.UpdateTime)
                    .Set(o => o.PayStatus, order.PayStatus)
                    .Set(o => o.Logs, order.Logs)
                    );
                }
            }
            result.Code = 1;
            return result;
        }

        #endregion

        #region 消息推送

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="order"></param>
        /// <param name="type">0预约成功，1预约即将到期10分钟提醒,2预约延长,3进场,4离场,5过期</param>
        /// <returns></returns>
        private async Task ParkingReservationSendMessage(ParkingReservationOrder order, int type)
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
        #endregion

        /// <summary>
        /// 更新库存
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="parkAreaId"></param>
        /// <param name="uid"></param>
        /// <param name="num">正为增加库存，负为减少库存</param>
        /// <param name="isTrdInventory"></param>
        /// <returns></returns>
        private async Task ChangeInventory(long mallid, long parkAreaId, long uid, int num, bool isTrdInventory)
        {
            //更新库存
            if (!isTrdInventory)
            {
                var parkArea = await parkingAreaRepo.IncInventory(parkAreaId, num);
                if (parkArea.Inventory < 0)
                {
                    //回滚库存
                    await parkingAreaRepo.IncInventory(parkAreaId, -num);
                    throw new ArgumentOutOfRangeException("Inventory", "库存不足");
                }
            }
            //更新预约数
            await parkingReservationStatisticsRepo.UpdateReservationCount(mallid, parkAreaId, uid, -num);
        }

        #endregion

        #region 推送到BI 
        /// <summary>
        /// 推送订单信息到BI
        /// </summary>
        /// <param name="parkingReservationOrder"></param>
        /// <param name="status">兼容性提供文本描述的订单状态</param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> SendOrderToBIAsync(ParkingReservationOrder parkingReservationOrder, string status = null)
        {
            if (parkingReservationOrder == null)
            {
                return new ResponseModel<string>() { Code = 0, Message = "无此订单" };
            }
            var appSetting = await MallExtentionConfigService.GetMallExtentionConfigMcOpen10AppSetting(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = parkingReservationOrder.MallID,
                ConfigKey = ExConfig_ParkingReservation_McOpen10App_ToBI,
            });
            if (appSetting.Item1)
            {
                var bievent = ConvertToBIEvent(parkingReservationOrder, status);
                var res = await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport(bievent, appSetting.Item2);
                return new ResponseModel<string>()
                {
                    Code = res.Code,
                    Data = res.Data == null ? "" : res.Data.TraceID,
                    Message = res.Message,
                };
            }
            else
            {
                return new ResponseModel<string>() { Code = 0, Message = "未配置此功能" };
            }
        }
        /// <summary>
        /// 推送订单信息到BI
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> SendOrderToBIAsync(long mallId, string orderNo)
        {
            var order = await parkingReservationOrderRepo.GetAsync(o => o.MallID == mallId && o.OrderNo == orderNo);
            return await SendOrderToBIAsync(order);
        }
        /// <summary>
        /// 推送订单信息到BI
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> SendOrderToBIAsync(long mallId, long orderId)
        {
            var order = await parkingReservationOrderRepo.GetAsync(o => o.MallID == mallId && o.ID == orderId);
            return await SendOrderToBIAsync(order);
        }

        /// <summary>
        /// 批量推送订单信息到BI
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<ResponseModel> SendOrdersToBIAsync(long mallId, DateTime startTime, DateTime endTime, IEnumerable<ParkingReservationOrderStatus> status)
        {
            int pageIndex = 1;
            int getSize = 0;
            int targetSize = 10;
            var appSetting = await MallExtentionConfigService.GetMallExtentionConfigMcOpen10AppSetting(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExConfig_ParkingReservation_McOpen10App_ToBI,
            });
            if (appSetting.Item1)
            {
                do
                {
                    var orders = await parkingReservationOrderRepo.TupleList(o => o.MallID == mallId && o.CreateTime >= startTime && o.CreateTime <= endTime && status.Contains(o.Status), pageIndex: pageIndex, pageSize: targetSize);
                    getSize = orders.Item1.Count;
                    pageIndex++;

                    //SendToBI
                    var list = orders.Item1.Select(o => ConvertToBIEvent(o)).ToList();
                    await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport<McOpenAPI.McOpenAPI10ContractModel.BIEvent909003>(list, appSetting.Item2);
                } while (getSize == targetSize);

                return new ResponseModel() { Code = 1 };
            }
            else
            {
                return new ResponseModel() { Code = 0, Message = "未配置此功能" };
            }
        }

        private McOpenAPI.McOpenAPI10ContractModel.BIEvent909003 ConvertToBIEvent(ParkingReservationOrder order, string status = null)
        {
            return new McOpenAPI.McOpenAPI10ContractModel.BIEvent909003()
            {
                time = order.CreateTime,
                park_plate_no = order.PlateNo,
                member_card_id = order.CardNo,
                mobile = order.Mobile,
                in_time = order.EnterTime,
                out_time = order.LeaveTime,
                status = string.IsNullOrEmpty(status) ? order.Status.GetDesc() : status,
                unique_id = order.OrderNo,
            };
        }

        #endregion

        #region 定时任务处理
        private string updator = "定制站点服务";
        private long updatorID = 0;

        /// <summary>
        /// 定时任务 - 订单
        /// </summary>
        /// <returns></returns>
        public async Task OrderJob()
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
                    //推送到BI
                    await SendOrderToBIAsync(order);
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
                            order.Status = ParkingReservationOrderStatus.TimeOut;
                            order.Log("业务系统", "预约时间内车辆未入场，订单状态变更为:已超时", updatorID, updator);
                            //更新库存
                            await RevertInventory(parkArea, order);
                            //通知
                            var notify = await ParkingReservationNotEnterOrderNotify(new ClientApp.Service.ContractModel.Parking.ParkingReservationNotEnterOrderNotifyRequest()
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
                            //推送到BI
                            await SendOrderToBIAsync(order);

                            await ParkingReservationSendMessage(order, 5);

                        }
                        break;
                    case ParkingReservationOrderStatus.Renew:
                        if (order.ReservationTime < tagTime)
                        {
                            order.Status = ParkingReservationOrderStatus.TimeOut;
                            order.Log("业务系统", "预约时间内车辆未入场，订单状态变更为:已超时", updatorID, updator);
                            //更新库存
                            await RevertInventory(parkArea, order);
                            //通知
                            var notify = await ParkingReservationNotEnterOrderNotify(new ClientApp.Service.ContractModel.Parking.ParkingReservationNotEnterOrderNotifyRequest()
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
                            //推送到BI
                            await SendOrderToBIAsync(order);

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

                //推送到BI
                await SendOrderToBIAsync(order);
            }
        }

        /// <summary>
        /// 预约流程异常，取消订单
        /// </summary>
        /// <param name="parkingArea"></param>
        /// <param name="order"></param>
        /// <param name="userRes"></param>
        /// <param name="mallcardRes"></param>
        /// <returns></returns>
        private async Task ParkingReservationCreateOrderErrorSystemCancel(ParkingReservationOrder order, ParkingArea parkingArea = null, ClientUser.Service.ContractModel.UserGetResponse userRes = null, ClientUser.Service.ContractModel.MallCardGetResponse mallcardRes = null)
        {
            order.IsCancel = true;
            order.MPOperationMessage = "车位预约异常，系统已取消订单";
            if (parkingArea is null)
            {
                parkingArea = await GetParkingAreaAsync(order.MallID, order.AreaID);
            }
            if (mallcardRes is null)
            {
                mallcardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = order.MallID,
                    UserID = order.UID,
                });
                if (mallcardRes.Code != 1)
                {
                    return;
                }
            }
            if (userRes is null)
            {
                userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
                {
                    MallID = order.MallID,
                    UID = order.UID,
                });
                if (userRes.Code != 1)
                {
                    return;
                }
            }
            order.Logs.Add(new ParkingReservationOrderLog()
            {
                Operation = $"业务系统 ---> 取消订单",
                UpdateTime = DateTime.Now,
                UpdatorID = updatorID,
                Updator = updator,
            });
            var filter = ParkingReservationOrderRepo.Filter.Where(e => e.OrderNo == order.OrderNo && e.MallID == order.MallID && e.UID == order.UID);
            //普通退款
            var refundOrderNo = "PR_refund_" + order.OrderNo;
            order.RefundOrderNo = refundOrderNo;
            if (order.PayMethod == ParkingReservationPayMethod.Amount && order.Status != ParkingReservationOrderStatus.WaitPay)
            {
                var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                {
                    Amount = (decimal)order.Amount,
                    OperatorName = userRes.Data.UserName,
                    OperatorUserId = mallcardRes.Data.UID,
                    OrderNo = order.PayOrderID,
                    RefundDes = "处理异常-取消订单",
                    RefundNo = refundOrderNo
                });
                if (refundRes.Code == 1)
                {
                    order.Status = ParkingReservationOrderStatus.Refunding;
                    order.PayStatus = Mall.Enum.PayOrderStatus.Refunding;
                    order.UpdateTime = DateTime.Now;
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = "业务系统 ---> 系统创建退款单成功",
                        UpdateTime = DateTime.Now,
                        UpdatorID = updatorID,
                        Updator = updator,
                    });
                    await parkingReservationOrderRepo.UpdateOneAsync(filter, order);
                    return;
                }
                else
                {
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = $"业务系统--->系统创建退款单失败,{refundRes.Message}",
                        UpdateTime = DateTime.Now,
                        UpdatorID = updatorID,
                        Updator = updator,
                    });
                    await parkingReservationOrderRepo.UpdateOneAsync(filter, order);
                    return;
                }
            }
            if (order.PayMethod == ParkingReservationPayMethod.Bonus)
            {
                //积分
                var bonusRes = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    MallID = order.MallID,
                    UserID = order.UID,
                    RefID = order.RefundOrderNo,
                    TradeSerialNo = order.RefundOrderNo,
                    BonusAction = ClientUser.Enum.BonusAction.BookParking_Return,
                    Bonus = order.Bonus,
                    Reason = "车位预约取消-" + parkingArea.Name,
                    BonusTime = DateTime.Now,
                });
                if (bonusRes.Code != 1)
                {
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = $"业务系统 ---> 预约退积分失败，{bonusRes.Message}",
                        UpdateTime = DateTime.Now,
                        UpdatorID = updatorID,
                        Updator = updator,
                    });
                }
                else
                {
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = "业务系统 ---> 预约退积分成功",
                        UpdateTime = DateTime.Now,
                        UpdatorID = updatorID,
                        Updator = updator,
                    });
                    order.RenewPayStatus = Mall.Enum.PayOrderStatus.RefundSuccess;
                    order.Status = ParkingReservationOrderStatus.CanceledMP;
                }
            }
            if (order.Status == ParkingReservationOrderStatus.CanceledMP)
            {
                await ChangeInventory(order.MallID, order.AreaID, order.UID, 1, parkingArea.IsTrdInventory);

                //通知车场
                await NotifyParking(order.MallID, order.OrderNo, ParkingReservationNotifyType.Cancel, order: order, parkingArea: parkingArea);

            }

            //待支付订单取消
            if (order.Status == ParkingReservationOrderStatus.WaitPay)
            {
                order.Status = ParkingReservationOrderStatus.CanceledMP;
                await ChangeInventory(order.MallID, order.AreaID, order.UID, 1, parkingArea.IsTrdInventory);
            }
            await parkingReservationOrderRepo.UpdateOneAsync(filter, order);
            //已取消
            if (order.Status == ParkingReservationOrderStatus.CanceledMP)
            {
                //推送到BI
                await SendOrderToBIAsync(order);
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

        private async Task RevertInventory(ParkingArea parkingArea, ParkingReservationOrder order)
        {
            await ChangeInventory(parkingArea.MallID, parkingArea.ID, order.UID, 1, parkingArea.IsTrdInventory);
        }

        #endregion

        #endregion

    }
}
