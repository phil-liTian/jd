using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Park.Discount.Service;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.WebApi.StandardService
{
    /// <summary>
    /// 停车费减免
    /// </summary>
    [ParameterCheck(false)]
    public class ShopReductionFactory : BasicParkService, IFactoryService
    {
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetReduction(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            //1.获取PlateNo
            string PlateNo = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                }
                catch (Exception ex) { }
            }

            // 2.检查配置信息
            if (string.IsNullOrEmpty(PlateNo))
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"车场参数有误{PlateNo},{request.UID}");
                return result;
            }

            // 3.获取车牌对应优惠
            var list = await shopReductionFactoryRepo.GetListByPlateNo(request.MallID, PlateNo);
            if (list?.Count > 0)
            {
                var Amount = list.Sum(x => x.Amount);
                var IDList = list.Select(x => x.ID);
                var RightID = Guid.NewGuid().ToString();
                // 将RightID更新到优惠中
                await shopReductionFactoryRepo.UpdateManyAsync(x => IDList.Contains(x.ID), x => x.Set(z => z.TradeNo, RightID), writeConcern: WriteConcern.Acknowledged);

                result.Data.ShowType = 0;
                result.Data.IsShow = Amount > 0;//展示
                result.Data.Status = true;
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = RightID;
                m.RightsType = 0;
                m.Amount = Amount;
                m.RightsName = $"您的车辆可减免{(Amount / 100.0m).ToString("0.##")}元停车费";
                m.Minutes = 0;
                result.Data.RightsList.Add(m);
                result.Data.IsIntellegent = true;
                result.Data.IntellegentType = 1;
                var temp = new
                {
                    canExceed = false
                };
                result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);

                return result;
            }
            result.Data.Status = false;
            result.Data.IsShow = false;
            return result;
        }


        /// <summary>
        /// 新版核销商场补贴 add by wulefu 2018-07-17
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> DeductReduction(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                //取订单
                order = await orderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Mall.Code.CodeEnum.CinemaOrderNotExsit.GetValue();
                    result.Message = Mall.Code.CodeEnum.CinemaOrderNotExsit.GetDesc();
                    return result;
                }

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = 0;
                if (!string.IsNullOrWhiteSpace(rightID))
                {
                    // 获取优惠项
                    var logItem = await shopReductionFactoryRepo.GetListAsync(x => x.TradeNo == rightID && x.Status == RightsStatus.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (logItem == null)
                    {
                        result.Code = (int)CodeEnum.Fail;
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                    var Amount = logItem.Sum(x => x.Amount);
                    if (Amount < (decimal)amount)
                    {
                        result.Code = (int)CodeEnum.Fail;
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                    // 更新优惠项
                    var IDList = logItem.Select(x => x.ID);
                    await shopReductionFactoryRepo.UpdateManyAsync(x => IDList.Contains(x.ID)
                    , x => x.Set(z => z.Status, RightsStatus.Used).Set(z => z.OrderTradeNo, order.OrderTradeNo)
                    .Set(z => z.UpdateTime, DateTime.Now).Set(z => z.PlateNo, order.PlateNo).Set(z => z.OrderPrice, order.ParkingFee)
                    , writeConcern: WriteConcern.Acknowledged);
                    
                    result.Data = new DeductRightsModel();
                    result.Data.DeductStates = 1;
                    result.Data.IsSuc = true;
                    result.Data.RightsID = rightID;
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
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackReduction(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await orderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID))
                {
                    // 获取优惠项
                    var logItem = await shopReductionFactoryRepo.GetListAsync(x => x.TradeNo == rightModel.RightsID && x.Status == RightsStatus.Used, readPreference: ReadPreference.PrimaryPreferred);
                    if (logItem == null)
                    {
                        result.Code = (int)CodeEnum.Fail;
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                    // 更新优惠项
                    var IDList = logItem.Select(x => x.ID);
                    await shopReductionFactoryRepo.UpdateManyAsync(x => IDList.Contains(x.ID)
                    , x => x.Set(z => z.Status, RightsStatus.Normal).Set(z => z.UpdateTime, DateTime.Now)
                    .Set(z => z.OrderTradeNo, "")
                    , writeConcern: WriteConcern.Acknowledged);
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        public ShopReductionFactory() { }

        public ShopReductionFactory(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            return GetReduction(request);
        }

        public Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            return DeductReduction(request);
        }

        public Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            return RollbackReduction(request);
        }
    }
}
