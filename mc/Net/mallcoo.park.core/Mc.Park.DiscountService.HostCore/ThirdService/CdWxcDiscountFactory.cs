using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Param;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.HostCore.StandardService;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.HostCore.ThirdService
{
    /// <summary>
    /// 成都华润万象城 测试|10501,正式|10502,深圳华润万象天地 测试|10571，正式|10570-未使用
    /// </summary>
    public class CdWxcDiscountFactory : BasicParkService
    {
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
            //if (request.Mobile == "15511100002")
            //{
            //    request.MallID = 10502;
            //}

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
            //if (request.Mobile == "15511100002")
            //{
            //    request.MallID = 10502;
            //}

            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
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
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
            }
            return result;
        }

    }
}
/*
 GetDiscounts
UseDiscounts

 */
