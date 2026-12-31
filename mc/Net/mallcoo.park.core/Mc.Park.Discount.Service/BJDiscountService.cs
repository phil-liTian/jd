using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class BJDiscountService : BaseDiscountService, IDiscountService
    {
        public BJDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public string apiUrl = "http://m.mallcoo.cn/api/custom/Internal/";

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            string RuleName = "任意消费优惠";
            string name = "免2小时停车费";
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = RuleName;
            result.Data.ShowType = 0;
            result.Data.Checked = true;

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            DiscountService.ContractModel.ResponseModel<ParkExternCall> res = new DiscountService.ContractModel.ResponseModel<ParkExternCall>();

            try
            {
                var method = string.Format("{0}GetThirdPartyDiscount", apiUrl);
                var queryModel = new QueryModel()
                {
                    MallID = request.MallID,
                    CardID = request.RefID,
                    Mobile = request.Mobile,
                    UID = request.UID,
                };
                var temp = await ParkServiceProxy.Request(request.MallID, method, method, Newtonsoft.Json.JsonConvert.SerializeObject(queryModel), "application/json;charset=utf-8", "POST", "车场BJ优惠查询", null);
                var response = Newtonsoft.Json.JsonConvert.DeserializeObject<QueryRe>(temp.Response);
                if(response.m == 1)
                {
                    result.Data.IsShow = true;//展示
                    result.Data.Status = true;
                    RightsModel m = new RightsModel();
                    m.OrderRecord = request.OrderRecord;
                    m.RightsID = response.d.DeduIds + "$" + response.d.PosID;
                    m.RightsName = name;
                    m.RightsType = 1;
                    m.Amount = 0;
                    m.Minutes = 120;
                    result.Data.RightsList.Add(m);
                }
                //else
                //{
                //    result.Data.IsShow = true;//展示
                //    result.Data.Status = true;
                //    RightsModel m = new RightsModel();
                //    m.OrderRecord = request.OrderRecord;
                //    m.RightsName = name;
                //    m.RightsID = "20190402";
                //    m.RightsType = 1;
                //    m.Amount = 0;
                //    m.Minutes = 120;
                //    result.Data.RightsList.Add(m);
                //}

            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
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
                    DiscountService.ContractModel.ResponseModel<ParkExternCall> res = new DiscountService.ContractModel.ResponseModel<ParkExternCall>();

                    try
                    {
                        var method = string.Format("{0}VerifyThirdPartyDiscount", apiUrl);
                        var model = new UseModel()
                        {
                            MallID = request.MallID,
                            CardID = request.RefID,
                            DeduIds = rightID.Split('$')[0],
                            PosID = rightID.Split('$').Length > 1 ? rightID.Split('$')[1] :"",
                        };
                        var temp = await ParkServiceProxy.Request(request.MallID, method, method, Newtonsoft.Json.JsonConvert.SerializeObject(model), "application/json;charset=utf-8", "POST", "车场BJ优惠查询", null);
                        var response = Newtonsoft.Json.JsonConvert.DeserializeObject<QueryRe>(temp.Response);
                        if (response.m != 1)
                        {
                            result.Code = Code.CodeEnum.AllowanceRecordNotExist.GetValue();
                            result.Message = Code.CodeEnum.AllowanceRecordNotExist.GetDesc();
                            return result;
                        }
                    }
                    catch (Exception e)
                    {
                        result.Code = CodeEnum.Error.GetValue();
                        result.Message = CodeEnum.Error.GetDesc();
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
            return result;
        }

        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            result.Message = "无需回滚";
            return result;
        }
    }

    #region
    class QueryModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
    }

    class UseModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 优惠ID
        /// </summary>
        public string DeduIds { get; set; }

        /// <summary>
        /// pos机
        /// </summary>
        public string PosID { get; set; }

    }


    class QueryReMode
    {
        /// <summary>
        /// 优惠ID
        /// </summary>
        public string DeduIds { get; set; }

        /// <summary>
        /// 支付数组
        /// </summary>
        public string Payments { get; set; }

        /// <summary>
        /// 优惠金额 （分）
        /// </summary>
        public double DeduAmount { get; set; }

        /// <summary>
        /// 优惠时长（分钟）
        /// </summary>
        public double DeduMinutes { get; set; }

        /// <summary>
        /// 优惠信息 限长20个汉字
        /// </summary>
        public string DeduInfo { get; set; }

        /// <summary>
        /// 提示信息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// posid
        /// </summary>
        public string PosID { get; set; }
    }

    class QueryRe
    {
        public int m { get; set; }

        public QueryReMode d { get; set; }

        public string e { get; set; }
    }
    #endregion
}
