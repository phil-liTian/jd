using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.Discount.Service;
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

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 环球港 10057|正式；七宝万科 10345|正式   目前只支持免密 (已上线)
    /// </summary>
    [ParameterCheck(false)]
    public class HqgDiscountService : BaseDiscountService, IDiscountService
    {
        public HqgDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            //result.Data.DisplayOrder = 11;

            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = "0";
            m.Amount = (int)request.NeedPayAmount;
            m.Minutes = 0;
            m.RightsType = 0;
            result.Data.RightsList.Add(m);

            //if (request.MallID == 10050)//测试代码
            //{
            //    ParkFeeOrderLog orderLog = null;
            //    try
            //    {

            //        string key = request.MallID + "_test_discount_cache";
            //        var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(key);
            //        if (cacheObj == null)
            //        {
            //            cacheObj = new CacheEntity.ParkLoginToken_CE(request.MallID, key, "discount test redis");
            //            await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(2));
            //            orderLog = new ParkFeeOrderLog(DateTime.Now.ToString("yyyyMMddHHmmss") + "_discount1", Newtonsoft.Json.JsonConvert.SerializeObject(request));
            //            await new ParkFeeOrderLogRepo().InsertAsync(orderLog);
            //        }
            //        else
            //        {
            //            orderLog = new ParkFeeOrderLog(DateTime.Now.ToString("yyyyMMddHHmmss") + "_discount2", Newtonsoft.Json.JsonConvert.SerializeObject(request) + "|" + Newtonsoft.Json.JsonConvert.SerializeObject(cacheObj));
            //            await new ParkFeeOrderLogRepo().InsertAsync(orderLog);
            //        }

            //        result.Data.IsShow = true;
            //    }
            //    catch (Exception ex)
            //    {
            //        orderLog = new ParkFeeOrderLog(DateTime.Now.ToString("yyyyMMddHHmmss") + "_discount3", Newtonsoft.Json.JsonConvert.SerializeObject(request) + "|" + ex.Message + "|" + ex.StackTrace);
            //        await new ParkFeeOrderLogRepo().InsertAsync(orderLog);
            //        result.Data.IsShow = false;
            //    }
            //}
            return result;
        }

        /// <summary>
        /// 核销积分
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
                    BonusPostResponse bonusPostResponse = null;
                    if (order.PayChannel == 2)
                    {
                        bonusPostResponse = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                        {
                            MallID = order.MallID,
                            UserID = order.UID,
                            BonusAction = ClientUser.Enum.BonusAction.ParkFeeMianmi_Redu,
                            Cost = (double)((decimal)amount / (decimal)100.0),
                            RefID = order.OrderTradeNo,
                            Other = "{\"CarNo\":\"" + order.PlateNo + "\"}",
                            IsAsynchronous = true,
                        });
                    }
                    else
                    {
                        //不支持
                        result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                        result.Message = "不支持主动核销";
                        return result;
                    }
                    if (bonusPostResponse.Code != 1)
                    {
                        result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                        result.Message = "积分核销失败";
                        return result;
                    }
                    result.Data.RightsID = bonusPostResponse.Data != null ? bonusPostResponse.Data.Park_Bonus.ToString() : "0";
                    await parkBonusLogRepo.InsertAsync(new ParkBonusLog(order.MallID, order.ParkID, order.UID, order.OpenId, double.Parse(rightID)));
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

        /// <summary>
        /// 回滚积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                if (request.DeductStates == 2)
                {
                    result.Message = "积分超时核销状态的不回滚";
                    return result;
                }

                order = await parkFeeOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                //if (request.Bonus > 0)
                {
                    var bonusRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.BonusRollbackAsync(new BonusRollbackRequest()
                    {
                        MallID = order.MallID,
                        UID = order.UID,
                        BonusAction = ClientUser.Enum.BonusAction.ParkFeeMianmi_Redu_Return,
                        TradeSerialNo = order.OrderTradeNo,
                    });

                    if (bonusRes.Code == 1)
                    {
                        await parkBonusLogRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.Bonus == double.Parse(rightModel.RightsID));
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
    }
}
