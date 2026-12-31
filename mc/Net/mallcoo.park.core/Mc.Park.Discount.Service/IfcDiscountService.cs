using Mallcoo.XmlConfigHelper;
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
    /// 国金IFC 正式|10164 测试|10165
    /// </summary>
    [ParameterCheck(true)]
    public class IfcDiscountService : BaseDiscountService, IDiscountService
    {
        public IfcDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; } //= { 10165, 10164 };
        ConcurrentDictionary<long, string[]> company_tokenDic = new ConcurrentDictionary<long, string[]>();
        string company = "";
        string token = "";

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

            if (request == null || string.IsNullOrWhiteSpace(request.Mobile) || string.IsNullOrEmpty(request.ExtendFields))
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
                Init(request.MallID);

                var joPars = JObject.Parse(request.ExtendFields);
                AnyParam para = new AnyParam()
                {
                    Method = "QueryAvailableCoupons",
                    Args = new List<string>() {
                                (string)joPars["PlateNo"],//"桂B12345",
                                company,//"1000353",//company
                                 (string)joPars["FeeId"],//"52922391",//
                                 park.ParkCode,//"1000443",//parkId
                                token,//"1418905074084E5A95B7B080A7551696",//token
                                ""
                            },
                    MallID = request.MallID
                };
                var parkCouponList = MallCardOutSideHelper.AnyMallCard(para);
                if (parkCouponList.Code == 1)
                {
                    var contentJO = JObject.Parse(parkCouponList.Data);
                    if ((int)contentJO["code"] == 200)
                    {
                        JArray contentJA = (JArray)contentJO["data"];
                        if (contentJA?.Count > 0)
                        {
                            foreach (var item in contentJA)
                            {
                                if ((string)item["FStatusName"] != "未使用")
                                    continue;

                                RightsModel m = new RightsModel();
                                m.OrderRecord = request.OrderRecord;
                                m.RightsID = (string)item["FID"];//奖赏编号
                                m.RightsType = 0;//停车计费类型 1小时，2金额
                                m.Amount = (int)item["FValue"] * 100;//免费停车金额 元
                                m.Minutes = 0;//免费停车小时数
                                m.RightsName = (string)item["FTypeName"];//奖赏名称
                                result.Data.RightsList.Add(m);
                            }
                        }
                    }
                    else
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = (string)contentJO["msg"];
                    }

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
            result.Data.PanelTips = "";// park.CouponLimitType == 1 ? "每日可使用" + park.CouponUseNumber + "张停车券" : "";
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

            if (request == null || string.IsNullOrWhiteSpace(request.Mobile))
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
                    Init(request.MallID);

                    string[] codelist = rightID.Split(',');
                    for (int i = 0; i < codelist.Length; i = i + 2)
                    {
                        string item = codelist[i];
                        string itemvalue = codelist[i + 1];
                        long parkcode = 0; long parkcodevalue = 0;
                        if (!long.TryParse(item, out parkcode) || !long.TryParse(itemvalue, out parkcodevalue))
                        {
                            //string desc = string.Format("业务系统--->交易号为:{0}的订单核销停车券失败,券码为{1},券码价值为{2},券码或券码价值不为整数", order.OrderTradeNo, item, itemvalue);
                            //ParkFeeOrderLog log = new ParkFeeOrderLog(order.OrderTradeNo, desc);
                            //await parkFeeOrderLogRepo.InsertAsync(log);
                            result.Code = CodeEnum.Error.GetValue();
                            result.Message = CodeEnum.Error.GetDesc() + "|券码或价值数据出错" + item + "|" + itemvalue;
                            return result;
                        }
                        //try
                        //{
                        AnyParam para = new AnyParam()
                        {
                            Method = "UpdateCouponDisable",
                            Args = new List<string>() {
                                        parkcode.ToString(),
                                        order.PlateNo,//"桂B12345",
                                        company,//"1000353",//company
                                        order.FeeID,//"20180622141438838-1000443-A22FHB",
                                        parkcodevalue.ToString(),
                                        token,//token
                                        ""
                                        },
                            MallID = order.MallID
                        };
                        var parkCouponList = MallCardOutSideHelper.AnyMallCard(para);
                        if (parkCouponList.Code != 1)
                        {
                            result.Code = CodeEnum.Error.GetValue();
                            result.Message = CodeEnum.Error.GetDesc() + "|券核销失败" + item + "|" + itemvalue;
                            return result;

                            //string desc = string.Format("业务系统--->交易号为:{0}的订单核销停车券成功,券码为{1}", order.OrderTradeNo, item);
                            //ParkFeeOrderLog log = new ParkFeeOrderLog(order.OrderTradeNo, desc);
                            //await parkFeeOrderLogRepo.InsertAsync(log);
                        }
                        else
                        {
                            //string desc = string.Format("业务系统--->交易号为:{0}的订单核销停车券失败,券码为{1},失败原因：{2}", order.OrderTradeNo, item, parkCouponList.Message);
                            //ParkFeeOrderLog log = new ParkFeeOrderLog(order.OrderTradeNo, desc);
                            //await parkFeeOrderLogRepo.InsertAsync(log);
                        }
                        //}
                        //catch (Exception ex)
                        //{
                        //    string desc = string.Format("业务系统--->交易号为:{0}的订单核销停车券失败,券码为{1},失败原因：{2}", order.OrderTradeNo, item, ex.Message);
                        //    ParkFeeOrderLog log = new ParkFeeOrderLog(order.OrderTradeNo, desc);
                        //    await parkFeeOrderLogRepo.InsertAsync(log);
                        //}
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

        private void Init(long mid)
        {
            if (company_tokenDic.ContainsKey(mid))
            {
                company = company_tokenDic[mid][0];
                token = company_tokenDic[mid][1];
            }
            else
            {
                company = mid.GetDefaultConfig("gj_company", "1000282");
                token = mid.GetDefaultConfig("gj_token", "1418905074084E5A95B7B080A7551696");
                company_tokenDic[mid] = new string[] { company, token };
            }
        }
    }
}
