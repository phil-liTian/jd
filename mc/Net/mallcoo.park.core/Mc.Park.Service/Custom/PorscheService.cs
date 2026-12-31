using MallCoo.Framework.MongoDB;
using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum.Task;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Repository;
using Mc.Park.Service.Repository.dingzhi;
using Mc.Park.ThirdParty;
using Mc.Park.ThirdService.ContractModel;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class PorscheService : BasicParkService
    {
        PorschePlateRepo porschePlateRepo = RepositoryContainer.Resolve<PorschePlateRepo>();
        PorscheLockRepo porscheLockRepo = RepositoryContainer.Resolve<PorscheLockRepo>();
        PorscheOrderRepo porscheOrderRepo = RepositoryContainer.Resolve<PorscheOrderRepo>();
        PorscheBaseSetsRepo porscheBaseSetsRepo = RepositoryContainer.Resolve<PorscheBaseSetsRepo>();
        ParkThirdService parkThirdService = RepositoryContainer.Resolve<ParkThirdService>();
        PorscheOutNotifyTaskRepo porscheOutNotifyTaskRepo = RepositoryContainer.Resolve<PorscheOutNotifyTaskRepo>();
        PorscheDiscountUseRecordRepo porscheDiscountUseRecordRepo = RepositoryContainer.Resolve<PorscheDiscountUseRecordRepo>();
        PorscheEnterNotifyTaskRepo porscheEnterNotifyTaskRepo = RepositoryContainer.Resolve<PorscheEnterNotifyTaskRepo>();
        PorscheFeeSetsRepo porscheFeeSetsRepo = RepositoryContainer.Resolve<PorscheFeeSetsRepo>();

        /// <summary>
        /// 注册车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RegisterPlatesResponse> RegisterPlates(RegisterPlatesRequest request)
        {
            RegisterPlatesResponse result = new RegisterPlatesResponse();
            if (request == null)
            {
                result.Code = 503;
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                // 获取MC基础配置信息
                var baseInfo = await _GetMCBaseInfo(request.parkId);
                if (!baseInfo.Item1)
                {
                    result.Code = Mc.Park.Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Mc.Park.Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                long mallID = baseInfo.Item2.Item1;
                PorschePlate porschePlate = await porschePlateRepo.GetAsync(x => x.MallID == mallID && x.ParkId == request.parkId && x.PlateNumber == request.plateNumber && x.PlateState == PorschePlateState.Register); ;
                if (porschePlate == null)
                {
                    //创建服务单
                    PorscheOrder porscheOrder = new PorscheOrder();
                    porscheOrder.ParkId = request.parkId;
                    porscheOrder.MallID = mallID;
                    porscheOrder.MCPName = baseInfo.Item2.Item2.MCPName;
                    porscheOrder.MCPID = baseInfo.Item2.Item2.MCPID;
                    porscheOrder.PlateNumber = request.plateNumber;
                    porscheOrder.UserId = request.uid;
                    porscheOrder.OrderNo = await GenericPorscheOrderNo(mallID);
                    porscheOrder.ParkId = request.parkId;
                    await porscheOrderRepo.InsertAsync(porscheOrder);

                    //创建注册车牌记录
                    porschePlate = new PorschePlate();
                    porschePlate.MallID = mallID;
                    porschePlate.MCPID = baseInfo.Item2.Item2.MCPID;
                    porschePlate.ParkId = request.parkId;
                    porschePlate.PlateNumber = request.plateNumber;
                    porschePlate.PlateColor = request.plateColor;
                    porschePlate.UserId = request.uid;
                    porschePlate.DeductionFee = request.deductionFee;
                    porschePlate.OrderTradeNo = porscheOrder.OrderNo;
                    await porschePlateRepo.InsertAsync(porschePlate);
                }
                else if (porschePlate.UserId != request.uid)
                {
                    result.Code = 503;
                    result.Message = "车牌已被注册";
                }
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "RegisterPlates Error";
            }
            return result;
        }
        /// <summary>
        /// 注销车牌
        /// </summary>
        /// <returns></returns>
        public async Task<PorscheResponseModel> UnRegisterPlates(string uid, string plateNumber, string plateColor = "")
        {
            PorscheResponseModel result = new PorscheResponseModel();
            try
            {
                PorschePlate porschePlate = await porschePlateRepo.FindOneAndUpdateAsync(x => x.PlateNumber == plateNumber && x.UserId == uid && x.PlateState == PorschePlateState.Register
                , x => x.Set(u => u.PlateState, PorschePlateState.Cancel)
                        .Set(u => u.CancelTime, DateTime.Now));
                if (porschePlate == null)
                {
                    result.Code = 503;
                    result.Message = "车牌未注册";
                    return result;
                }
                //更新服务单位已出场
                await porscheOrderRepo.FindOneAndUpdateAsync(x => x.OrderNo == porschePlate.OrderTradeNo && x.OrderState == PorscheOrderState.In
                , x => x.Set(m => m.OrderState, PorscheOrderState.Out).Set(m => m.UpdateTime, DateTime.Now));
                // 锁状态无升锁状态，强制升锁
                await porscheLockRepo.FindOneAndUpdateAsync(x => x.PlateNumber == porschePlate.PlateNumber && x.MallID == porschePlate.MallID && x.LockState == PorscheLockState.UnLock
                , x => x.Set(u => u.LockState, PorscheLockState.OutLock)
                .Set(u => u.OutLockTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "UnRegisterPlates Error";
            }
            return result;
        }

        /// <summary>
        /// 降锁成功通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PorscheResponseModel> UnlockNotify(UnlockNotifyRequest request)
        {
            PorscheResponseModel result = new PorscheResponseModel();
            if (request == null || string.IsNullOrEmpty(request.orderNo))
            {
                result.Code = 503;
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                // 获取MC基础配置信息
                var baseInfo = await _GetMCBaseInfo(request.parkId);
                if (!baseInfo.Item1)
                {
                    result.Code = 503;
                    result.Message = Mc.Park.Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                PorscheOrder porscheOrder = await porscheOrderRepo.GetAsync(x => x.OrderNo == request.orderNo);
                if (porscheOrder == null)
                {
                    result.Code = 503;
                    result.Message = "订单号不存在";
                    return result;
                }
                if (porscheOrder.PlateNumber != request.plateNumber)
                {
                    result.Code = 503;
                    result.Message = "车牌不匹配";
                    return result;
                }
                if (porscheOrder.OrderState == PorscheOrderState.Out)
                {
                    result.Code = 503;
                    result.Message = "车辆已离场";
                    return result;
                }
                long mallID = baseInfo.Item2.Item1;
                PorscheLock porscheLock = await porscheLockRepo.GetAsync(x => x.PlateNumber == request.plateNumber && x.MallID == mallID && x.ParkId == request.parkId && x.UserId == request.uid && x.LockState == PorscheLockState.UnLock);
                if (porscheLock == null)
                {
                    porscheLock = new PorscheLock();
                    porscheLock.MallID = mallID;
                    porscheLock.MCPID = baseInfo.Item2.Item2.MCPID;
                    porscheLock.ParkId = request.parkId;
                    porscheLock.PlateNumber = request.plateNumber;
                    porscheLock.UserId = request.uid;
                    porscheLock.OrderNo = request.orderNo;
                    porscheLock.UnLockTime = DateTime.ParseExact(request.time, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);
                    await porscheLockRepo.InsertAsync(porscheLock);
                }
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "UnlockNotify Error";
            }
            return result;
        }

        /// <summary>
        /// 升锁成功通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PorscheResponseModel> LockNotify(UnlockNotifyRequest request)
        {
            PorscheResponseModel result = new PorscheResponseModel();
            if (request == null)
            {
                result.Code = 503;
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                PorscheLock porscheLock = await porscheLockRepo.FindOneAndUpdateAsync(x => x.PlateNumber == request.plateNumber && x.ParkId == request.parkId && x.UserId == request.uid && x.LockState == PorscheLockState.UnLock
                , x => x.Set(u => u.LockState, PorscheLockState.Lock)
                        .Set(u => u.LockTime, DateTime.ParseExact(request.time, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture)));
                if (porscheLock == null)
                {
                    result.Code = 503;
                    result.Message = "未查到降锁记录";
                }
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "LockNotify Error";
            }
            return result;
        }

        /// <summary>
        /// 在场订单查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OrdersResponse> Orders(string uid, string plateNumber)
        {
            OrdersResponse result = new OrdersResponse();
            try
            {
                PorscheOrder porscheOrder = await porscheOrderRepo.GetPorscheOrder(uid, plateNumber, porscheOrderState: PorscheOrderState.In);
                if (porscheOrder != null)
                {
                    var orderModel = new OrderModel();
                    orderModel.orderNo = porscheOrder.OrderNo;
                    orderModel.parkId = porscheOrder.ParkId;
                    orderModel.parkName = porscheOrder.MCPName;
                    orderModel.paidTotalFee = GetMoney(porscheOrder.PaidTotalFee);
                    orderModel.tempParkFee = GetMoney(porscheOrder.TempParkFee);
                    orderModel.rentalTime = GetMinuteToSecond(porscheOrder.RentalTime);
                  //  orderModel.parkTotalTime = GetMinuteToSecond(porscheOrder.ParkTotalTime);
                    orderModel.deductionFee = GetMoney((decimal)porscheOrder.RentFee);

                    orderModel.entranceFreeTime = 0;
                    var tempBase = await _GetMCBaseInfo(porscheOrder.ParkId);
                    if (tempBase.Item1)
                    {
                        orderModel.entranceFreeTime = GetMinuteToSecond(tempBase.Item2.Item2.entranceFreeTime);
                    }
                    if (porscheOrder.OrderState == PorscheOrderState.In)
                    {
                        string ThirdParkCode = string.Empty;
                        var park = await parkRepo.GetAsync(x => x.MallID == porscheOrder.MallID && x.ID == porscheOrder.MCPID);
                        if (park != null)
                        {
                            ThirdParkCode = park.ParkCode;
                        }
                        // 需要计算”保时捷优惠“进行计算，待支付金额为停车费金额-保时捷优惠金额
                        #region 计算”保时捷优惠“
                        double FreeAmount = 0;
                        int FreeMinutes = 0;
                        var porschePlate = await porschePlateRepo.GetAsync(x => x.PlateNumber == porscheOrder.PlateNumber && x.MallID == porscheOrder.MallID && x.PlateState == PorschePlateState.Register && x.DeductionFee == 1);
                        if (porschePlate != null)
                        {
                            var porscheLock = await porscheLockRepo.GetAsync(x => x.PlateNumber == porscheOrder.PlateNumber && x.MallID == porscheOrder.MallID && x.UserId == porschePlate.UserId && x.UnLockTime > porschePlate.RegisterTime, sortExp: x => x.CreateTime, sortType: SortType.Ascending);
                            if (porscheLock != null)
                            {
                                DateTime lockTime = porscheLock.LockTime ?? DateTime.Now;
                                int freeMinutes = (int)(lockTime - porscheLock.UnLockTime).TotalMinutes;
                                var useRecords = await porscheDiscountUseRecordRepo.GetListAsync(x => x.PlateNumber == porscheOrder.PlateNumber && x.MallID == porscheOrder.MallID && x.UseState == 1 && x.DeduStartTime >= porscheLock.UnLockTime && x.DeduEndTime <= lockTime);
                                int usedMinutes = useRecords.Sum(x => x.Minutes);
                                var realFreeMinutes = freeMinutes - usedMinutes;
                                var freeInfo = await GetFreeAmount(realFreeMinutes, usedMinutes, porscheOrder.MallID, porscheOrder.MCPID);
                                if (freeInfo.Item1)
                                {
                                    FreeAmount = (int)freeInfo.Item2;
                                }
                                else
                                {
                                    FreeMinutes = realFreeMinutes;
                                }
                            }
                        }

                        #endregion

                        GetPaymentRequest request = new GetPaymentRequest();
                        request.MallID = porscheOrder.MallID;
                        request.PID = porscheOrder.MCPID;
                        request.PlateNo = porscheOrder.PlateNumber;
                        request.Barcode = "";
                        request.ParkCode = ThirdParkCode;
                        request.FreeAmount = FreeAmount;
                        request.FreeMinutes = FreeMinutes;
                        ThirdParty.ResponseModel<ParkingFeeInfo> parkFee = await parkThirdService.GetParkingPaymentInfo(request);
                        if (parkFee.Code == 1)
                        {
                            //补充待支付金额
                            if (parkFee.Data != null)
                            {
                                orderModel.tempParkFee = Math.Max(GetMoney((decimal)(parkFee.Data.ParkingFee - parkFee.Data.FreeAmount)), 0);
                                //orderModel.parkTotalTime += GetMinuteToSecond(parkFee.Data.ParkingMinutes);
                                orderModel.tempParkTime += GetMinuteToSecond(parkFee.Data.ParkingMinutes);
                                orderModel.deductionFee += GetMoney((decimal)parkFee.Data.FreeAmount);
                                orderModel.totalFee += GetMoney((decimal)parkFee.Data.ParkingFee);
                                orderModel.parkTotalTime = (int)(DateTime.Now - parkFee.Data.EntryTime).TotalSeconds;
                            }
                        }
                    }
                    //查询地锁信息,计算长租车位占用时间
                    var lockInfo = await porscheLockRepo.GetAsync(x => x.OrderNo == porscheOrder.OrderNo, sortExp: x => x.ID, sortType: SortType.Ascending);
                    if (lockInfo != null)
                    {
                        DateTime now = DateTime.Now;
                        var LockTime = lockInfo.LockState == PorscheLockState.OutLock ? (lockInfo.OutLockTime ?? now) : (lockInfo.LockTime ?? now);
                        var RentalTime = ((int)(LockTime - lockInfo.UnLockTime).TotalSeconds);
                        orderModel.rentalTime = RentalTime;
                    }
                    orderModel.tempParkTime = Math.Max(orderModel.parkTotalTime - orderModel.rentalTime, 0);

                    result.Data = orderModel;
                }
                else
                {
                    result.Code = 200;
                    result.Data = null;
                    result.Message = "";
                }
                //PorscheParkService porscheParkService = new PorscheParkService(request.MallID);
                //bool locked = await porscheParkService.RegisterPlates(request.UID.ToString(), request.PlateNo,request.ParkCode);
                //result.Data.Locked = locked;
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "Orders Error";
            }
            return result;
        }

        /// <summary>
        /// 优惠时长转金额
        /// </summary>
        /// <param name="freeMinutes"></param>
        /// <returns></returns>
        private async Task<Tuple<bool, decimal>> GetFreeAmount(int freeMinutes, int usedMinutes, long MallID, long ParkID)
        {
            var isOpen = false;
            decimal freeMoney = 0;
            try
            {
                var feeInfo = await porscheFeeSetsRepo.GetAsync(x => x.MallID == MallID);
                if (feeInfo != null)
                {
                    var model = feeInfo.PorscheFeeMapping.FirstOrDefault(x => x.MCPID == ParkID);
                    if (model != null && model.IsOpen)
                    {
                        isOpen = true;
                        if (model.IsOpenFirst)
                        {
                            if (usedMinutes == 0)
                            {
                                freeMoney = model.FirstAmount;
                                freeMoney += Math.Ceiling((decimal)Math.Max(freeMinutes - model.FirstMunite, 0) / (decimal)model.ParkMunite) * model.Amount;
                            }
                            else
                            {
                                freeMoney = Math.Ceiling((decimal)Math.Max(freeMinutes, 0) / (decimal)model.ParkMunite) * model.Amount;
                            }
                        }
                        else
                        {
                            freeMoney = Math.Ceiling((decimal)freeMinutes / (decimal)model.ParkMunite) * model.Amount;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return new Tuple<bool, decimal>(isOpen, freeMoney);
        }


        /// <summary>
        /// 支付
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PorscheResponseModel> OrderToPay(OrderToPayRequest request)
        {
            PorscheResponseModel result = new PorscheResponseModel();
            try
            {
                //PorscheParkService porscheParkService = new PorscheParkService(request.MallID);
                //bool locked = await porscheParkService.RegisterPlates(request.UID.ToString(), request.PlateNo,request.ParkCode);
                //result.Data.Locked = locked;
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "OrderToPay Error";
            }
            return result;
        }

        /// <summary>
        /// 车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PorscheParkResponse> Parks(int pageSize, int pageNum)
        {
            PorscheParkResponse result = new PorscheParkResponse();
            result.Data = new PorscheParkList()
            {
                total = 0,
                pageSize = pageSize,
                pageNum = pageNum,
                list = new List<PorschePark>()
            };
            try
            {
                //获取保时捷配置车场
                var porscheList = await porscheBaseSetsRepo.GetListAsync();
                if (porscheList?.Count > 0)
                {
                    var parkList = new List<PorschePark>();
                    var parkListT = porscheList.Select(x => x.PBParkMapping).ToList();
                    foreach (var item in parkListT)
                    {
                        foreach (var itemT in item)
                        {
                            parkList.Add(new PorschePark()
                            {
                                parkId = itemT.ThirdParkId,
                                parkName = itemT.MCPName,
                                address = itemT.MCAddress,
                                province = itemT.province,
                                city = itemT.city,
                                district = itemT.district,
                                latitude = itemT.latitude,
                                longtitude = itemT.longtitude,
                                openTime = itemT.openTime,
                                closeTime = itemT.closeTime,
                                onlinePay = itemT.onlinePay,
                                maxFeePerDay = itemT.maxFeePerDay,
                                otherFee = itemT.otherFee,
                                entranceFreeTime = itemT.entranceFreeTime
                            });
                        }
                    }
                    result.Data.total = parkList.Count;
                    var listTemp = parkList.OrderBy(x => x.parkId).Skip((pageNum - 1) * pageSize).Take(pageSize).ToList();
                    result.Data.list = listTemp;
                }
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "Parks Error";
            }
            return result;
        }


        /// <summary>
        /// 当前地锁状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GroundLockResponse> GroundLock(GroundLockRequest request)
        {
            GroundLockResponse result = new GroundLockResponse() { Data = new GroundLockModel() };
            if (request == null)
            {
                result.Code = 503;
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                PorscheParkService porscheParkService = new PorscheParkService(request.MallID);
                bool locked = await porscheParkService.GroundLock(request.UID.ToString(), request.PlateNo);
                result.Data.Locked = locked;
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "GroundLock Error";
            }
            return result;
        }

        /// <summary>
        /// 车辆进场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> EntranceNotify(EntranceNotifyRequest request)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 0 };
            if (request == null)
            {
                result.Code = 503;
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                PorscheParkService porscheParkService = new PorscheParkService(request.MallID);
                bool entranced = await porscheParkService.EntranceNotify(request.OrderNo, request.UID.ToString(), request.PlateNo, request.ParkCode, request.EntranceTime.ToString("yyyyMMddHHmmss"));
                result.Code = entranced ? 1 : 0;
                result.Message = entranced ? "" : "车辆未进场";
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "EntranceNotify Error";
            }
            return result;
        }

        /// <summary>
        /// 车辆离场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> OutNotify(OutNotifyRequest request)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 0 };
            if (request == null)
            {
                result.Code = 503;
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                PorscheParkService porscheParkService = new PorscheParkService(request.MallID);
                bool entranced = await porscheParkService.OutNotify(request.OrderNo, request.PlateNo, request.TotalFee.ToString(), request.PaidTotalFee.ToString(), request.CpPaidTotalFee.ToString(), request.PorschePaidTotalFee.ToString()
                    , request.DeductionFee.ToString(), request.OutTime.ToString("yyyyMMddHHmmss"), request.TempParkTime.ToString(), request.RentalTime.ToString());
                result.Code = entranced ? 1 : 0;
                result.Message = entranced ? "" : "车辆离场通知失败";
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "OutNotify Error";
            }
            return result;
        }

        /// <summary>
        /// 支付成功通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayNotify(PayNotifyRequest request)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 0 };
            if (request == null)
            {
                result.Code = 503;
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                PorscheParkService porscheParkService = new PorscheParkService(request.MallID);
                bool entranced = await porscheParkService.PayNotify(request.OrderNo, request.PlateNo, request.PaidFee.ToString(), request.PayTime.ToString("yyyyMMddHHmmss"));
                result.Code = entranced ? 1 : 0;
                result.Message = entranced ? "" : "支付通知失败";
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "PayNotify Error";
            }
            return result;
        }

        #region job
        /// <summary>
        /// 保时捷创建服务单task
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task AddTask(ParkFeeOrder order)
        {
            try
            {
                if (order.ParkOrderStatus == Enum.ParkOrderStatus.Success)
                {
                    //检查订单车牌是否注册
                    string plateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
                    var model = await porschePlateRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNumber == plateNo && x.PlateState == PorschePlateState.Register);
                    if (model != null)
                    {
                        await porscheOrderTaskRepo.InsertAsync(new PorscheOrderTask
                        {
                            MallID = order.MallID,
                            MCPID = order.ParkID,
                            PlateNo = order.PlateNo,
                            OrderTradeNo = order.OrderTradeNo,
                            OrderStatus = order.ParkOrderStatus,
                        }, writeConcern: WriteConcern.Acknowledged);
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 执行任务 通知车辆出场
        /// </summary>
        /// <returns></returns>
        public async Task OutNotifyJob()
        {
            var taskList = await porscheOutNotifyTaskRepo.GetListAsync(x => x.CreateTime > DateTime.Now.AddDays(-3) && x.ProcessState == ProcessState.Wait, sortExp: x => x.ID, sortType: SortType.Descending);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await porscheOutNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && x.ProcessState == ProcessState.Wait
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }
                    //查询订单
                    var parkFeeOrder = await orderRepo.GetAsync(x => x.OrderTradeNo == entity.OrderTradeNo);
                    //发现订单有问题进行清理
                    if (parkFeeOrder == null || parkFeeOrder.ParkOrderStatus != Enum.ParkOrderStatus.Success)
                    {
                        // 修改任务表状态
                        await porscheOutNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x =>
                        x.Set(u => u.ProcessState, ProcessState.Completed)
                        .Set(u => u.UpdateTime, DateTime.Now)
                        , writeConcern: WriteConcern.Acknowledged);
                        continue;
                    }

                    /*
                     一级查询：10分钟一次查费,查费返回code=1时，则每10分钟继续执行
                     二级查询：一级查询code!=1，则执行二级查询每分钟执行
                     二级查询三次都为报错时，通知车辆出场
                     */
                    GetPaymentRequest request = new GetPaymentRequest();
                    request.MallID = parkFeeOrder.MallID;
                    request.PID = parkFeeOrder.ParkID;
                    request.PlateNo = parkFeeOrder.PlateNo;
                    request.Barcode = parkFeeOrder.Barcode;
                    request.ParkCode = parkFeeOrder.ThirdParkCode;
                    ThirdParty.ResponseModel<ParkingFeeInfo> parkFee = await parkThirdService.GetParkingPaymentInfo(request);
                    string message = parkFee.Message;
                    if (parkFee.Code == 1)
                    {
                        entity = await porscheOutNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x
                            .Set(u => u.NextRunTime, (ConfigUtil.EnvironmentType == 0 || ConfigUtil.EnvironmentType == 1) ? item.NextRunTime.AddMinutes(2) : item.NextRunTime.AddMinutes(10))
                            .Set(u => u.RunCount, 0)
                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                        continue;
                    }

                    entity = await porscheOutNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x
                        .Set(u => u.NextRunTime, item.NextRunTime.AddMinutes(1))
                        .Inc(u => u.RunCount, 1)
                        .Set(u => u.Error, message)
                        .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    if (entity.RunCount < 4)
                    {
                        continue;
                    }

                    //更新服务单 直接在查询订单的时候做
                    //查询服务单
                    var pOrder = await porscheOrderRepo.GetPorscheOrder(null, entity.PlateNo, DateTime.Now.AddDays(-3), entity.MallID, PorscheOrderState.In, null, entity.OrderTradeNo);
                    if (pOrder == null)
                    {
                        // 修改任务表状态
                        await porscheOutNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(u => u.ProcessState, ProcessState.Completed).Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                        continue;
                    }

                    //通知出场 失败添加补偿任务
                    DateTime now = DateTime.Now;
                    var RentalTime = 0;
                    //查询地锁信息
                    var lockInfo = await porscheLockRepo.GetAsync(x => x.PlateNumber == entity.PlateNo && x.MallID == entity.MallID && x.OrderNo == pOrder.OrderNo, sortExp: x => x.ID, sortType: SortType.Ascending);
                    if (lockInfo != null)
                    {
                        RentalTime = ((int)((lockInfo.LockTime ?? now) - lockInfo.UnLockTime).TotalSeconds);
                    }
                    int TempParkTime = 0;
                    if (!string.IsNullOrWhiteSpace(pOrder.EntryTime))
                    {
                        try
                        {
                            TempParkTime = (int)(now - DateTime.Parse(pOrder.EntryTime)).TotalSeconds - RentalTime;
                        }
                        catch (Exception)
                        {
                        }
                    }
                    var outNotifyRes = await OutNotify(new OutNotifyRequest
                    {
                        MallID = parkFeeOrder.MallID,
                        OrderNo = pOrder.OrderNo,
                        PlateNo = pOrder.PlateNumber,
                        TotalFee = GetMoney((decimal)pOrder.TotalFee),
                        PaidTotalFee = GetMoney((decimal)pOrder.PaidTotalFee),
                        DeductionFee = GetMoney((decimal)pOrder.TotalFee - (decimal)pOrder.PaidTotalFee),
                        OutTime = now,
                        RentalTime = RentalTime,
                        TempParkTime = TempParkTime,
                    });
                    if (outNotifyRes.Code != 1)
                    {
                        //需要重试 下次重试保证outTime=now
                        await porscheOutNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x
                        .Set(u => u.ProcessState, ProcessState.NeedRetry)
                        .Set(u => u.Error, outNotifyRes.Message)
                        .Set(u => u.NextRunTime, item.NextRunTime.AddSeconds(20))
                        .Set(u => u.UpdateTime, now), writeConcern: WriteConcern.Acknowledged);
                    }
                    else
                    {
                        //注销车牌
                        await UnRegisterPlates(pOrder.UserId, pOrder.PlateNumber);
                        // 锁状态无升锁状态，强制升锁
                        await porscheLockRepo.FindOneAndUpdateAsync(x => x.PlateNumber == entity.PlateNo && x.MallID == entity.MallID && x.LockState == PorscheLockState.UnLock
                        , x => x.Set(u => u.LockState, PorscheLockState.OutLock)
                        .Set(u => u.OutLockTime, DateTime.Now)
                        , writeConcern: WriteConcern.Acknowledged);
                        // 修改任务表状态为已执行
                        await porscheOutNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(u => u.ProcessState, ProcessState.Completed).Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    }
                }
                catch (Exception ex)
                {

                }
            }
        }

        /// <summary>
        /// 执行任务 通知车辆出场 重试
        /// </summary>
        /// <returns></returns>
        public async Task OutNotifyRetryJob()
        {
            var taskList = await porscheOutNotifyTaskRepo.GetListAsync(x => x.CreateTime > DateTime.Now.AddDays(-3) && x.ProcessState == ProcessState.NeedRetry, sortExp: x => x.ID, sortType: SortType.Descending);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await porscheOutNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && x.ProcessState == ProcessState.NeedRetry
                    , x => x.Inc(u => u.Version, 1), writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                        continue;

                    //查询地锁信息/查询服务单
                    var pOrder = await porscheOrderRepo.GetPorscheOrder(null, entity.PlateNo, DateTime.Now.AddDays(-3), entity.MallID);
                    var lockInfo = await porscheLockRepo.GetAsync(x => x.PlateNumber == entity.PlateNo && x.MallID == entity.MallID && x.OrderNo == pOrder.OrderNo, sortExp: x => x.ID, sortType: SortType.Ascending);
                    if (lockInfo != null && pOrder != null)
                    {
                        //通知出场
                        var RentalTime = (int)((lockInfo.LockTime ?? item.UpdateTime) - lockInfo.UnLockTime).TotalSeconds;
                        int TempParkTime = 0;
                        if (!string.IsNullOrWhiteSpace(pOrder.EntryTime))
                        {
                            try
                            {
                                TempParkTime = (int)(item.UpdateTime - DateTime.Parse(pOrder.EntryTime)).TotalSeconds - RentalTime;
                            }
                            catch (Exception)
                            {
                            }
                        }
                        var outNotifyRes = await OutNotify(new OutNotifyRequest
                        {
                            MallID = item.MallID,
                            OrderNo = pOrder.OrderNo,
                            PlateNo = pOrder.PlateNumber,
                            TotalFee = GetMoney((decimal)pOrder.TotalFee),
                            PaidTotalFee = GetMoney((decimal)pOrder.PaidTotalFee),
                            DeductionFee = GetMoney((decimal)pOrder.TotalFee - (decimal)pOrder.PaidTotalFee),
                            OutTime = item.UpdateTime,
                            RentalTime = RentalTime,
                            TempParkTime = TempParkTime,
                        });
                        if (outNotifyRes.Code != 1)
                        {
                            await porscheOutNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x
                                .Set(u => u.Error, outNotifyRes.Message)
                                .Inc(u => u.RunCount, 1)
                                .Set(u => u.NextRunTime, item.NextRunTime.AddSeconds(20)), writeConcern: WriteConcern.Acknowledged);//不修改更新时间
                            continue;
                        }
                        await porscheOutNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x
                        .Set(u => u.ProcessState, ProcessState.Completed), writeConcern: WriteConcern.Acknowledged);
                    }
                }
                catch (Exception ex)
                {

                }
            }
        }



        /// <summary>
        /// 执行任务 通知车辆入场
        /// </summary>
        /// <returns></returns>
        public async Task EnterNotifyJob()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            var taskList = await porscheEnterNotifyTaskRepo.GetListAsync(x => x.CreateTime > DateTime.Now.AddDays(-3) && list.Contains(x.ProcessState), sortExp: x => x.ID, sortType: SortType.Descending);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await porscheEnterNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }
                    //查询车场信息,判断车场是否设置对应保时捷车场信息
                    var model = await porscheBaseSetsRepo.GetListAsync();
                    if (model != null)
                    {
                        var info = model.FirstOrDefault(x => x.PBParkMapping.Exists(m => m.MCPID == item.ParkID));
                        if (info != null)
                        {
                            string Error = string.Empty;
                            try
                            {
                                string ThirdParkId = info.PBParkMapping.First(m => m.MCPID == item.ParkID).ThirdParkId;
                                //查询下车牌是否已进行注册
                                PorschePlate porschePlate = await porschePlateRepo.GetAsync(x => x.MallID == item.MallID && x.ParkId == ThirdParkId && x.PlateNumber == item.PlateNo && x.PlateState == PorschePlateState.Register);
                                if (porschePlate == null)
                                {
                                    await porscheEnterNotifyTaskRepo.DeleteOneAsync(item.ID);
                                    continue;
                                }
                                //通知入场
                                PorscheParkService porscheParkService = new PorscheParkService(item.MallID);
                                bool entranced = await porscheParkService.EntranceNotify(item.OrderTradeNo, item.UID.ToString(), item.PlateNo, ThirdParkId, item.InTime.ToString("yyyyMMddHHmmss"));
                                if (entranced)
                                {
                                    await porscheEnterNotifyTaskRepo.DeleteOneAsync(item.ID);
                                }
                            }
                            catch (Exception ex)
                            {
                                Error = ex.Message;
                            }

                            //需要重试3次后直接删除
                            entity = await porscheEnterNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x
                            .Set(u => u.ProcessState, ProcessState.NeedRetry)
                            .Set(u => u.Error, Error)
                            .Inc(u => u.RunCount, 1)
                            .Set(u => u.NextRunTime, item.NextRunTime.AddSeconds(10))
                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                            if (entity.RunCount > 4)
                            {
                                await porscheEnterNotifyTaskRepo.DeleteOneAsync(item.ID);
                            }
                        }
                        else
                        {
                            await porscheEnterNotifyTaskRepo.DeleteOneAsync(item.ID);
                        }
                    }
                    else
                    {
                        await porscheEnterNotifyTaskRepo.DeleteOneAsync(item.ID);
                    }

                }
                catch (Exception ex)
                {

                }
            }
        }

        #endregion

        /// <summary>
        /// 添加调用日志
        /// </summary>
        /// <returns></returns>
        public static async Task AddExternCall(ParkExternCall call)
        {
            await RepositoryContainer.Resolve<ParkExternCallRepo>().InsertAsync(call);
        }

        /// <summary>
        /// 生成保时捷服务单订单
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private async Task<string> GenericPorscheOrderNo(long mallID)
        {
            return await Mc.Park.Service.IncrementedService.GetInstance.GetBusiNoByPorsche(mallID);
        }

        /// <summary>
        /// 订单任务节点周期任务
        /// </summary>
        /// <returns></returns>
        public async Task OrderNodeTask()
        {
            var taskList = await porscheOrderTaskRepo.GetListAsync(x => x.CreateTime > DateTime.Now.AddDays(-2) && x.ProcessState == Enum.Task.ProcessState.Wait);
            foreach (var item in taskList)
            {
                var curItem = await porscheOrderTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.ProcessState == Enum.Task.ProcessState.Wait
                , x => x.Set(m => m.ProcessState, Enum.Task.ProcessState.Running)
                .Set(m => m.NextRunTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
                if (curItem == null)
                {
                    continue;
                }
                var order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == item.OrderTradeNo);
                // 服务单统计
                await _StatisticsOrder(order);
                // 出场任务表新增
                await _AddOutNotifyTask(order);

                await porscheOrderTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.ProcessState, Enum.Task.ProcessState.Completed), writeConcern: WriteConcern.Acknowledged);
            }
        }

        /// <summary>
        /// 更新服务单
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task _StatisticsOrder(ParkFeeOrder order)
        {
            var model = await porscheOrderRepo.GetPorscheOrder(null, plateNumber: order.PlateNo, MallID: order.MallID, ParkID: order.ParkID);
            if (model != null)
            {
                List<string> ParkFeeOrderTradeNos = new List<string>();
                if (model.MCOrderTradeNos?.Count > 0)
                {
                    ParkFeeOrderTradeNos.AddRange(model.MCOrderTradeNos);
                }
                if (ParkFeeOrderTradeNos.Contains(order.OrderTradeNo))
                {
                    return;
                }
                ParkFeeOrderTradeNos.Add(order.OrderTradeNo);

                model.MCOrderTradeNos = ParkFeeOrderTradeNos;
               
                model.TotalFee += (decimal)(order.ParkingFee);
                if (string.IsNullOrWhiteSpace(model.EntryTime) && !string.IsNullOrWhiteSpace(order.EntryTime))
                {
                    model.EntryTime = order.EntryTime;
                }
                model.PaidTotalFee += (decimal)order.OrderPrice;
                model.ParkTotalTime += order.ParkingMinutes;

                foreach (var item in order.DeductionDetails)
                {
                    string rightsIDs = "";
                    try
                    {
                        if (int.Parse(item.OrderRecord) <= 10)
                        {
                            rightsIDs = GetModelValue(string.Concat("StandardFeeIDs", item.OrderRecord), order);
                        }
                        else
                        {
                            rightsIDs = GetModelValue(string.Concat("CustomFeeIDs", item.OrderRecord), order);
                        }
                        if (!string.IsNullOrWhiteSpace(rightsIDs))
                        {
                            var useRecord = await porscheDiscountUseRecordRepo.GetAsync(x => x.ID == rightsIDs);
                            if (useRecord != null)
                            {
                                model.RentalTime += useRecord.Minutes;
                                model.RentFee += useRecord.Amount;
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                }

                await porscheOrderRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, model);
            }
        }

        /// <summary>
        /// 出场任务表
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task _AddOutNotifyTask(ParkFeeOrder order)
        {
            try
            {
                await porscheOutNotifyTaskRepo.InsertAsync(new PorscheOutNotifyTask
                {
                    MallID = order.MallID,
                    OrderTradeNo = order.OrderTradeNo,
                    PlateNo = order.PlateNo,
                }, writeConcern: WriteConcern.Acknowledged);
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 通过parkId换取对应基本配置
        /// </summary>
        /// <param name="parkId"></param>
        /// <returns></returns>
        private async Task<Tuple<bool, Tuple<long, PBParkMapping>>> _GetMCBaseInfo(string parkId)
        {
            bool hasInfo = false;
            long MallID = 0;
            PBParkMapping infoR = new PBParkMapping();
            try
            {
                var model = await porscheBaseSetsRepo.GetListAsync();
                if (model != null)
                {
                    var info = model.FirstOrDefault(x => x.PBParkMapping.Exists(m => m.ThirdParkId == parkId));
                    if (info != null)
                    {
                        hasInfo = true;
                        var info1 = info.PBParkMapping.First(x => x.ThirdParkId == parkId);
                        MallID = info.MallID;
                        infoR = info1;
                    }
                }
            }
            catch (Exception)
            {
            }
            Tuple<bool, Tuple<long, PBParkMapping>> res = new Tuple<bool, Tuple<long, PBParkMapping>>(hasInfo, new Tuple<long, PBParkMapping>(MallID, infoR));
            return res;
        }

        /// <summary>
        /// test 保时捷创建服务单task
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task TestAddTask(string OrderNo)
        {
            try
            {
                var order = await RepositoryContainer.Resolve<ParkFeeOrderRepo>().GetAsync(x => x.OrderTradeNo == OrderNo);
                await porscheOrderTaskRepo.InsertAsync(new PorscheOrderTask
                {
                    MallID = order.MallID,
                    //ParkID = order.ParkID,
                    PlateNo = order.PlateNo,
                    OrderTradeNo = order.OrderTradeNo,
                    OrderStatus = order.ParkOrderStatus,
                }, writeConcern: WriteConcern.Acknowledged);
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 分转元
        /// </summary>
        /// <param name="fee"></param>
        /// <returns></returns>
        private decimal GetMoney(decimal fee)
        {
            return Math.Round(fee / (decimal)100, 2);
        }

        /// <summary>
        /// 分转秒
        /// </summary>
        /// <param name="munite"></param>
        /// <returns></returns>
        private int GetMinuteToSecond(int minute)
        {
            return minute * 60;
        }

        #region 取特定字段的值，设定特定字段的值 利用反射实现
        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        private string GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 设置类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="Value"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        private bool SetModelValue(string FieldName, string Value, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object v = Convert.ChangeType(Value, Ts.GetProperty(FieldName).PropertyType);
                Ts.GetProperty(FieldName).SetValue(obj, v, null);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        /// <summary>
        /// 入场任务表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="tradeID"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="InTime"></param>
        /// <returns></returns>
        public async Task _AddEnterNotifyTask(long mallID, long parkID, string tradeID, long uid, string plateNo, DateTime InTime)
        {
            try
            {
                tradeID = !string.IsNullOrWhiteSpace(tradeID) ? tradeID : Guid.NewGuid().ToString();
                await porscheEnterNotifyTaskRepo.InsertAsync(new PorscheEnterNotifyTask
                {
                    MallID = mallID,
                    ParkID = parkID,
                    UID = uid,
                    OrderTradeNo = tradeID,
                    PlateNo = plateNo,
                    InTime = InTime
                }, writeConcern: WriteConcern.Acknowledged);
            }
            catch (Exception ex)
            {
            }
        }
    
        /// <summary>
        /// 设置订单任务表状态为待执行
        /// </summary>
        /// <param name="OrderNo"></param>
        /// <returns></returns>
        public async Task<int> _SetOrderTask(string OrderNo)
        {
            var item = await porscheOrderTaskRepo.FindOneAndUpdateAsync(x => x.OrderTradeNo == OrderNo
                , x => x.Set(m => m.ProcessState, Enum.Task.ProcessState.Wait)
                .Set(m => m.NextRunTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
            return item != null ? 0 : -1;
        }
    }
}
