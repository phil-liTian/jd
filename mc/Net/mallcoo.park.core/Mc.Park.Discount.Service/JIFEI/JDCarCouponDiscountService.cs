using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Discount.Service;
using Mc.Park.Discount.Service.Util;
using StackExchange.Redis;
using Newtonsoft.Json.Linq;
using static Mc.Park.Entity.DZCommonRightSet;
using Mc.MVip.Code.Enum;
using Nest;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    ///  加购立享福利 - 计费型
    /// </summary>
    [ParameterCheck]
    public class JDCarCouponDiscountService : JFServiceBase, IDiscountService
    {

        public long MallID { get; set; }

        public JDCarCouponDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.DiscountType = 1; // 计费型
            result.Data.IsShow = false;//不展示

            // 用户身份校验
            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc()
                 || request.RefID == Code.CodeEnum.Exception.GetDesc()
                 || request.CardTitle == Code.CodeEnum.Exception.GetDesc()
                )
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                return result;
            }
            if (request.Bonus == -2)
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"您的会员卡已冻结";
                return result;
            }
            // 车场信息校验
            var park = await parkRepo.ParkExist(request.MallID, request.ParkID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            // 配置信息校验
            var model = await jdCarCouponRightSetRepo.GetModel(request.MallID, request.ParkID);
            if (null == model)
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }
            // 限制校验
            var res = await CheckUserLimit(model, request.UID, true, "", "", "", request.DiscountName);
            if (res.Item1 != 1)
            {
                result.Code = res.Item1;
                result.Message = res.Item2;
                return result;
            }

            //支持高亮
            result.Data.IsHighLight = model.IsHighLight;
            result.Data.IsIntellegent = model.IsIntellegent;
            result.Data.ShowType = 0;
            result.Data.RuleShowType = 2;
            result.Data.IsShow = true;//展示
            result.Data.Status = true;

            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RuleShowType = 2;
            m.RightsID = res.Item2;
            m.Amount = model.Price;
            m.Minutes = 0;
            m.RightsType = 0;
            m.RightsName = model.Desc;
            result.Data.RightsList.Add(m);

            return result;
        }

        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                if (request.RuleShowType != 2)
                {
                    result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                    result.Message = "优惠类型不符";
                    return result;
                }

                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                //if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                if (!string.IsNullOrWhiteSpace(rightID))
                {
                    // 车场信息校验
                    var park = await parkRepo.ParkExist(request.MallID, request.ParkID);
                    if (park == null)
                    {
                        result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                        result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                        return result;
                    }
                    // 配置信息校验
                    var model = await jdCarCouponRightSetRepo.GetModel(request.MallID, request.ParkID);
                    if (null == model)
                    {
                        result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                        result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                        return result;
                    }
                    // 检查金额配置
                    if (model.Price != amount)
                    {
                        result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                        result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                        return result;
                    }
                    // 限制校验
                    var res = await CheckUserLimit(model, request.UID, false, rightID, order.OrderTradeNo, order.PlateNo);
                    if (res.Item1 != 0)
                    {
                        result.Code = res.Item1;
                        result.Message = res.Item2;
                        return result;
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
            finally
            {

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
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID))
                {
                    var model = await jmRightUseInfoRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Deleted).Set(x => x.UpdateExcludeTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    if (null != model)
                    {
                        await RollBackRight(order);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            finally
            {

            }
            return result;
        }


       
    }
}
