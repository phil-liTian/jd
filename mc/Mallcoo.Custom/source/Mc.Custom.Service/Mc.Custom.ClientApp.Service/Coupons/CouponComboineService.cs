using Mc.Custom.ClientApp.Repository.Coupon.CouponComboine;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponComboine;
using Mc.Custom.Entity.Coupons.Comboine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Coupons
{
    public class CouponComboineService
    {
        CouponComboineConfigRepo configRepo => MongoDB.Repository.RepositoryContainer.Resolve<CouponComboineConfigRepo>();
        CouponComboineOrderRepo orderRepo => MongoDB.Repository.RepositoryContainer.Resolve<CouponComboineOrderRepo>();
        CommonService commonService => new CommonService();
        /// <summary>
        /// 券组合检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CouponComboineUseCheckResponse> UseCheck(CouponComboineUseCheckRequest request)
        {
            var res = new CouponComboineUseCheckResponse() { Code = 0, Message = "无有效抵扣活动" };
            //Check会员
            var mallcardAndUserRes = await commonService.GetMallCardAndUser(request.MallID, request.CardNo, true, false);
            if (mallcardAndUserRes.Item1 == false)
            {
                if (mallcardAndUserRes.Item3.Code == 1 && mallcardAndUserRes.Item2 != null)
                {
                    res.Code = mallcardAndUserRes.Item2.Code;
                    res.Message = mallcardAndUserRes.Item2.Message;
                }
                else
                {
                    res.Code = mallcardAndUserRes.Item3.Code;
                    res.Message = mallcardAndUserRes.Item3.Message;
                }
                return res;
            }

            var mallcardRes = mallcardAndUserRes.Item3;

            //Check历史订单
            var oldOrder = await orderRepo.GetAsync(o => o.MallID == request.MallID && o.ShopId == request.ShopId && o.TradeSerialNo == request.TradeSerialNo && o.TradeTime == request.TradeTime && o.Amount == request.Amount && (o.Status == Enum.Coupons.CouponComboine.OrderStatus.Success || o.Status == Enum.Coupons.CouponComboine.OrderStatus.Return));
            if (oldOrder != null)
            {
                res.Data = new CouponComboineUseCheckResponseModel();
                if (oldOrder.Status == Enum.Coupons.CouponComboine.OrderStatus.Success)
                {
                    res.Code = 8;
                    res.Data.ReduceMoney = oldOrder.PromotionTotal;
                    res.Message = "该笔消费已存在";
                }
                if (oldOrder.Status == Enum.Coupons.CouponComboine.OrderStatus.Return)
                {
                    res.Code = 3;
                    res.Data.ReduceMoney = oldOrder.PromotionTotal;
                    res.Message = "该笔消费已退单";
                }
                return res;
            }

            //Check券
            var couponCheckRes = await CouponCheck(request.MallID, mallcardRes.Data.UID, mallcardRes.Data.Mobile, request.ShopId, request.CouponInfoList.Select(o => o.VCode).ToList());
            if (couponCheckRes.Item1 == false)
            {
                return res;
            }

            var configs = await configRepo.GetConfigsByConsume(request.MallID, request.ShopId, request.CouponInfoList.Select(o => o.CouponRuleNo));
            if (configs != null && configs.Count > 0)
            {
                foreach (var config in configs)
                {
                    //计算抵扣规则
                    var promorion = ComboineCheck(request.Amount, request.CouponInfoList.GroupBy(o => o.CouponRuleNo).ToDictionary(o => o.Key, o => o.Count()), config);
                    if (promorion.Item1 == false)
                    {
                        return res;
                    }
                    else
                    {
                        res.Code = 1;
                        res.Data = new CouponComboineUseCheckResponseModel()
                        {
                            RuleId = config.ID,
                            ReduceMoney = promorion.Item2,
                        };
                        return res;
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 券组合 - 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CouponComboineUseResponse> Use(CouponComboineUseRequest request)
        {
            var res = new CouponComboineUseResponse() { Code = 0, Message = "无有效抵扣活动" };
            //Check会员
            var mallcardAndUserRes = await commonService.GetMallCardAndUser(request.MallID, request.CardNo, true, false);
            if (mallcardAndUserRes.Item1 == false)
            {
                if (mallcardAndUserRes.Item3.Code == 1 && mallcardAndUserRes.Item2 != null)
                {
                    res.Code = mallcardAndUserRes.Item2.Code;
                    res.Message = mallcardAndUserRes.Item2.Message;
                }
                else
                {
                    res.Code = mallcardAndUserRes.Item3.Code;
                    res.Message = mallcardAndUserRes.Item3.Message;
                }
                return res;
            }
            var userRes = mallcardAndUserRes.Item2;
            var mallcardRes = mallcardAndUserRes.Item3;

            //Check历史订单
            var oldOrder = await orderRepo.GetAsync(o => o.MallID == request.MallID && o.ShopId == request.ShopId && o.TradeSerialNo == request.TradeSerialNo && o.TradeTime == request.TradeTime && o.Amount == request.Amount && (o.Status == Enum.Coupons.CouponComboine.OrderStatus.Success || o.Status == Enum.Coupons.CouponComboine.OrderStatus.Return));
            if (oldOrder != null)
            {
                res.Data = new CouponComboineUseResponseModel();
                if (oldOrder.Status == Enum.Coupons.CouponComboine.OrderStatus.Success)
                {
                    res.Code = 1;
                    res.Data.ReduceMoney = oldOrder.PromotionTotal;
                }
                if (oldOrder.Status == Enum.Coupons.CouponComboine.OrderStatus.Return)
                {
                    res.Code = 3;
                    res.Data.ReduceMoney = oldOrder.PromotionTotal;
                    res.Message = "该笔消费已退单";
                }
                return res;
            }

            //Check券
            var couponCheckRes = await CouponCheck(request.MallID, mallcardRes.Data.UID, mallcardRes.Data.Mobile, request.ShopId, request.CouponInfoList.Select(o => o.VCode).ToList());
            if (couponCheckRes.Item1 == false)
            {
                return res;
            }
            var couponDic = couponCheckRes.Item2;

            var config = await configRepo.GetConfigById(request.MallID, request.RuleId);
            if (config == null)
            {
                return res;
            }
            //计算抵扣规则
            var promorion = ComboineCheck(request.Amount, request.CouponInfoList.GroupBy(o => o.CouponRuleNo).ToDictionary(o => o.Key, o => o.Count()), config);
            if (promorion.Item1 == false)
            {
                return res;
            }
            else
            {
                //核销券
                var couponUseTradeSerialNo = $"TradeSerialNo-{request.TradeSerialNo}";
                var couponUseOrderNo = $"OrderNo-{request.TradeSerialNo}";
                var couponCount = request.CouponInfoList.Count;

                //记录核销结果
                var couponComboineOrder = new CouponComboineOrder()
                {
                    MallID = request.MallID,
                    UID = mallcardRes.Data.UID,
                    Mobile = mallcardRes.Data.Mobile,
                    CardNo = mallcardRes.Data.CardNo,
                    ShopId = request.ShopId,

                    CouponComboineConfigId = config.ID,

                    Amount = request.Amount,
                    TradeTime = request.TradeTime,
                    TradeSerialNo = request.TradeSerialNo,
                    CouponCount = couponCount,

                    CouponUseOrderNo = couponUseOrderNo,
                    CouponUseTradeSerialNo = couponUseTradeSerialNo,
                    UseTime = DateTime.Now,

                    PromotionTotal = promorion.Item2,
                };

                var couponUseRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.BatchUseCoupon_CanNotUsePark_OP(new Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI.BatchUseCouponParam()
                {
                    MallID = request.MallID,
                    McShopID = request.ShopId,
                    IsAllSuccess = true,
                    OperatorName = request.AppName,
                    OperatorID = request.AppID,
                    Verification = CouponCenter.Enum.VerificationType.ShopVerification,

                    OrderNo = couponUseOrderNo,
                    TradeSerialNo = couponUseTradeSerialNo,
                    UseInfoList = request.CouponInfoList.Select(o => new Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI.BatchUseCoupon_In { VCode = o.VCode }).ToList(),
                });

                couponComboineOrder.CouponUseCode = (int)couponUseRes.Code;
                couponComboineOrder.CouponUseMessage = couponUseRes.Message;

                if (couponUseRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    couponComboineOrder.Status = Enum.Coupons.CouponComboine.OrderStatus.Success;

                    //增加核销券列表
                    couponComboineOrder.CouponInfoList = couponDic.Values.ToList();

                    res.Code = 1;
                    res.Data = new CouponComboineUseResponseModel()
                    {
                        ReduceMoney = promorion.Item2,
                    };
                }
                else
                {
                    couponComboineOrder.Status = Enum.Coupons.CouponComboine.OrderStatus.Fail;
                    ////撤销核销

                    //var cancelVerifiRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
                    //{
                    //    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.OpenPlatform,
                    //    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Other,
                    //    ChangePeople = request.AppName,
                    //    ChangePeopleID = request.AppID,
                    //    CouponInfoList = request.CouponInfoList.Select(o => new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam()
                    //    {
                    //        CancelDesc = "代金券组合核销失败",
                    //        CancelTypeList = new List<CouponCenter.Enum.CancelType>() { CouponCenter.Enum.CancelType.Orther },
                    //        MallID = request.MallID,
                    //        ShopID = request.ShopId,
                    //        UserID = mallcardRes.Data.UID,
                    //        VCode = o.VCode,
                    //    }).ToList()
                    //});
                    //if (cancelVerifiRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    //{
                    //    res.Code = 0;
                    //    res.Message = "券撤销核销失败";
                    //}

                    res.Code = 0;
                    res.Message = "券核销失败";
                }

                couponComboineOrder.CreateTime = DateTime.Now;
                //保存订单
                await orderRepo.InsertAsync(couponComboineOrder);

                return res;
            }
        }

        //public async Task ReturnCheck()
        //{

        //}
        /// <summary>
        /// 退单接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel> ReturnExecute(CouponComboineUseRequest request)
        {
            await orderRepo.ChangeStatus(o => o.MallID == request.MallID && o.UID == request.UID && o.ShopId == request.ShopId && o.TradeSerialNo == request.TradeSerialNo && o.TradeTime == request.TradeTime && o.Amount == request.Amount, Enum.Coupons.CouponComboine.OrderStatus.Return);
            return new ContractModel.ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 检查券
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="shopId"></param>
        /// <param name="vCodes"></param>
        /// <returns></returns>
        private async Task<Tuple<bool, Dictionary<string, CouponComboineOrderCVRItemModel>>> CouponCheck(long mallId, long uid, string mobile, long shopId, IList<string> vCodes)
        {
            //查券并发数
            int threads = 2;

            #region 使用券核销检查接口
            for (int i = 0; i < vCodes.Count(); i += threads)
            {
                var tasks = new List<Task<Coupon.API.ContractModel.APIResponse<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckVCodeModel>>>();
                var _vcodes = new string[threads];
                for (int j = 0; j < threads; j++)
                {
                    var vcode = vCodes[i + j];
                    _vcodes[j] = vcode;
                    var checkRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CheckVCode(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckVCodeParam()
                    {
                        MallID = mallId,
                        ShopID = shopId,
                        VCode = vcode,
                    });
                    tasks.Add(checkRes);
                }
                await Task.WhenAll(tasks);
                for (int j = 0; j < tasks.Count; j++)
                {
                    var result = tasks[j].Result;
                    if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        var couponCheckRes = result.Data.CouponInfos.FirstOrDefault(o => o.VCode == _vcodes[j]);
                        if (couponCheckRes == null || couponCheckRes.CurrentState == false)
                        {
                            //不可用，终止
                            return new Tuple<bool, Dictionary<string, CouponComboineOrderCVRItemModel>>(false, null);
                        }
                    }
                    else
                    {
                        //检查失败，终止
                        return new Tuple<bool, Dictionary<string, CouponComboineOrderCVRItemModel>>(false, null);
                    }
                }
            }
            #endregion

            var couponDic = new Dictionary<string, CouponComboineOrderCVRItemModel>();

            #region 获取券信息
            for (int i = 0; i < vCodes.Count(); i += threads)
            {
                var tasks = new List<Task<Coupon.API.ContractModel.APIResponse<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeModel>>>();
                for (int j = 0; j < threads; j++)
                {
                    var vcode = vCodes[i + j];
                    var couponRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                    {
                        MallID = mallId,
                        VCode = vcode,
                    });
                    tasks.Add(couponRes);
                }
                await Task.WhenAll(tasks);
                for (int j = 0; j < tasks.Count; j++)
                {
                    var result = tasks[j].Result;
                    if (result.Code == Coupon.API.ClientCode.APIClientCode.Success && result.Data != null)
                    {
                        couponDic.Add(result.Data.VCode, new CouponComboineOrderCVRItemModel()
                        {
                            CouponRuleNo = result.Data.CouponRuleNo,
                            VCode = result.Data.VCode,
                            Name = result.Data.Name,
                            ReduceMoney = Convert.ToDecimal(result.Data.ReduceMoney ?? 0),
                        });
                    }
                    else
                    {
                        //检查失败，终止
                        return new Tuple<bool, Dictionary<string, CouponComboineOrderCVRItemModel>>(false, null);
                    }
                }
            }
            #endregion

            return new Tuple<bool, Dictionary<string, CouponComboineOrderCVRItemModel>>(true, couponDic);
        }

        private Tuple<bool, decimal> ComboineCheck(decimal amount, Dictionary<string, int> cvrNoDic, CouponComboineConfig config)
        {
            if (config != null && amount > 0 && cvrNoDic.Count > 0)
            {
                //能使用的券规则 包含单种券的使用数量检查
                var useCoupons = config.CouponRuleList.Where(o => cvrNoDic.ContainsKey(o.CVRNo) && cvrNoDic[o.CVRNo] <= o.NumLimit);
                //券规则数匹配
                if (useCoupons != null && useCoupons.Count() > 0 && useCoupons.Count() == cvrNoDic.Count)
                {
                    //总张数检查
                    if (config.IsUseCouponNumLimit == true)
                    {
                        if (cvrNoDic.Values.Sum() > config.UseCouponNumLimit)
                        {
                            return new Tuple<bool, decimal>(false, 0);
                        }
                    }
                    //计算总优惠金额
                    var promotionTotal = (from cvr in useCoupons
                                          let promotion = cvr.ReduceMoney * cvrNoDic[cvr.CVRNo]
                                          select promotion).Sum();
                    //总优惠金额检查
                    if (config.IsPromotionLimit == true)
                    {
                        if (promotionTotal > config.PromotionLimit)
                        {
                            return new Tuple<bool, decimal>(false, 0);
                        }
                    }
                    switch (config.ComboineType)
                    {
                        //叠加
                        case Enum.Coupons.CouponComboine.ComboineType.Superimposed:
                            //只需判断消费金额是否大于等于券规则需求最高金额
                            if (amount >= useCoupons.Select(o => o.Deductible).Max())
                            {
                                return new Tuple<bool, decimal>(true, promotionTotal);
                            }
                            break;
                        //累加
                        case Enum.Coupons.CouponComboine.ComboineType.Accumulation:
                            if (amount >= useCoupons.Sum(o => o.Deductible))
                            {
                                return new Tuple<bool, decimal>(true, promotionTotal);
                            }
                            break;
                    }
                }
            }
            return new Tuple<bool, decimal>(false, 0);
        }
    }
}
