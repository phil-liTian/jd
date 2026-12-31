using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Param;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 万象城
    /// </summary>
    [ParameterCheck(true)]
    public class WxcDiscountService : BaseDiscountService, IDiscountService
    {
        public WxcDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 查询优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 0;
            result.Data.Status = true;

            if (request.Mobile == "15901996270")
            {
                //request.RefID = "1-1B8-1922";// "1-4P505A";
            }
            if (string.IsNullOrWhiteSpace(request.RefID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            try
            {
                var calcVipParkFree = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                {
                    Method = "CalcVipParkFree",
                    //一会儿再修改字段值来获取
                    Args = new List<string>() { request.RefID, request.NeedPayAmount.ToString() },
                    MallID = request.MallID
                });

                if (calcVipParkFree.Code == 1)
                {
                    JObject JO = JObject.Parse(calcVipParkFree.Data);

                    result.Data.IsShow = true;
                    RightsModel m = new RightsModel();
                    m.OrderRecord = request.OrderRecord;
                    m.RightsID = (string)JO["RETURN_DATA"]["CampId"];//权益编号
                    m.RightsType = 0;//停车计费类型
                    m.Amount = (int)JO["RETURN_DATA"]["BenefitAmt"] * 100;//免费停车金额 元
                    m.Minutes = 0;//免费停车小时数
                    m.RightsName = (string)JO["RETURN_DATA"]["CampName"];//权益名称

                    if (m.RightsName != null && m.RightsName.Length > 20)
                        m.RightsName = m.RightsName.Substring(0, 20);

                    if (m.Amount > 0 || m.Minutes > 0)
                    {
                        result.Data.RightsList.Add(m);
                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = calcVipParkFree.Message;
                }

            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
            }

            return result;
        }

        /// <summary>
        /// 核销优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            result.Data = new DeductRightsModel();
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
                if ( request.Mobile == "15901996270")
                {
                    //order.MemberInfo.CardID = "1-4P505A";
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
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    AnyParam para = new AnyParam()
                    {
                        Method = "MarkVipSalePark",
                        Args = new List<string>() { order.MemberInfo.CardID, order.OrderTradeNo, order.ParkingFee.ToString() },
                        MallID = request.MallID
                    };
                    var calcVipParkFree = MallCardOutSideHelper.AnyMallCard(para);

                    //var calcVipParkFree = MallCardOutSideHelper.Any(mallID, "CalcVipParkFree", new List<string>() { cardID, parkingFee });

                    if (calcVipParkFree.Code != 1)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = calcVipParkFree.Message;
                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = CodeEnum.Fail.GetDesc();
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
            }
            return result;
        }

        /// <summary>
        /// 回滚权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
