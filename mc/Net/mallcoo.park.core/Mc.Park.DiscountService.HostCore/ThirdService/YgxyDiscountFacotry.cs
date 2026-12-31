using Mc.Mall.Code;
using Mc.MallCardHelper;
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
    /// 阳光新业 212-未使用
    /// </summary>
    public class YgxyDiscountFacotry : BasicParkService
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
            //    request.MallID = 212;
            //}

            if (string.IsNullOrWhiteSpace(request.RefID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            try
            {
                var calcVipParkFreeAny = MallCardOutSideHelper.Any(request.MallID, "CalcVipParkFree", new List<string>() { request.RefID });
                if (calcVipParkFreeAny.m == 1)
                {
                    result.Data.IsShow = true;
                    RightsModel m = new RightsModel();
                    m.OrderRecord = request.OrderRecord;
                    m.RightsID = calcVipParkFreeAny.d.Response.GetXmlString("serverbillids");//权益编号
                    m.RightsType = 1;//停车计费类型
                    m.Amount = 0;//免费停车金额 元
                    m.Minutes = int.Parse(calcVipParkFreeAny.d.Response.GetXmlElementText("VipTypeFree", true)) * 60
                        + int.Parse(calcVipParkFreeAny.d.Response.GetXmlElementText("SaleFree", true)) * 60;//免费停车小时数
                    m.RightsName = calcVipParkFreeAny.d.Response.GetXmlElementText("Hello", true);//权益名称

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
                    result.Message = calcVipParkFreeAny._e;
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
            //    request.MallID = 212;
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
                    var payments = string.Format("<BillPayment><PayTypeCode>{0}</PayTypeCode><PayMoney>{1}</PayMoney></BillPayment>", order.PayType.GetValue(), order.OrderPrice);
                    var calcVipParkFreeAny = MallCardOutSideHelper.Any(request.MallID, "MarkVipSalePark", new List<string>()
                    {
                            order.MemberInfo.CardID,
                            order.PlateNo,
                            order.ParkingMinutes.ToString(),
                            order.EntryTime,
                            order.PayTime.HasValue ?order.PayTime.Value.ToString("yyyy-MM-dd") :DateTime.Now.ToString("yyyy-MM-dd"),
                            order.Bonus.ToString(),
                            "0.0",
                            "0.0",
                            rightModel.RightsID,
                            payments
                    });
                    if (calcVipParkFreeAny.m != 1)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = calcVipParkFreeAny._e;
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
