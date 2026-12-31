using Mallcoo.XmlConfigHelper;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Param;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 龙湖天街
    /// </summary>
    [ParameterCheck(false)]
    public class LhtjDiscountService : BaseDiscountService, IDiscountService
    {
        public LhtjDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public long storeId {
            get {
                    long sid = 0;
                if (!long.TryParse(MallID.GetConfig("Lh_StoreID"), out sid)){
                    sid = 132;
                }
                return sid;
            }
        } 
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
            result.Data.ShowType = 2;
            result.Data.Status = true;

            //request.RefID = "1197870";
            if (request == null || string.IsNullOrEmpty(request.RefID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            try
            {
                var argss = new
                {
                    CheckMemberType = 1,
                    CheckMemberKey = request.RefID,
                    ClientSystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    StoreID = storeId,
                    CouponStatus = 1,
                    CouponType = 3
                };
                AnyParam para = new AnyParam()
                {
                    Method = "GetMemberCouponList",
                    //一会儿再修改字段值来获取
                    Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(argss) },
                    MallID = MallID
                };
                var parkCouponList = MallCardOutSideHelper.AnyMallCard(para);
                if (parkCouponList.Code == 1)
                {
                    var contentJO = JObject.Parse(parkCouponList.Data);
                    //if ((int)contentJO["Result"] == 1)
                    //{
                        JArray contentJA = (JArray)contentJO["Coupons"];
                        if (contentJA?.Count > 0)
                        {
                            foreach (var item in contentJA)
                            {
                                RightsModel m = new RightsModel();
                                m.OrderRecord = request.OrderRecord;
                                m.RightsID = (string)item["CouponCode"];//奖赏编号
                                m.RightsType = 0;//停车计费类型 1小时，2金额
                                m.Amount = (int)item["Cash"] * 100;//免费停车金额 元
                                m.Minutes = 0;//免费停车小时数
                                m.RightsName = (string)item["CouponName"];//奖赏名称
                                result.Data.RightsList.Add(m);
                            }
                        }
                    //}
                    //else
                    //{
                    //    result.Code = CodeEnum.Fail.GetValue();
                    //    result.Message = (string)contentJO["msg"];
                    //}
                }
                else
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = CodeEnum.Error.GetDesc();
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
            }
            result.Data.IsShow = result.Data.RightsList.Count > 0;
            result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无券可用";
            result.Data.PanelTips = "";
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

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            try
            {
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
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    var argss = new
                    {
                        CheckMemberType = 1,
                        CheckMemberKey = order.MemberInfo.CardID,
                        ClientSystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        StoreID = storeId,
                        CouponCode = rightID,
                        ExchangeQty = 1
                    };

                    AnyParam para = new AnyParam()
                    {
                        Method = "ExchangeCoupon",
                        //一会儿再修改字段值来获取
                        Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(argss) },
                        MallID = MallID
                    };
                    var parkCouponList = MallCardOutSideHelper.AnyMallCard(para);
                    if (parkCouponList.Code != 1)
                    {
                        result.Code = CodeEnum.Error.GetValue();
                        result.Message = CodeEnum.Error.GetDesc() + "|核销失败";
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
