using MallCoo.Framework.MongoDB;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Service.Repository;
using Mc.Park.Service.Repository.dingzhi;
using MongoDB.Driver;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 保时捷 优惠
    /// </summary>
    [ParameterCheck(false)]
    public class PorscheDiscountService : BaseDiscountService, IDiscountService
    {
        PorschePlateRepo porschePlateRepo = RepositoryContainer.Resolve<PorschePlateRepo>();
        PorscheLockRepo porscheLockRepo = RepositoryContainer.Resolve<PorscheLockRepo>();
        PorscheDiscountUseRecordRepo porscheDiscountUseRecordRepo = RepositoryContainer.Resolve<PorscheDiscountUseRecordRepo>();
        PorscheFeeSetsRepo porscheFeeSetsRepo = RepositoryContainer.Resolve<PorscheFeeSetsRepo>();

        public long MallID { get; set; }
        public PorscheDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            if (request == null || string.IsNullOrEmpty(request.ExtendFields))
            {
                result.Code = 201;
                result.Message = "参数错误";
                return result;
            }
            try
            {
                if (request.NeedPayAmount <= 0)
                {
                    result.Code = 201;
                    result.Message = "车辆未产生费用";
                    return result;
                }
                var joPars = JObject.Parse(request.ExtendFields);
                var plateNo = (string)joPars["PlateNo"];
                var porschePlate = await porschePlateRepo.GetAsync(x => x.MallID == request.MallID && x.PlateNumber == plateNo && x.PlateState == PorschePlateState.Register && x.DeductionFee == 1);
                if (porschePlate == null)
                {
                    result.Code = 201;
                    result.Message = "未注册车牌或注册时未开启减免";
                    return result;
                }
                /*
                 * 升锁记录=大于注册车牌时间的第一条降锁记录 （升序）
                  升锁时间=升锁记录.升锁时间??取当前时间
                  应优惠时长=降锁时间-升锁时间 （分钟）
                  已优惠时长=已使用的优惠记录总时长 （在降锁至升锁时间范围内）
                  优惠时长=应优惠时长-已优惠时长
                 **/
                var porscheLock = await porscheLockRepo.GetAsync(x => x.PlateNumber == plateNo && x.MallID == request.MallID && x.UserId == porschePlate.UserId && x.UnLockTime > porschePlate.RegisterTime, sortExp: x => x.CreateTime, sortType: SortType.Ascending);
                if (porscheLock == null)
                {
                    result.Code = 201;
                    result.Message = "未找到降锁记录";
                    return result;
                }
                DateTime lockTime = porscheLock.LockTime ?? DateTime.Now;
                int freeMinutes = (int)(lockTime - porscheLock.UnLockTime).TotalMinutes;
                if (freeMinutes == 0)
                {
                    result.Code = 201;
                    result.Message = "优惠时长为0，暂无优惠";
                    return result;
                }
                var useRecords = await porscheDiscountUseRecordRepo.GetListAsync(x => x.PlateNumber == plateNo && x.MallID == request.MallID && x.UseState == 1 && x.DeduStartTime >= porscheLock.UnLockTime && x.DeduEndTime <= lockTime);
                int usedMinutes = useRecords.Sum(x => x.Minutes);
                var realFreeMinutes = freeMinutes - usedMinutes;
                if (freeMinutes > 0 && realFreeMinutes <= 0)
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }
                int freeAmount = 0;
                long parkID = 0;
                long.TryParse(request.BusiID, out parkID);
                var freeInfo = await GetFreeAmount(realFreeMinutes, usedMinutes, request.MallID, parkID);
                if (freeInfo.Item1)
                {
                    freeAmount = (int)freeInfo.Item2;
                }
                /**
                  先创建优惠记录，保存优惠时间段/优惠时长
                  */
                var useRecord = await porscheDiscountUseRecordRepo.GetAsync(x => x.PlateNumber == plateNo && x.MallID == request.MallID && x.DeduStartTime >= porscheLock.UnLockTime && x.DeduEndTime <= lockTime && x.UseState == 0);
                if (useRecord == null)
                {
                    useRecord = new PorscheDiscountUseRecord
                    {
                        MallID = request.MallID,
                        MCPID = parkID,
                        Amount = freeAmount,
                        Minutes = realFreeMinutes,
                        OrderRecord = request.OrderRecord,
                        PlateNumber = plateNo,
                        DeduStartTime = lockTime.AddMinutes(-realFreeMinutes),
                        DeduEndTime = lockTime,
                        RightsName = request.DiscountName,
                    };
                    await porscheDiscountUseRecordRepo.InsertAsync(useRecord);
                }
                else
                {
                    if (useRecord.Minutes < realFreeMinutes || freeInfo.Item1)
                    {
                        useRecord.Minutes = realFreeMinutes;
                        useRecord.Amount = freeAmount;
                        useRecord.DeduEndTime = lockTime;
                        await porscheDiscountUseRecordRepo.UpdateOneAsync(x => x.ID == useRecord.ID, useRecord);
                    }
                }

                result.Data.ShowType = 0;
                result.Data.IsShow = true;//展示
                result.Data.Status = true;
                result.Data.IsIntellegent = true; // 默认选中
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = useRecord.ID;
                m.RightsType = freeInfo.Item1 ? 0 : 1;
                if (m.RightsType == 0)
                {
                    m.Amount = freeAmount;
                    m.RightsName = $"保时捷充电车位停车享受{(m.Amount / (double)100.0).ToString("0.##")}元优惠";
                }
                else
                {
                    m.Minutes = realFreeMinutes;
                    m.RightsName = $"保时捷充电车位停车享受{Revert(m.Minutes)}优惠";
                }
                result.Data.RightsList.Add(m);
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightIds = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightIds))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightIds = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightIds) && (amount > 0 || minutes > 0))
                {
                    var porschePlate = await porschePlateRepo.GetAsync(x => x.MallID == request.MallID && x.PlateNumber == order.PlateNo && x.PlateState == PorschePlateState.Register);
                    if (porschePlate == null)
                    {
                        result.Code = 201;
                        result.Message = "核销失败：未注册车牌";
                        return result;
                    }
                    var porscheLock = await porscheLockRepo.GetAsync(x => x.PlateNumber == order.PlateNo && x.MallID == request.MallID && x.UserId == porschePlate.UserId && x.UnLockTime > porschePlate.RegisterTime, sortExp: x => x.CreateTime, sortType: SortType.Ascending);
                    if (porscheLock == null)
                    {
                        result.Code = 201;
                        result.Message = "核销失败：未找到降锁记录";
                        return result;
                    }
                    PorscheDiscountUseRecord porscheDiscountUseRecord = null;
                    if (amount > 0)
                        porscheDiscountUseRecord = await porscheDiscountUseRecordRepo.FindOneAndUpdateAsync(x => x.ID == rightIds && x.Amount == amount,
                            x => x.Set(u => u.UseState, 1)
                                .Set(u => u.UpdateTime, DateTime.Now));
                    else
                        porscheDiscountUseRecord = await porscheDiscountUseRecordRepo.FindOneAndUpdateAsync(x => x.ID == rightIds && x.Minutes == minutes,
                            x => x.Set(u => u.UseState, 1)
                                .Set(u => u.UpdateTime, DateTime.Now));
                    if (porscheDiscountUseRecord == null)
                    {
                        result.Code = 201;
                        result.Message = "核销失败";
                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {

            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    PorscheDiscountUseRecord porscheDiscountUseRecord = null;
                    if (rightModel.Amount > 0)
                        porscheDiscountUseRecord = await porscheDiscountUseRecordRepo.FindOneAndUpdateAsync(x => x.ID == rightModel.RightsID && x.Amount == rightModel.Amount,
                            x => x.Set(u => u.UseState, 0)
                                .Set(u => u.UpdateTime, DateTime.Now));
                    else
                        porscheDiscountUseRecord = await porscheDiscountUseRecordRepo.FindOneAndUpdateAsync(x => x.ID == rightModel.RightsID && x.Minutes == rightModel.Minutes,
                            x => x.Set(u => u.UseState, 0)
                                .Set(u => u.UpdateTime, DateTime.Now));
                    if (porscheDiscountUseRecord == null)
                    {
                        result.Code = 201;
                        result.Message = "回滚失败";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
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
    }
}