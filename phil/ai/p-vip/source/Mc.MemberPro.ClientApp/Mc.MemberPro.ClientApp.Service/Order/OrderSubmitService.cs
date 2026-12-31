using Mc.MemberPro.Business;
using Mc.MemberPro.ClientApp.Repository;
using Mc.MemberPro.ClientApp.Service.General;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.ClientApp.Order;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Mc.MemberPro.Enum.Member;
using Mc.MemberPro.ClientApp.Service.Redis;
using Mc.MemberPro.ContractModel.ClientApp;
using Mc.Util;
using Newtonsoft.Json;
using Mc.MemberPro.ContractModel.MP.Config;

namespace Mc.MemberPro.ClientApp.Service
{
    /// <summary>
    /// 确认订单 service
    /// </summary>
    public class OrderSubmitService
    {

        #region 初始化
        /// <summary>
        /// 订单 - 异步仓储
        /// </summary>
        private readonly OrderRepositoryAsync OrderRepAsync;
        /// <summary>
        /// 付费会员配置 - 异步仓储
        /// </summary>
        private readonly MemberPlusConfigRepositoryAsync MemberProConfigRepAsync;
        /// <summary>
        /// 付费会员 - 异步仓储
        /// </summary>
        private readonly MemberPlusRepositoryAsync MemberPlusRepAsync;

        /// <summary>
        /// 付费会员卡等级 - 异步仓储
        /// </summary>
        private readonly CardLevelRepositoryAsync cardLevelRepAsync;

        /// <summary>
        /// 付费会员价格规格 - 异步仓储
        /// </summary>
        private readonly PriceSpecRepositoryAsync priceSpecRepositoryAsync;

        /// <summary>
        /// 订单流水日志 - 异步仓储
        /// </summary>
        private readonly OrderFlowLogRepositoryAsync OFLogRepoAsync;
        /// <summary>
        /// 订单自动过期任务表 - 异步仓储
        /// </summary>
        private readonly OrderExpireTaskRepositoryAsync OrderExpireTaskRepAsync;
        /// <summary>
        /// 实名认证配置 - 异步仓储
        /// </summary>
        private readonly IdCardAppConfigRepositoryAsync IdCardAppConfigRepAsync;

        /// <summary>
        /// 兑换码明细
        /// </summary>
        private readonly RedeemCodeDetailRepoAsync RedeemCodeDetailRepoAsync;

        /// <summary>
        /// 兑换码生成记录
        /// </summary>
        private readonly RedeemCodeRepoAsync RedeemCodeRepoAsync;

        /// <summary>
        /// 限购记录表
        /// </summary>
        private readonly SaleCountLimitsRecordRepositoryAsync SaleCountLimitsRecordRepAsync;

        /// <summary>
        /// 总限购记录表
        /// </summary>
        private readonly SumSaleLimitsRecordRepositoryAsync SumSaleLimitsRecordRepAsync;

        /// <summary>
        /// 订单领取限制数量变更记录表 - 异步仓储
        /// </summary>
        private readonly OrderLimitCountRecordRepositoryAsync OrderLimitCountRecordRepAsync;

        /// <summary>
        /// 会员权益
        /// </summary>
        private readonly MemberPlusPrivilegeRepositoryAsync MemberPlusPrivilegeRepo;

        /// <summary>
        /// 券回滚任务表
        /// </summary>
        private readonly CouponRollbackTaskRepositoryAsync couponRollbackTaskRepo;

        /// <summary>
        /// 消息授权记录异步仓储
        /// </summary>
        private readonly MsgAuthRecordRepositoryAsync MsgAuthRecordRepAsync;

        private readonly OrderRefundRepository orderRefundRep;

        private readonly VCodeService vCodeService;

        private readonly SerialNumberService serialNumberService;

        private readonly OrderAsync_Redis orderAsync_Redis;


        public OrderSubmitService(OrderRepositoryAsync orderRepositoryAsync, MemberPlusConfigRepositoryAsync memberPlusConfigRepositoryAsync
            , MemberPlusRepositoryAsync memberPlusRepAsync, CardLevelRepositoryAsync cardLevelRepositoryAsync, PriceSpecRepositoryAsync priceSpecRepositoryAsync
            , OrderFlowLogRepositoryAsync orderFlowLogRepositoryAsync, OrderExpireTaskRepositoryAsync orderExpireTaskRepositoryAsync
            , IdCardAppConfigRepositoryAsync idCardAppConfigRepositoryAsync, RedeemCodeDetailRepoAsync redeemCodeDetailRepoAsync
            , RedeemCodeRepoAsync redeemCodeRepoAsync, SaleCountLimitsRecordRepositoryAsync saleCountLimitsRecordRepositoryAsync
            , SumSaleLimitsRecordRepositoryAsync sumSaleLimitsRecordRepositoryAsync, OrderLimitCountRecordRepositoryAsync orderLimitCountRecordRepositoryAsync
            , MemberPlusPrivilegeRepositoryAsync memberPlusPrivilegeRepositoryAsync, CouponRollbackTaskRepositoryAsync couponRollbackTaskRepositoryAsync
            , MsgAuthRecordRepositoryAsync msgAuthRecordRepositoryAsync, OrderRefundRepository orderRefundRepository, VCodeService vCodeService
            , SerialNumberService serialNumberService, OrderAsync_Redis orderAsync_Redis)
        {
            this.OrderRepAsync = orderRepositoryAsync;
            this.MemberProConfigRepAsync = memberPlusConfigRepositoryAsync;
            this.MemberPlusRepAsync = memberPlusRepAsync;
            this.cardLevelRepAsync = cardLevelRepositoryAsync;
            this.priceSpecRepositoryAsync = priceSpecRepositoryAsync;
            this.OFLogRepoAsync = orderFlowLogRepositoryAsync;
            this.OrderExpireTaskRepAsync = orderExpireTaskRepositoryAsync;
            this.IdCardAppConfigRepAsync = idCardAppConfigRepositoryAsync;
            this.RedeemCodeDetailRepoAsync = redeemCodeDetailRepoAsync;
            this.RedeemCodeRepoAsync = redeemCodeRepoAsync;
            this.SaleCountLimitsRecordRepAsync = saleCountLimitsRecordRepositoryAsync;
            this.SumSaleLimitsRecordRepAsync = sumSaleLimitsRecordRepositoryAsync;
            this.OrderLimitCountRecordRepAsync = orderLimitCountRecordRepositoryAsync;
            this.MemberPlusPrivilegeRepo = memberPlusPrivilegeRepositoryAsync;
            this.couponRollbackTaskRepo = couponRollbackTaskRepositoryAsync;
            this.MsgAuthRecordRepAsync = msgAuthRecordRepositoryAsync;
            this.orderRefundRep = orderRefundRepository;
            this.vCodeService = vCodeService;
            this.serialNumberService = serialNumberService;
            this.orderAsync_Redis = orderAsync_Redis;
        }

        #endregion

        #region 提交订单
        /// <summary>
        /// 提交订单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="completePayUrlFormat">支付完成回调url模板</param>
        /// <param name="payExpireMintues">支付单过期时间（单位：分钟）</param>
        /// <returns></returns>
        public async Task<ResponseModel<OrderSubmitModel>> Submit(OrderSubmitRequest request, string completePayUrlFormat, int payExpireMintues)
        {
            ResponseModel<OrderSubmitModel> response = new ResponseModel<OrderSubmitModel>();

            #region 入参验证
            if (request == null || request.MallID <= 0 || request.UserID <= 0 || request.SkuID <= 0
                || request.EnableTime <= DateTime.MinValue || request.ExpireTime <= DateTime.MinValue)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }

            bool isRedeeming = string.IsNullOrEmpty(request.RedeemCode) ? false : true;//是否兑换码提交Flag
            if (!string.IsNullOrEmpty(request.RedeemCode))
            {
                request.RedeemCode = request.RedeemCode.Replace(" ", ""); ;
            }
            #endregion

            var nowTime = DateTime.Now;

            #region   基础数据校验

            #region 用户会员获取及校验
            var checkMallCardResponse = await CheckMallCard(request.MallID, request.UserID);
            if (checkMallCardResponse.Code != (int)CodeEnum.Success)
            {
                response.Code = checkMallCardResponse.Code;
                response.Message = checkMallCardResponse.Message;
                return response;
            }
            UserInfoModel userInfo = checkMallCardResponse.Data;
            #endregion

            #region 获取并验证付费会员配置信息
            var checkMProConfigResponse = await CheckMProConfig(request.MallID, request.SkuID);
            if (checkMProConfigResponse.Code != (int)CodeEnum.Success)
            {
                response.Code = checkMProConfigResponse.Code;
                response.Message = checkMProConfigResponse.Message;
                return response;
            }
            MemberPlusConfig mProConfig = checkMProConfigResponse.Data;
            //未开启券优惠时，禁止选择优惠券使用
            if (!mProConfig.AllowCoupon && request.RightsList != null && request.RightsList.Count > 0)
            {
                response.Code = CodeEnum.ReleasedFailed.GetValue();
                response.Message = "未开启券优惠，无法使用优惠券";
                return response;
            }
            #endregion

            #region 用户付费会员获取及校验
            var checkMemberPlusResponse = await CheckMemberPlus(request.MallID, request.UserID, mProConfig.RebuyDayBeforeExpired, nowTime);
            if (checkMemberPlusResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkMemberPlusResponse.Code;
                response.Message = checkMemberPlusResponse.Message;
                return response;
            }
            MemberPlus memberPlus = checkMemberPlusResponse.Data;
            #endregion

            #region 实名认证 检查
            var checkResponse = await CheckIdentity(request.MallID, request.UserID, request.Keyword, request.IDNumber, request.RealName, request.VCode, memberPlus);
            if (checkResponse.Code != (int)CodeEnum.Success)
            {
                response.Code = checkResponse.Code;
                response.Message = checkResponse.Message;
                return response;
            }
            #endregion

            #region 兑换码兑换时，兑换码相关数据校验
            var checkRedeemCodeDetailResponse = await CheckRedeemDetail(request.MallID, request.RedeemCode, isRedeeming);
            if (checkRedeemCodeDetailResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkRedeemCodeDetailResponse.Code;
                response.Message = checkRedeemCodeDetailResponse.Message;
                return response;
            }
            RedeemCodeDetail redeemCodeDetail = checkRedeemCodeDetailResponse.Data;

            #endregion

            //获取用户当前选中规格 及 实际生成的有效期（Tuple.item1：生效时间，Tuple.item2：过期时间）
            PriceSpec sku = await priceSpecRepositoryAsync.GetAsync(x => x.ID == request.SkuID);

            #region 生成 生效/过期时间 及做比对，确保用户在确认购买页看到的和实际生成的时间一致
            var isExchangeCardLevel = IsExchangeCardLevel(memberPlus, sku);

            Tuple<DateTime, DateTime> tupExpired = MemberProConfigBusiness.GetInstance.CreateExpiredTime(memberPlus?.MemberPlusStatus, memberPlus?.ExpireTime, sku.IndateType, sku.ValidDate, sku.FixedDateBegin, sku.FixedDateEnd, nowTime, isExchangeCardLevel);
            if (tupExpired.Item1.ToShortDateString() != request.EnableTime.ToShortDateString()
                || tupExpired.Item2.ToShortDateString() != request.ExpireTime.ToShortDateString())
            {
                response.Code = CodeEnum.OrderValiDateChanged.GetValue();
                return response;
            }
            #endregion

            #region 当前是否可购买校验
            bool canBuy = await CanBuy(request.MallID, request.UserID);
            if (!canBuy)
            {
                response.Code = CodeEnum.OrderRefundingAndCanNotBuy.GetValue();
                response.Message = CodeEnum.OrderRefundingAndCanNotBuy.GetDesc();
                return response;
            }
            #endregion

            #region 卡等级校验

            var checkCardLevelReponse = await CheckCardLevel(sku, memberPlus);
            if (checkCardLevelReponse.Code != (int)CodeEnum.Success)
            {
                response.Code = checkCardLevelReponse.Code;
                response.Message = checkCardLevelReponse.Message;
                return response;
            }
            CardLevel newCardLevel = checkCardLevelReponse.Data;

            #endregion  

            #region 规格的基础数据校验

            var checkSpecLimitReponse = await CheckSpec(sku, memberPlus, request.MallID, request.UserID, isRedeeming);
            if (checkSpecLimitReponse.Code != (int)CodeEnum.Success)
            {
                response.Code = checkSpecLimitReponse.Code;
                response.Message = checkSpecLimitReponse.Message;
                return response;
            }

            #endregion

            #endregion  

            #region 限制条件校验          

            GetPriceSpecRequest GetPriceSpecRequest = new GetPriceSpecRequest()
            {
                MallID = request.MallID,
                SpecifiedSkuID = request.SkuID,
                CardLevelID = newCardLevel.ID,
                UserID = request.UserID
            };
            var GetPriceSpecModelResponse = await GetPriceSpecByCardLevel(GetPriceSpecRequest);
            if (GetPriceSpecModelResponse.Code != (int)CodeEnum.Success)
            {
                response.Code = GetPriceSpecModelResponse.Code;
                response.Message = GetPriceSpecModelResponse.Message;
                return response;
            }
            GetPriceSpecModel GetPriceSpecModel = GetPriceSpecModelResponse.Data;

            CardLevel oldCardLevel = new CardLevel();
            if (GetPriceSpecModel.OperateType == MemberPlusOperateType.ExchangeCardLevel)
            {
                oldCardLevel = await cardLevelRepAsync.GetByID(memberPlus.CardLevelID);
            }

            var CheckValidSubmitResponse = await CheckValidSubmit(GetPriceSpecModel.OperateType, mProConfig, memberPlus, oldCardLevel,
                GetPriceSpecModel.PriceSpecList.Where(A => A.ID == request.SkuID).FirstOrDefault(), nowTime);
            if (CheckValidSubmitResponse.Code != (int)CodeEnum.Success)
            {
                response.Code = CheckValidSubmitResponse.Code;
                response.Message = CheckValidSubmitResponse.Message;
                return response;
            }
            #endregion

            #region 已支付订单校验

            response = await CheckUnPayOrder(request);
            if (response.Code != (int)CodeEnum.Success)
            {
                return response;
            }

            #endregion

            #region 并发锁（锁住此用户提交订单操作）
            var locked = await orderAsync_Redis.LockeTake(request.UserID);
            if (!locked)
            {
                response.Code = CodeEnum.OrderProcessing.GetValue();
                return response;
            }
            #endregion

            #region 已支付订单校验（重复校验一次）

            response = await CheckUnPayOrder(request);
            if (response.Code != (int)CodeEnum.Success)
            {
                return response;
            }

            #endregion

            #region 完整校验总限购数量
            SumSaleLimitsRecord sumRecord = null;
            if (sku.SumSaleLimit > 0)
            {
                sumRecord = await SumSaleLimitsRecordRepAsync.UpdateGetCount(request.MallID, request.SkuID, sku.SumSaleLimit);
                if (sumRecord == null)
                {
                    response.Code = CodeEnum.CountLimit.GetValue();
                    response.Message = CodeEnum.CountLimit.GetDesc();
                    return response;
                }
            }
            #endregion

            #region 创建订单实体(此时不保存，等券核销成功后再保存，否则需要回滚)
            //创建订单实体
            Order order = await GetOrderEntity(request, GetPriceSpecModel.OperateType, userInfo, sku, memberPlus, isRedeeming, redeemCodeDetail, tupExpired);
            order.ID = await OrderRepAsync.CreateIncIDAsync();
            #endregion

            #region 券核销
            var isUsedCoupon = false; //是否使用了券
            if (!isRedeeming)
            {
                var useCounponRes = await UseCoupons(request, order);
                if (useCounponRes.Code != 1)
                {
                    response.Code = useCounponRes.Code;
                    response.Message = useCounponRes.Message;
                    return response;
                }

                isUsedCoupon = useCounponRes.Data;
            }
            #endregion

            #region 订单状态和价格变更

            ///兑换码购买
            if (isRedeeming)
            {
                order.BuyTheWayType = Enum.BuyTheWayType.CDKey;
                order.PaymentType = Enum.PaymentType.CDKey;
                order.OrderStatus = Enum.OrderStatus.Payed;
                order.OrderProcessStatus = (Enum.OrderProcessStatus.Processed | Enum.OrderProcessStatus.Succes);
                order.DiscountPrice = 0;
                order.TotalPrice = 0;
                order.RedeemCodeDetailID = redeemCodeDetail.ID;
            }
            //订单因为剩余金额的抵扣，价格为0，非兑换码兑换情况下
            else if (order.TotalPrice <= 0 && !isRedeeming)
            {
                order.BuyTheWayType = Enum.BuyTheWayType.OnLine_Pay;
                order.PaymentType = Enum.PaymentType.Cash;
                order.OrderStatus = Enum.OrderStatus.Payed;
                order.OrderProcessStatus = (Enum.OrderProcessStatus.Processed | Enum.OrderProcessStatus.Succes);
            }
            #endregion


            //保存订单数据到数据库中
            await OrderSave(order, isRedeeming, redeemCodeDetail);

            #region 非兑换码兑换时 - 创建支付单
            var cashPayResult = await CashPay(order, mProConfig, completePayUrlFormat, payExpireMintues, nowTime, isRedeeming);
            #endregion  

            #region 订单创建流程已经处理完成，更新订单的处理状态

            //1.兑换码兑换，2.切换卡级时，补偿剩余金额后，订单金额小于等于0
            if (isRedeeming || order.TotalPrice <= 0)
            {
                var orderCompleteResponse = await OrderReleased(order);
                if (orderCompleteResponse.Code != CodeEnum.Success.GetValue())
                {
                    //回滚领取数量
                    await RestoreGetCount(order.ID, sumRecord);
                    //回滚券
                    if (isUsedCoupon)
                    {
                        await ReceiveRollBack(order);
                    }

                    response.Code = orderCompleteResponse.Code;
                    response.Message = orderCompleteResponse.Message;
                    return response;
                }
            }
            else
            {
                var orderCompleteResponse = await OrderComplete(order, payExpireMintues);
                if (orderCompleteResponse.Code != CodeEnum.Success.GetValue())
                {
                    //回滚领取数量
                    await RestoreGetCount(order.ID, sumRecord);
                    //回滚券
                    if (isUsedCoupon)
                    {
                        await ReceiveRollBack(order);
                    }

                    response.Code = orderCompleteResponse.Code;
                    response.Message = orderCompleteResponse.Message;
                    return response;
                }
            }


            #endregion

            //记录订单领取数量变化
            await OrderLimitRecord(order.ID, sumRecord);

            //记录消息订阅授权信息
            await MsgAuthRecordRepAsync.Insert(order.ID.ToString(), request.MsgAuthID);

            //解除并发锁
            await orderAsync_Redis.LockRelease(order.UserID);

            #region 拼接返回值
            response.Data = new OrderSubmitModel()
            {
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                PayOrderId = order.PayOrderId
            };
            #endregion

            return response;
        }

        /// <summary>
        /// 是否切换卡级
        /// </summary>
        /// <param name="memberPlus">付费会员数据</param>
        /// <param name="sku">sku数据</param>
        /// <returns></returns>
        private static bool IsExchangeCardLevel(MemberPlus memberPlus, PriceSpec sku)
        {
            if (memberPlus == null)
            {
                return false;
            }

            if (memberPlus.ExpireTime > DateTime.Now && memberPlus.MemberPlusStatus == MemberPlusStatus.Take_Effect)
            {
                if (memberPlus.CardLevelID != 0 && memberPlus.CardLevelID != sku.CardLevelID)
                {
                    return true;
                }
            }

            return false;
        }

        #region

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task<Mall.Service.ContractModel.ResponseModel<bool>> UseCoupons(OrderSubmitRequest request, Order order)
        {
            var res = new Mall.Service.ContractModel.ResponseModel<bool>() { Data = false };

            if (request.RightsList == null || request.RightsList.Count == 0)
            {
                return res;
            }

            string rightsIds = String.Join(",", request.RightsList.Select(x => x.RightsID).ToList());

            if (order.TotalPrice <= 0)
            {
                //保存券操作日志
                await OrderFlowLogRecordWithOrderNo(order.MallID, order.OrderNo, OrderOperateType.Coupon_Operate, ""
                    , string.Format("需支付金额小于0，无需选择券，券码：{0}", rightsIds), order.UserID, order.NickName);
                res.Code = -1;
                res.Message = "需支付金额小于0，无需选择券";
                return res;
            }

            //选择的券的有效性校验
            var couponResponse = await CouponValid(request);
            if (couponResponse.Code != (int)CodeEnum.Success)
            {
                res.Code = couponResponse.Code;
                res.Message = couponResponse.Message;
                return res;
            }

            var rightIdList = new List<Park.DiscountCore.ContractModel.RightsModel>();
            Park.DiscountCore.ContractModel.RightsModel rightsModel;
            foreach (var item in request.RightsList)
            {
                rightsModel = new Park.DiscountCore.ContractModel.RightsModel();
                rightsModel.OrderRecord = item.OrderRecord;
                rightsModel.RightsID = item.RightsID;
                rightsModel.RightsName = item.RightsName;
                rightsModel.RightsType = item.RightsType;
                rightsModel.Amount = item.Amount;
                rightsModel.Minutes = item.Minutes;
                rightIdList.Add(rightsModel);
            }
            var extendFieldsModel = new ExtendModel();
            extendFieldsModel.TotalPriceOriginal = order.TotalPriceOriginal;
            var useDiscountParam = new Park.DiscountCore.ContractModel.DeductDiscountRequest()
            {
                MallID = request.MallID,
                BusiType = 5,
                BusinessID = order.OrderNo,
                UID = request.UserID,
                rightsList = rightIdList,
                ExtendFields = JsonConvert.SerializeObject(extendFieldsModel),
            };
            var useResult = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.DeductDiscounts(useDiscountParam);
            if (useResult.Code != 1 || !useResult.Data.IsSuc)
            {
                //保存券操作日志
                await OrderFlowLogRecordWithOrderNo(order.MallID, order.OrderNo, OrderOperateType.Coupon_Operate, ""
                    , string.Format("券核销后计算订单金额失败，券码：{0},核销异常信息：{1}", rightsIds, useResult.Message), order.UserID, order.NickName);

                res.Code = -1;
                res.Message = useResult.Message;
                return res;
            }
            else
            {
                //重新计算order.totalPrice和discountPrice
                var dataList = new List<ExtendOut>();
                try
                {
                    useResult.Data.DeductResultList.ForEach(x =>
                    {
                        dataList.Add(JsonConvert.DeserializeObject<ExtendOut>(x.ExtendFields));

                    });

                    decimal totalCouponAmount = new decimal(0);
                    dataList.ForEach(o =>
                    {
                        //优惠券
                        o.ExtendOut_Coupons?.ForEach(x =>
                        {
                            totalCouponAmount += x.Amount;
                        });

                    });

                    #region 计算 DiscountPrice  TotalPrice  CouponDiscountPrice
                    decimal totalPrice = (decimal)order.TotalPrice - totalCouponAmount;

                    if (totalPrice < 0)
                    {
                        order.DiscountPrice = order.DiscountPrice + order.TotalPrice;
                        order.CouponDiscountPrice = order.TotalPrice;
                        order.TotalPrice = 0;
                    }
                    else
                    {
                        order.DiscountPrice = (double)((decimal)order.DiscountPrice + totalCouponAmount);
                        order.CouponDiscountPrice = (double)totalCouponAmount;
                        order.TotalPrice = (double)totalPrice;
                    }

                    #endregion

                    res.Data = true;//标记核销了券
                }
                catch (Exception ex)
                {
                    await ReceiveRollBack(order);

                    //保存券操作日志
                    await OrderFlowLogRecordWithOrderNo(order.MallID, order.OrderNo, OrderOperateType.Coupon_Operate, ""
                        , string.Format("券核销后计算订单金额失败，券码：{0}", rightsIds), order.UserID, order.NickName);

                    res.Code = -1;
                    res.Message = "券核销后计算订单金额失败";
                    return res;
                }
            }

            //保存券操作日志
            await OrderFlowLogRecordWithOrderNo(order.MallID, order.OrderNo, OrderOperateType.Coupon_Operate, ""
                , string.Format("券核销成功，券码：{0}", rightsIds), order.UserID, order.NickName);

            return res;
        }

        /// <summary>
        /// 使用券校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<Mall.Service.ContractModel.ResponseModel> CouponValid(OrderSubmitRequest request)
        {
            var res = new Mall.Service.ContractModel.ResponseModel();

            //获取选择的相关券信息
            var couponRequest = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam()
            {
                MallID = request.MallID,
                UserID = request.UserID,
                PageSize = 200,
                VCodeList = request.RightsList.Select(x => x.RightsID).ToList()
            };
            var couponResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(couponRequest);
            if (couponResponse.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                res.Code = (int)couponResponse.Code;
                res.Message = couponResponse.Message;
                return res;
            }
            if (couponResponse.Data == null || couponResponse.Data.Count == 0)
            {
                res.Code = -1;
                res.Message = "未找到任何对应券";
                return res;
            }

            foreach (var right in request.RightsList)
            {
                //券存在
                var coupon = couponResponse.Data.FirstOrDefault(x => x.VCode == right.RightsID);
                if (coupon == null)
                {
                    res.Code = -1;
                    res.Message = string.Format("【券码：{0}】未找到对应券信息", right.RightsID);
                    return res;
                }

                //金额正确（实际场景中只有金额，没有时长）
                if (coupon.ReduceMoney != null && right.Amount != ((decimal)coupon.ReduceMoney.Value * 100))
                {
                    res.Code = -1;
                    res.Message = string.Format("【券码：{0}】抵扣金额错误", right.RightsID);
                    return res;
                }
            }

            return res;
        }

        /// <summary>
        /// 回滚领取的优惠核心
        /// </summary>
        /// <param name="promotion">活动实体</param>
        /// <param name="userID">用户ID</param>
        /// <param name="commPageRightID">优惠核心回滚ID</param>
        /// <param name="commPageGuid">唯一值</param>
        /// <returns></returns>
        private async Task ReceiveRollBack(Order order)
        {
            //插入到优惠券回滚表,由任务去回滚
            var info = new CouponRollbackTask();
            info.MallID = order.MallID;
            info.UserID = order.UserID;
            info.OrderNo = order.OrderNo;
            info.Timce = 0;
            await couponRollbackTaskRepo.Add(info);
        }

        #region 记录订单是否累计过领取数量
        /// <summary>
        /// 记录订单是否累计过领取数量
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="sumRecord">总限购</param>
        /// <returns></returns>
        public async Task OrderLimitRecord(long orderId, SumSaleLimitsRecord sumRecord)
        {
            if (sumRecord == null)
            {
                return;
            }

            OrderLimitCountRecord orderLimitRecord = new OrderLimitCountRecord()
            {
                ID = orderId,
                CreateTime = DateTime.Now,
                SSLCRID = sumRecord.ID
            };
            await OrderLimitCountRecordRepAsync.Add(orderLimitRecord);
        }
        #endregion

        #region 领取数量回滚
        /// <summary>
        /// 领取数量回滚
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="sumRecord">总的领取数量</param>
        /// <returns></returns>
        public async Task RestoreGetCount(long orderId, SumSaleLimitsRecord sumRecord)
        {
            if (sumRecord != null)
            {
                //回滚总领取数量统计
                await SumSaleLimitsRecordRepAsync.RestoreCount(sumRecord.ID, -1);
            }

            //回滚后，将订单领取数量记录也去掉
            await OrderLimitCountRecordRepAsync.DeleteByID(orderId);
        }
        #endregion


        /// <summary>
        /// 验证是否为有效的提交操作
        /// </summary>
        /// <param name="memberPlusOperateType"></param>
        /// <param name="mProConfig"></param>
        /// <param name="memberPlus"></param>
        /// <param name="oldCardLevel"></param>
        /// <param name="priceSpec"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CheckValidSubmit(MemberPlusOperateType memberPlusOperateType, MemberPlusConfig mProConfig,
            MemberPlus memberPlus, CardLevel oldCardLevel, ContractModel.ClientApp.Public.PriceSpec priceSpec, DateTime nowTime)
        {
            ResponseModel response = new ResponseModel();
            //当前是否允许续费
            bool NowRebuyDayBeforeExpired = (memberPlus != null && nowTime.AddDays(mProConfig.RebuyDayBeforeExpired) < memberPlus.ExpireTime) ? false : true;
            //到期前多少天内允许续费
            int RebuyDayBeforeExpired = mProConfig.RebuyDayBeforeExpired;
            //当前是否允许到期前变更付费会员卡等级
            bool NowExchangeCardBeforeExpired = (memberPlus == null || mProConfig.CardSwitch) ? true : false;
            //到期前多少天内允许变更卡级
            int ExchangeDayBeforeExpired = mProConfig.ChangeCardAdvanceDay;
            //当前允许变更付费会员卡级时，是否在可变更日期区间,限制天数为0时表示不限制
            bool NowExchangeCardUnderPeriod = (memberPlus != null && mProConfig.CardSwitch && mProConfig.ChangeCardAdvanceDay > 0 && nowTime.AddDays(mProConfig.ChangeCardAdvanceDay) < memberPlus.ExpireTime) ? false : true;

            switch (memberPlusOperateType)
            {
                case MemberPlusOperateType.Pay:
                    {
                        //规格限制验证
                        if (!SaleScopeLimitCheck(priceSpec.SaleScopeLimits, SaleScopeLimitType.FirstJoin))
                        {
                            response.Code = CodeEnum.NotSupportSaleScopeLimit.GetValue();
                            response.Message = string.Format(CodeEnum.NotSupportSaleScopeLimit.GetDesc(), "初次开通");
                            return response;
                        }
                        break;
                    }
                case MemberPlusOperateType.Renew:
                    {
                        //是否支持续费
                        if (!mProConfig.AllowRenew)
                        {
                            response.Code = CodeEnum.NotAllowRenew.GetValue();
                            response.Message = CodeEnum.NotAllowRenew.GetDesc();
                            return response;
                        }

                        //会员有效期大于{0}天，不可续费
                        if (!NowRebuyDayBeforeExpired)
                        {
                            response.Code = CodeEnum.RebuyDayBeforeExpiredDissatisfy.GetValue();
                            response.Message = string.Format(CodeEnum.RebuyDayBeforeExpiredDissatisfy.GetDesc(), mProConfig.RebuyDayBeforeExpired);
                            return response;

                        }
                        //规格限制验证
                        if (!SaleScopeLimitCheck(priceSpec.SaleScopeLimits, SaleScopeLimitType.Change))
                        {
                            response.Code = CodeEnum.NotSupportSaleScopeLimit.GetValue();
                            response.Message = string.Format(CodeEnum.NotSupportSaleScopeLimit.GetDesc(), "续费");
                            return response;
                        }
                        break;
                    }
                case MemberPlusOperateType.Activate:
                    {
                        //规格限制验证
                        if (!SaleScopeLimitCheck(priceSpec.SaleScopeLimits, SaleScopeLimitType.Activate))
                        {
                            response.Code = CodeEnum.NotSupportSaleScopeLimit.GetValue();
                            response.Message = string.Format(CodeEnum.NotSupportSaleScopeLimit.GetDesc(), "激活");
                            return response;
                        }
                        break;
                    }
                case MemberPlusOperateType.ExchangeCardLevel:
                    {
                        var nowExchangeBool = false;
                        List<long> ExchangeCardList = oldCardLevel != null && oldCardLevel.ExchangeCardList != null ? oldCardLevel.ExchangeCardList.Split(',').ToList().Select(A => Convert.ToInt64(A)).ToList() : new List<long>();

                        if (ExchangeCardList != null && ExchangeCardList.Count > 0)
                        {
                            for (var i = 0; i < ExchangeCardList.Count; i++)
                            {
                                if (ExchangeCardList[i] == priceSpec.CardLevelID)
                                {
                                    nowExchangeBool = true;
                                }
                            }
                        }

                        if (!NowExchangeCardBeforeExpired)
                        {
                            response.Code = CodeEnum.NotSupportExchangeCard.GetValue();
                            response.Message = CodeEnum.NotSupportExchangeCard.GetDesc();
                            return response;
                        }
                        else if (!NowExchangeCardUnderPeriod)
                        {
                            response.Code = CodeEnum.NowExchangeCardUnderPeriod.GetValue();
                            response.Message = string.Format(CodeEnum.NowExchangeCardUnderPeriod.GetDesc(), mProConfig.ChangeCardAdvanceDay);
                            return response;
                        }
                        else if (!nowExchangeBool)
                        {
                            response.Code = CodeEnum.NotSupportExchangeCard.GetValue();
                            response.Message = CodeEnum.NotSupportExchangeCard.GetDesc();
                            return response;
                        }

                        //规格限制验证
                        if (!SaleScopeLimitCheck(priceSpec.SaleScopeLimits, SaleScopeLimitType.CardChange))
                        {
                            response.Code = CodeEnum.NotSupportSaleScopeLimit.GetValue();
                            response.Message = string.Format(CodeEnum.NotSupportSaleScopeLimit.GetDesc(), "切换卡级");
                            return response;
                        }
                        break;
                    }
                default:
                    break;
            }
            //此规格已失效
            if (!priceSpec.isValidSku)
            {
                response.Code = CodeEnum.PriceSpecModified.GetValue();
                response.Message = CodeEnum.PriceSpecModified.GetDesc();
                return response;
            }
            //限购次数
            else if (priceSpec.isSaleCountLimit)
            {
                response.Code = CodeEnum.CountLimit.GetValue();
                response.Message = CodeEnum.CountLimit.GetDesc();
                return response;
            }
            else if (priceSpec.IsSumSaleLimit)
            {
                response.Code = CodeEnum.SumCountLimit.GetValue();
                response.Message = CodeEnum.SumCountLimit.GetDesc();
                return response;
            }

            return response;
        }

        /// <summary>
        /// 兑换码兑换时，兑换码相关数据校验
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="redeemCode"></param>
        /// <param name="isRedeeming"></param>
        /// <returns></returns>
        private async Task<ResponseModel<RedeemCodeDetail>> CheckRedeemDetail(long mallID, string redeemCode, bool isRedeeming)
        {
            if (isRedeeming == false)
                return new ResponseModel<RedeemCodeDetail>();

            ResponseModel<RedeemCodeDetail> response = new ResponseModel<RedeemCodeDetail>()
            {
                Data = RedeemCodeDetailRepoAsync.GetCodeByID(mallID, redeemCode)
            };

            if (response.Data == null
                || response.Data.RedeemCodeStatus != RedeemCodeStatus.NotRedeem
                || !(response.Data.EnableTime <= DateTime.Now && response.Data.ExpireTime > DateTime.Now))
            {
                response.Code = CodeEnum.RedeemCodeNotExistOrRedeemed.GetValue();
                response.Message = CodeEnum.RedeemCodeNotExistOrRedeemed.GetDesc();
                return response;
            }

            return response;
        }

        #endregion

        #region 获取并验证付费会员配置
        /// <summary>
        /// 获取并验证付费会员配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="skuID">购买的规格ID（如果传入，则会校验是否有配置该购买的规格）</param>
        /// <returns></returns>
        private async Task<ResponseModel<MemberPlusConfig>> CheckMProConfig(long mallID, long? skuID = null)
        {
            ResponseModel<MemberPlusConfig> response = new ResponseModel<MemberPlusConfig>
            {
                Data = await MemberProConfigRepAsync.GetBuyByPay(mallID)
            };
            //付费会员配置是否存在验证
            if (response.Data == null)
            {
                response.Code = CodeEnum.DataIsError.GetValue();
                response.Message = CodeEnum.DataIsError.GetDesc() + "[1]";
                return response;
            }
            if (skuID.HasValue)
            {
                //是否配置价格规格验证
                var PriceSpecList = await priceSpecRepositoryAsync.GetListAsync(x => x.MallID == mallID);
                if (PriceSpecList == null && PriceSpecList.Count <= 0)
                {
                    response.Code = CodeEnum.DataIsError.GetValue();
                    response.Message = CodeEnum.DataIsError.GetDesc() + "[1]";
                    return response;
                }
                //选中付费会员规格是否存在且正常的验证

                if (PriceSpecList.FirstOrDefault(x => x.ID == skuID) == null)
                {
                    response.Code = CodeEnum.DataIsError.GetValue();
                    response.Message = CodeEnum.DataIsError.GetDesc() + "[2]";
                    return response;
                }
            }

            return response;
        }
        #endregion

        #region 是否已存在待支付订单检查
        /// <summary>
        /// 是否已存在待支付订单检查
        /// </summary>
        /// <param name="request">提交订单接口请求参数DTO</param>
        /// <returns></returns>
        private async Task<ResponseModel<OrderSubmitModel>> CheckUnPayOrder(OrderSubmitRequest request)
        {
            ResponseModel<OrderSubmitModel> response = new ResponseModel<OrderSubmitModel>();

            //同一用户，同一时刻只能有一笔待支付的订单
            var unPayOrder = await OrderRepAsync.GetExistUnPay(request.MallID, request.UserID);
            //没有未支付订单时，可以接着走创建订单流程
            if (unPayOrder == null || unPayOrder.ID <= 0)
            {
                return response;
            }

            #region 存在待支付订单处理，直接关闭此待支付订单并限购记录表count-1，重新生成一张新的待支付订单
            var BCExpiredOrdersRequest = new ContractModel.Service.V1.Order.BCExpiredOrdersRequest()
            {
                OrderIDs = new List<long>() { unPayOrder.ID },
                Comment = "重新下单"
            };
            var BCExpiredOrdersResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.BulkCloseExpiredOrders(BCExpiredOrdersRequest);
            if (BCExpiredOrdersResponse.Code != CodeEnum.Success.GetValue() && BCExpiredOrdersResponse.Code != CodeEnum.RepeatSubmit.GetValue())
            {
                response.Code = CodeEnum.DataIsError.GetValue();
                response.Message = "订单处理异常，请稍后再试";
            }
            else
            {
                //保存订单处理流水
                await OrderFlowLogRecord(unPayOrder.MallID, unPayOrder.ID, OrderOperateType.System_Close_Order, ""
                    , string.Format("关闭待支付订单，重新进行下单流程，订单状态：{0}", unPayOrder.OrderStatus.GetDesc()), unPayOrder.UserID, unPayOrder.NickName);

            }
            return response;
            #endregion
        }
        #endregion

        #region 实名认证检查
        /// <summary>
        /// 实名认证检查
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="keyword">验证码标识（做验证码校验用）</param>
        /// <param name="idNumber">身份证号</param>
        /// <param name="realName">真实姓名</param>
        /// <param name="code">验证码</param>
        /// <param name="memberPlus">付费会员实体</param>
        /// <returns></returns>
        private async Task<ResponseModel> CheckIdentity(long mallID, long userID, string keyword, string idNumber, string realName, string code, MemberPlus memberPlus)
        {
            ResponseModel response = new ResponseModel();

            #region 获取实名认证配置并走数据校验
            //实名认证配置
            var idCardConfig = await IdCardAppConfigRepAsync.GetCheckCard(mallID);
            if (idCardConfig == null || !idCardConfig.IsCheckIdCard)
            {
                //没有获取到实名认证配置或未开启时，无需做实名认证处理
                return response;
            }
            #endregion

            //入参校验
            if (string.IsNullOrWhiteSpace(idNumber) || string.IsNullOrWhiteSpace(realName) || string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(keyword))
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }

            #region 图形验证码校验
            var checkVCodeResponse = await vCodeService.CheckVCode(new ContractModel.ClientApp.General.CheckVCodeRequest() { Keyword = keyword, MallID = mallID, VCode = code });
            if (checkVCodeResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkVCodeResponse.Code;
                response.Message = checkVCodeResponse.Message;
                return response;
            }
            #endregion

            #region 实名验证
            var checkIDCardRequest = new ContractModel.Service.V1.MemberPlus.CheckIdCardAuthenticationRequest()
            {
                MallID = mallID,
                UserID = userID,
                IDNumber = idNumber,
                RealName = realName
            };
            var checkIDCardResponse = await Mc.MemberPro.Service.Client.APIClient.GetInstance.CheckIdCardAuthenticationAsync(checkIDCardRequest);
            if (checkIDCardResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkIDCardResponse.Code;
                response.Message = checkIDCardResponse.Message;
                return response;
            }
            if (!checkIDCardResponse.Data.PassAuthentication)
            {
                response.Code = CodeEnum.CheckIDCardNotPass.GetValue();
                return response;
            }
            #endregion

            #region 用户付费会员实名认证唯一性校验
            if (idCardConfig.CheckIdCardType == CheckIdCardType.VerifyForMember)
            {
                if (memberPlus != null && !string.IsNullOrWhiteSpace(memberPlus.IDNumber) && !string.IsNullOrWhiteSpace(memberPlus.RealName))
                {
                    if (!memberPlus.IDNumber.Equals(idNumber, StringComparison.OrdinalIgnoreCase) || !memberPlus.RealName.Equals(realName, StringComparison.OrdinalIgnoreCase))
                    {
                        response.Code = CodeEnum.ParamsError.GetValue();
                        response.Message = "该实名认证信息已被其他用户绑定";
                        return response;
                    }
                }
            }
            #endregion

            return response;
        }
        #endregion

        /// <summary>
        /// 卡等级校验
        /// </summary>
        /// <param name="spec"></param>
        /// <param name="memPlus"></param>
        /// <returns></returns>
        private async Task<ResponseModel<CardLevel>> CheckCardLevel(PriceSpec spec, MemberPlus memPlus)
        {
            ResponseModel<CardLevel> response = new ResponseModel<CardLevel>();

            var cardLevel = await cardLevelRepAsync.GetByIDAndUsable(spec.CardLevelID);

            //卡等级是否存在和有效性校验
            if (cardLevel == null)
            {
                response.Code = CodeEnum.CardLevelIsNullOrNotActive.GetValue();
                response.Message = CodeEnum.CardLevelIsNullOrNotActive.GetDesc();
                return response;
            }

            response.Data = cardLevel;

            return response;
        }

        #region 规格必需字段校验，限购次数，限制检查

        /// <summary>
        /// 规格必需字段校验，限购次数，限制检查
        /// </summary>
        /// <param name="spec">价格规格</param>
        /// <param name="record">限购次数记录表</param>
        /// <param name="memPlus">会员</param>
        /// <returns></returns>
        private async Task<ResponseModel> CheckSpec(PriceSpec spec, MemberPlus memPlus, long mallId, long userId, bool isRedeeming = false)
        {
            ResponseModel response = new ResponseModel();

            //1. 价格规格必需字段校验
            if (spec.Status != 1
                || (isRedeeming == false && spec.IsSaleOnClient == false)//兑换码兑换时，不考虑是否开放C端购买
                || spec.Active_StartTime > DateTime.Now
                || spec.Active_EndTime < DateTime.Now)
            {
                response.Code = CodeEnum.PriceSpecModified.GetValue();
                response.Message = CodeEnum.PriceSpecModified.GetDesc();
                return response;
            }

            return response;
        }

        #endregion


        #region 创建订单实体
        /// <summary>
        /// 创建订单实体
        /// </summary>
        /// <param name="request">提交订单接口请求参数</param>
        /// <param name="userInfo">用户基本信息</param>
        /// <param name="sku">购买的规格</param>
        /// <param name="tupExpired">实际生成的付费会员有效期</param>
        /// <returns></returns>
        private async Task<Order> GetOrderEntity(OrderSubmitRequest request, MemberPlusOperateType operateType
           , UserInfoModel userInfo, PriceSpec sku, MemberPlus memPlus, bool isRedeeming, RedeemCodeDetail redeemCodeDetail, Tuple<DateTime, DateTime> tupExpired)
        {
            Order order = new Order()
            {
                MallID = request.MallID,
                MarketPrice = sku.OriginalPrice,
                TotalPoint = sku.BonusPrice,
                BuyTheWayType = Enum.BuyTheWayType.OnLine_Pay, //默认线上购买
                PaymentType = Enum.PaymentType.Cash, //默认现金支付
                SkuID = sku.ID,
                IndateType = sku.IndateType,
                ValidDate = sku.ValidDate,
                FixedDateBegin = sku.FixedDateBegin,
                FixedDateEnd = sku.FixedDateEnd,
                UserID = request.UserID,
                NickName = userInfo.NickName,
                Mobile = userInfo.Mobile,
                CardNo = userInfo.CardNo,
                IDNumber = request.IDNumber,
                RealName = request.RealName,
                OrderStatus = Enum.OrderStatus.Unpay,
                OrderProcessStatus = (Enum.OrderProcessStatus.Processing | Enum.OrderProcessStatus.UnSucces),
                CreatorID = request.UserID,
                Creator = userInfo.NickName,
                CardLevelID = sku.CardLevelID,
                OperateType = operateType,
                RefundState = RefundState.NeverRefund
            };
            #region 订单价格计算

            if ((sku.Event_StartTime != null && sku.Event_StartTime < DateTime.Now)
            && (sku.Event_EndTime != null && sku.Event_EndTime > DateTime.Now)
            && sku.CashPrice > 0)//活动期间
            {
                order.DiscountPrice = sku.OriginalPrice - sku.CashPrice;
                order.TotalPrice = sku.CashPrice;
                order.TotalPriceOriginal = sku.CashPrice;
            }
            else//非活动期间
            {
                order.DiscountPrice = 0;
                order.TotalPrice = sku.OriginalPrice;
                order.TotalPriceOriginal = sku.OriginalPrice;
            }

            //切换卡级时，计算卡等级剩余天数补偿及金额
            if (memPlus != null && memPlus.ExpireTime > DateTime.Now)
            {
                var currentCardLevel = await cardLevelRepAsync.GetByID(memPlus.CardLevelID);

                if (currentCardLevel != null && currentCardLevel.IsExchangeCompensate && sku.CardLevelID != currentCardLevel.ID && currentCardLevel.ExchangeCompensateList != null)
                {
                    int remainDays = GetRemainDays(memPlus);
                    foreach (var ExchangeCompensate in currentCardLevel.ExchangeCompensateList)
                    {
                        if (remainDays >= ExchangeCompensate.StartDay && remainDays <= ExchangeCompensate.EndDay)
                        {
                            decimal totalPrice = (decimal)order.TotalPrice - ExchangeCompensate.Cash;

                            if (totalPrice < 0)
                            {
                                order.DiscountPrice = order.DiscountPrice + order.TotalPrice;
                                order.TotalPrice = 0;
                            }
                            else
                            {
                                order.DiscountPrice = (double)((decimal)order.DiscountPrice + ExchangeCompensate.Cash);
                                order.TotalPrice = (double)totalPrice;
                            }
                            break;
                        }
                    }
                }
            }

            #endregion


            #region 计算生效时间和到期时间
            order.EnableTime = tupExpired.Item1;
            order.ExpireTime = tupExpired.Item2;
            #endregion

            #region 第三方跳转到付费会员购买页，记录业务来源和业务数据

            order.BusinessSourceID = request.BusinessSourceID;
            order.BusinessSourceData = System.Web.HttpUtility.UrlDecode(request.BusinessSourceData);
            order.RedirectURL = System.Web.HttpUtility.UrlDecode(request.RedirectURL);
            #endregion

            //订单编号
            order.OrderNo = await serialNumberService.GetOrderNo(request.MallID);

            return order;
        }
        #endregion

        #region 获取剩余天数
        /// <summary>
        /// 获取剩余天数
        /// </summary>
        /// <param name="memberPlus">付费会员实体</param>
        /// <returns></returns>
        private int GetRemainDays(MemberPlus memberPlus)
        {
            DateTime nowTime = DateTime.Now;

            if (memberPlus.ExpireTime <= nowTime)
            {
                return 0;
            }

            TimeSpan ts;
            //1. 当前处于生效中
            if (memberPlus.EnableTime <= nowTime)
            {

                ts = memberPlus.ExpireTime - nowTime;
            }
            //2. 当前还未生效
            else
            {
                ts = memberPlus.ExpireTime - memberPlus.EnableTime;
            }

            return ts.Days;
        }
        #endregion

        #region 用户会员信息获取及验证
        /// <summary>
        /// 用户会员信息获取及验证
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        private async Task<ResponseModel<UserInfoModel>> CheckMallCard(long mallID, long userID)
        {
            ResponseModel<UserInfoModel> response = new ResponseModel<UserInfoModel>();

            //获取会员信息
            var getMallCardRequest = new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallID,
                UserID = userID
            };
            var getMallCardResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(getMallCardRequest);
            if (getMallCardResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = getMallCardResponse.Code;
                response.Message = getMallCardResponse.Message;
                return response;
            }
            //获取用户信息
            var getUserRequest = new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = mallID,
                UID = userID
            };
            var getUserResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(getUserRequest);
            if (getUserResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = getUserResponse.Code;
                response.Message = getUserResponse.Message;
                return response;
            }

            response.Data = Mc.Util.ModelConverter.ConvertObject<ClientUser.Service.ContractModel.MallCardCModel, UserInfoModel>(getMallCardResponse.Data);
            response.Data.NickName = getUserResponse.Data.NickName;

            return response;
        }
        #endregion

        #region 获取并校验 付费会员 信息
        /// <summary>
        /// 获取并校验 付费会员 信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户UID</param>
        /// <param name="rebuyDayBeforeExpired">到期前多少天可以进行续费</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        private async Task<ResponseModel<Mc.MemberPro.Entity.MemberPlus>> CheckMemberPlus(long mallID, long userID, int rebuyDayBeforeExpired, DateTime nowTime)
        {
            ResponseModel<Mc.MemberPro.Entity.MemberPlus> response = new ResponseModel<Mc.MemberPro.Entity.MemberPlus>
            {
                //获取此用户的付费会员信息
                Data = await MemberPlusRepAsync.GetUseByUID(mallID, userID)
            };
            if (response.Data == null)
            {
                //表示此用户是第一次购买付费会员
                return response;
            }
            //不能是处于冻结中的付费会员
            if (response.Data.Status == 0)
            {
                response.Code = CodeEnum.MemberPlusFreeze.GetValue();
                return response;
            }

            return response;
        }
        #endregion

        #region 保存订单数据到数据库中
        /// <summary>
        /// 保存订单数据到数据库中
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns></returns>
        private async Task OrderSave(Order order, bool isRedeeming, RedeemCodeDetail redeemCodeDetail)
        {
            //保存订单实体到数据库中
            await OrderRepAsync.Add(order);

            string logTitle = isRedeeming ? string.Format("创建兑换码订单，兑换码：{0}", redeemCodeDetail.RedeemCode) : "创建订单";

            //保存订单创建流水
            await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Create, ""
                , string.Format("{0}，订单状态：{1}", logTitle, order.OrderStatus.GetDesc()), order.UserID, order.NickName);
        }
        #endregion

        #region 现金支付（创建支付单）
        /// <summary>
        /// 现金支付（创建支付单）
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="mProConfig">付费会员配置</param>
        /// <param name="completePayUrlFormat">支付完成跳转URL模板</param>
        /// <param name="payExpireMintues">支付单超时时间（单位：分钟）</param>
        /// <param name="nowTime">当前时间</param>
        /// <param name="isRedeeming">是否兑换码兑换，默认为否</param>
        /// <returns></returns>
        private async Task<ResponseModel> CashPay(Order order, MemberPlusConfig mProConfig, string completePayUrlFormat, int payExpireMintues, DateTime nowTime, bool isRedeeming = false)
        {
            ResponseModel response = new ResponseModel();
            //1.当因为卡级切换剩余金额补偿后，订单的价格为0时，不创建支付单
            //2.当兑换码兑换时，不创建支付单
            if (isRedeeming || order.TotalPrice <= 0)
            {
                return response;
            }

            string completePay_Url = completePayUrlFormat.Replace("{MallID}", order.MallID.ToString()).Replace("{TradeNo}", order.OrderNo);

            var payOrderRequest = new Mc.PayCenter.Protocol.Std.PayOrderRequest()
            {
                OrderNo = order.OrderNo,
                Amount = (decimal)order.TotalPrice,
                MallId = order.MallID,
                OrderDes = "付费会员",
                UserId = order.UserID,
                ExpireMintues = payExpireMintues,
                PayTarget = 10,
                ReturnUrl = completePay_Url,
                CreateTime = nowTime,
                OrderType = "付费会员订单"
            };

            #region 拼接订单描述
            payOrderRequest.ExtendStr = string.Format("\"{0}\":\"{1}\"", mProConfig.Title, MemberProConfigBusiness.GetInstance.GetValidDateDesc(order.IndateType, order.ValidDate, order.FixedDateBegin, order.FixedDateEnd));
            payOrderRequest.ExtendStr = "{" + payOrderRequest.ExtendStr + "}";
            #endregion

            var payOrderResponse = await Mc.PayCenter.Client.PayService.Instance.CreatePayOrderAsync(payOrderRequest);

            //保存订单创建流水
            await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.PayOrder_Create, payOrderResponse.Message
                , string.Format("创建支付单，支付单号：{0}，订单状态：{1}", payOrderResponse.Data?.PayOrderId, order.OrderStatus.GetDesc()), order.UserID, order.NickName);

            if (payOrderResponse.Code != CodeEnum.Success.GetValue())
            {
                order.OrderProcessStatus = (Enum.OrderProcessStatus.Processed | Enum.OrderProcessStatus.UnSucces);
                response.Code = (int)payOrderResponse.Code;
                response.Message = payOrderResponse.Message;
                return response;
            }

            order.PayOrderId = payOrderResponse.Data.PayOrderId;

            //目前流程中，支付单创建成功，就表示整个生成订单流程成功了
            order.OrderProcessStatus = (OrderProcessStatus.Processed | OrderProcessStatus.Succes);

            return response;
        }
        #endregion

        #region 完成订单创建流程
        /// <summary>
        /// 完成订单创建流程
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="payExpireMintues">订单过期时间</param>
        /// <returns></returns>
        private async Task<ResponseModel> OrderComplete(Order order, int payExpireMintues)
        {
            ResponseModel response = new ResponseModel();

            //完成订单创建
            await OrderRepAsync.OrderComplete(order);

            //保存订单创建流水
            await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Create, ""
                , string.Format("订单创建流程完成，订单处理状态：{0}，订单状态：{1}", order.OrderProcessStatus, order.OrderStatus.GetDesc()), order.UserID, order.NickName);

            if (order.OrderProcessStatus != (OrderProcessStatus.Processed | OrderProcessStatus.Succes))
            {
                response.Code = CodeEnum.OrderCreateFail.GetValue();
                return response;
            }

            //创建成功的订单赋值自动过期任务
            await OrderExipreTaskAdd(order, payExpireMintues);

            return response;
        }

        /// <summary>
        /// 兑换完成
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task<ResponseModel> OrderReleased(Order order)
        {
            ResponseModel response = new ResponseModel();
            try
            {
                //兑换码兑换之后，付费会员的处理
                var ReleasedRequest = new ContractModel.Service.V1.Order.ReleasedRequest()
                {
                    RedeemCodeDetailID = order.RedeemCodeDetailID,
                    OrderID = order.ID
                };
                var RedeemedResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.Released(ReleasedRequest);
                if (RedeemedResponse.Code != CodeEnum.Success.GetValue() && RedeemedResponse.Code != CodeEnum.RepeatSubmit.GetValue())
                {
                    return await CloseUnReleasedOrder(order, RedeemedResponse.Message);
                }
            }
            catch (Exception ex)
            {
                return await CloseUnReleasedOrder(order, ex.Message.ToString());
            }
            return response;
        }

        /// <summary>
        /// 关闭失败订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="logComment"></param>
        /// <returns></returns>
        private async Task<ResponseModel> CloseUnReleasedOrder(Order order, string logComment)
        {
            ResponseModel response = new ResponseModel();

            //关闭失败订单
            await OrderRepAsync.OrderClose(order.ID, logComment);

            //记录订单状态
            await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.System_Close_Order, ""
                , string.Format("订单处理失败，订单处理状态：{0}，订单状态：{1}，错误日志：{2}"
                    , (OrderProcessStatus.Processed | OrderProcessStatus.Succes)
                    , OrderStatus.System_Close.GetDesc()
                    , logComment)
                , order.UserID, order.NickName);

            response.Code = CodeEnum.ReleasedFailed.GetValue();
            response.Message = logComment;

            return response;
        }

        #endregion

        #region 订单创建流水记录
        /// <summary>
        /// 订单创建流水记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="orderID">订单ID</param>
        /// <param name="orderOperateType">订单操作类别</param>
        /// <param name="responseMsg">接口返回描述</param>
        /// <param name="desc">备注</param>
        /// <param name="operateID">操作人ID</param>
        /// <param name="operateName">操作人姓名</param>
        /// <returns></returns>
        private async Task OrderFlowLogRecord(long mallID, long orderID, OrderOperateType orderOperateType, string responseMsg, string desc
            , long operateID, string operateName)
        {
            OrderFlowLog orderFlowLog = new OrderFlowLog()
            {
                MallID = mallID,
                OrderID = orderID,
                FlowLogType = FlowLogType.Order,
                OrderOperateType = orderOperateType,
                ResponseMsg = responseMsg,
                Desc = desc,
                OperateID = operateID,
                OperateName = operateName
            };
            await OFLogRepoAsync.Add(orderFlowLog);
        }

        private async Task OrderFlowLogRecordWithOrderNo(long mallID, string orderNo, OrderOperateType orderOperateType, string responseMsg, string desc
           , long operateID, string operateName)
        {
            OrderFlowLog orderFlowLog = new OrderFlowLog()
            {
                MallID = mallID,
                OrderNo = orderNo,
                FlowLogType = FlowLogType.Order,
                OrderOperateType = orderOperateType,
                ResponseMsg = responseMsg,
                Desc = desc,
                OperateID = operateID,
                OperateName = operateName
            };
            await OFLogRepoAsync.Add(orderFlowLog);
        }
        #endregion

        #region 订单自动过期任务表
        /// <summary>
        /// 订单自动过期任务表
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="payExpireMintues">订单过期时间</param>
        /// <returns></returns>
        private async Task OrderExipreTaskAdd(Order order, int payExpireMintues)
        {
            double peMintues = (double)payExpireMintues + 0.2;//尽量减少业务系统订单比支付中心先过期的情况
            OrderExpireTask orderExpireTask = new OrderExpireTask()
            {
                MallID = order.MallID,
                ExpireTime = order.CreateTime.AddMinutes(peMintues),
                OrderID = order.ID
            };

            await OrderExpireTaskRepAsync.Add(orderExpireTask);
        }
        #endregion

        #endregion

        /// <summary>
        /// 当前用户是否可购买付费会员
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<bool> CanBuy(long mallID, long userID)
        {
            //获取其对应的最新退单
            OrderRefund refund = await orderRefundRep.GetNewByUser(mallID, userID);
            if (refund == null)
            {
                return true;
            }
            //未退款、或者退款成功、或者审核驳回的失败，都不属于退款中
            if (refund.RefundState == Enum.RefundState.NeverRefund || refund.RefundState == Enum.RefundState.Success
                || (refund.AuditState == Enum.AuditState.Reject && refund.RefundState == Enum.RefundState.Fail))
            {
                return true;
            }

            return false;
        }

        #region 获取价格规格
        /// <summary>
        /// 获取价格规格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetPriceSpecModel>> GetPriceSpecByCardLevel(GetPriceSpecRequest request, bool isGetPrivilege = false)
        {
            ResponseModel<GetPriceSpecModel> response = new ResponseModel<GetPriceSpecModel>();

            #region 参数校验
            if (request == null || request.MallID <= 0 || request.CardLevelID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }

            #endregion

            DateTime nowTime = DateTime.Now;

            #region 获取并验证付费会员配置信息
            var checkMProConfigResponse = await CheckMProConfig(request.MallID);
            if (checkMProConfigResponse.Code != (int)CodeEnum.Success)
            {
                response.Code = checkMProConfigResponse.Code;
                response.Message = checkMProConfigResponse.Message;
                return response;
            }
            MemberPlusConfig mProConfig = checkMProConfigResponse.Data;
            #endregion

            #region 用户付费会员获取及校验
            var checkMemberPlusResponse = await CheckMemberPlus(request.MallID, request.UserID, mProConfig.RebuyDayBeforeExpired, nowTime);
            if (checkMemberPlusResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkMemberPlusResponse.Code;
                response.Message = checkMemberPlusResponse.Message;
                return response;
            }
            MemberPlus memberPlus = checkMemberPlusResponse.Data;
            #endregion

            MemberPlusOperateType OperateType = GetOperateType(memberPlus, DateTime.Now, request.CardLevelID, request.SpecifiedSkuID);

            CardLevel oldCardLevel = new CardLevel();
            if (OperateType == MemberPlusOperateType.ExchangeCardLevel)
            {
                oldCardLevel = await cardLevelRepAsync.GetByID(memberPlus.CardLevelID);
            }

            #region 获取价格规格

            var _PriceSpecList = await priceSpecRepositoryAsync.GetActivePriceSpecByCardLevel(request.MallID, request.CardLevelID, request.SpecifiedSkuID);
            var PriceSpecList = new List<ContractModel.ClientApp.Public.PriceSpec>();
            if (_PriceSpecList != null)
            {
                PriceSpecList = _PriceSpecList.Select(x => Mc.Util.ModelConverter.ConvertObject<PriceSpec, ContractModel.ClientApp.Public.PriceSpec>(x)).ToList();
            }
            #endregion

            //用户是否可以购买付费会员
            bool canBuy = await CanBuy(request.MallID, request.UserID);

            #region 每个规格当前购买时的 生效/过期时间 计算
            foreach (var priceSpec in PriceSpecList)
            {
                ValidDate validDate = Mc.Util.ModelConverter.ConvertObject<ContractModel.ClientApp.Public.ValidDate, ValidDate>(priceSpec.ValidDate);
                //生成当前规格的 生效/过期时间
                Tuple<DateTime, DateTime> tupExpired = MemberProConfigBusiness.GetInstance.CreateExpiredTime(memberPlus?.MemberPlusStatus, memberPlus?.ExpireTime, priceSpec.IndateType, validDate, priceSpec.FixedDateBegin, priceSpec.FixedDateEnd, nowTime, OperateType == MemberPlusOperateType.ExchangeCardLevel ? true : false);
                priceSpec.EnableTime = tupExpired.Item1;
                priceSpec.ExpireTime = tupExpired.Item2;
                priceSpec.isFirstTimeLimit = false;
                priceSpec.isRenewLimit = false;
                priceSpec.canExchangeCard = false;
                priceSpec.IsActivate = false;
                priceSpec.isUnderEvent = false;
                priceSpec.isSaleCountLimit = false;
                priceSpec.IsSumSaleLimit = false;
                priceSpec.isValidSku = true;

                //判断规格是否已失效（包含生效时间判断，启用状态判断）
                if (!((priceSpec.Active_StartTime == null || priceSpec.Active_StartTime < DateTime.Now) //生效开始时间小于当前时间的规格
                        && (priceSpec.Active_EndTime == null || priceSpec.Active_EndTime > DateTime.Now) //生效结束时间大于当前时间的规格
                        && (priceSpec.Status == 1 && priceSpec.Del == false))) //启动&&未逻辑删除
                {
                    priceSpec.isValidSku = false;//此规格已失效
                }

                //判断是否购买次数不足 - 每人可购买次数 - 限购
                if (priceSpec.SaleCountLimit > 0)
                {
                    SaleCountLimitsRecord record = await SaleCountLimitsRecordRepAsync.Get(request.MallID, priceSpec.ID, request.UserID);
                    if (record != null && record.Count >= priceSpec.SaleCountLimit)
                    {
                        priceSpec.isSaleCountLimit = true;
                    }
                }
                //判断是否购买次数不足 - 总共可购买次数 - 限购
                if (priceSpec.SumSaleLimit > 0)
                {
                    SumSaleLimitsRecord record = await SumSaleLimitsRecordRepAsync.Get(request.MallID, priceSpec.ID);
                    if (record != null && record.Count >= priceSpec.SumSaleLimit)
                    {
                        priceSpec.IsSumSaleLimit = true;
                    }
                }


                //生成当前规格的是否首次购买可用，是否续费可用Flag
                priceSpec.isFirstTimeLimit = SaleScopeLimitCheck(priceSpec.SaleScopeLimits, SaleScopeLimitType.FirstJoin);
                priceSpec.isRenewLimit = SaleScopeLimitCheck(priceSpec.SaleScopeLimits, SaleScopeLimitType.Change);
                priceSpec.canExchangeCard = SaleScopeLimitCheck(priceSpec.SaleScopeLimits, SaleScopeLimitType.CardChange);
                priceSpec.IsActivate = SaleScopeLimitCheck(priceSpec.SaleScopeLimits, SaleScopeLimitType.Activate);

                #region 验证用户是否可以购买此规格，及购买此规格的原因
                priceSpec.CanBuy = canBuy;
                if (priceSpec.CanBuy)
                {
                    var CheckValidSubmitResponse = await CheckValidSubmit(OperateType, mProConfig, memberPlus, oldCardLevel, priceSpec, nowTime);
                    if (CheckValidSubmitResponse.Code != (int)CodeEnum.Success)
                    {
                        priceSpec.CanBuy = false;
                        priceSpec.BuyErrorMessage = CheckValidSubmitResponse.Message;
                    }
                }
                else
                {
                    priceSpec.BuyErrorMessage = "当前有退款正在处理，无法下单";
                }
                #endregion

                //if (priceSpec.SaleScopeLimits != null && priceSpec.SaleScopeLimits.Count > 0)
                //{
                //    if (priceSpec.SaleScopeLimits.Contains(SaleScopeLimitType.FirstJoin))
                //    {
                //        priceSpec.isFirstTimeLimit = true;
                //    }

                //    if (priceSpec.SaleScopeLimits.Contains(SaleScopeLimitType.Change))
                //    {
                //        priceSpec.isRenewLimit = true;
                //    }

                //    if (priceSpec.SaleScopeLimits.Contains(SaleScopeLimitType.CardChange))
                //    {
                //        priceSpec.canExchangeCard = true;
                //    }

                //    if (priceSpec.SaleScopeLimits.Contains(SaleScopeLimitType.Activate))
                //    {
                //        priceSpec.IsActivate = true;
                //    }
                //}
                //生成当前规格的是否在活动区间内Flag
                if ((priceSpec.Event_StartTime != null && priceSpec.Event_StartTime < DateTime.Now)
                    && (priceSpec.Event_EndTime != null && priceSpec.Event_EndTime > DateTime.Now)
                    && priceSpec.CashPrice > 0)
                {
                    priceSpec.isUnderEvent = true;
                }

                priceSpec.ValidDateDesc = MemberProConfigBusiness.GetInstance.GetValidDateDesc(priceSpec.IndateType, validDate, priceSpec.FixedDateBegin, priceSpec.FixedDateEnd);
            }
            #endregion


            #region 获取卡内权益
            List<PrivilegeOneModel> PrivilegeList = new List<PrivilegeOneModel>();
            if (isGetPrivilege)
            {
                var allMemberPlusPrivilege = await MemberPlusPrivilegeRepo.GetIncludePrivilgeList(request.MallID, request.CardLevelID);

                if (allMemberPlusPrivilege != null)
                {
                    PrivilegeList = ModelConverter.ConvertObject<List<MemberPlusPrivilege>, List<PrivilegeOneModel>>(allMemberPlusPrivilege);
                }
            }

            #endregion

            response.Data = new GetPriceSpecModel()
            {
                PriceSpecList = PriceSpecList,
                OperateType = OperateType,
                PrivilegeList = PrivilegeList,
            };

            return response;
        }

        /// <summary>
        /// 规格限制
        /// </summary>
        /// <param name="saleScopeLimits">规格的限制集合</param>
        /// <param name="saleScopeLimit">当前限制</param>
        /// <returns></returns>
        private bool SaleScopeLimitCheck(List<SaleScopeLimitType> saleScopeLimits, SaleScopeLimitType saleScopeLimit)
        {
            //如果没有值，则表示没有设限制
            if (saleScopeLimits == null || saleScopeLimits.Count == 0)
            {
                return true;
            }
            return saleScopeLimits.Contains(saleScopeLimit);
        }
        #endregion

        #region 确认订单
        /// <summary>
        /// 确认订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<OrderConfirmModel>> Confirm(OrderConfirmRequest request)
        {
            ResponseModel<OrderConfirmModel> response = new ResponseModel<OrderConfirmModel>();

            #region 参数校验
            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }

            bool isRedeeming = string.IsNullOrEmpty(request.RedeemCode) ? false : true;//是否兑换码兑换Flag
            if (!string.IsNullOrEmpty(request.RedeemCode))
            {
                request.RedeemCode = request.RedeemCode.Replace(" ", "");
            }
            #endregion

            var nowTime = DateTime.Now;

            #region 基础数据获取及校验
            //付费会员购买配置
            var mProConfig = await MemberProConfigRepAsync.GetBuyByInfo(request.MallID);
            if (mProConfig == null)
            {
                //response.Code = CodeEnum.DataIsError.GetValue();
                return response;
            }
            //实名认证配置（没有获取到就表示不需要实名认证）
            var idCardConfig = await IdCardAppConfigRepAsync.GetCheckCard(request.MallID);
            //此用户的付费会员信息（memberPlus == null 表示用户第一次购买付费会员）
            var memberPlus = await MemberPlusRepAsync.GetUseByUID(request.MallID, request.UserID);
            //不能是处于冻结中的付费会员
            if (memberPlus != null && memberPlus.Status == 0)
            {
                response.Code = CodeEnum.MemberPlusFreeze.GetValue();
                return response;
            }
            #endregion

            #region 兑换码兑换时，兑换码相关数据校验
            var checkRedeemCodeDetailResponse = await CheckRedeemDetail(request.MallID, request.RedeemCode, isRedeeming);
            if (checkRedeemCodeDetailResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkRedeemCodeDetailResponse.Code;
                response.Message = checkRedeemCodeDetailResponse.Message;
                return response;
            }
            RedeemCodeDetail redeemCodeDetail = checkRedeemCodeDetailResponse.Data;
            #endregion

            #region 用户会员验证
            var getMallCardRequest = new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID };
            try
            {
                var getMallCardResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(getMallCardRequest);
                if (getMallCardResponse.Code != CodeEnum.Success.GetValue())
                {
                    response.Code = getMallCardResponse.Code;
                    response.Message = getMallCardResponse.Message;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.DataIsError.GetValue();
                response.Message = "用户会员验证调用失败:" + ex.Message.ToString();
                return response;
            }

            #endregion

            #region 拼接结果集
            response.Data = new OrderConfirmModel()
            {
                Title = mProConfig.Title,
                IsCheckIdCard = idCardConfig == null ? false : idCardConfig.IsCheckIdCard,
                IsShowRedeemConfirm = mProConfig.IsShowRedeemConfirm || mProConfig.IsShowRedeem,
                PageBuyPhoto = mProConfig.PageBuyPhoto,
                PageBuyUrl = mProConfig.PageBuyUrl,
                AgreementSelected = mProConfig.AgreementSelected,
                AgreementName = mProConfig.AgreementName,
                AllowCoupon = mProConfig.AllowCoupon,

                //当前是否允许续费
                NowRebuyDayBeforeExpired = (memberPlus != null && nowTime.AddDays(mProConfig.RebuyDayBeforeExpired) < memberPlus.ExpireTime) ? false : true,
                //到期前多少天内允许续费
                RebuyDayBeforeExpired = mProConfig.RebuyDayBeforeExpired,

                //当前是否允许到期前变更付费会员卡等级
                NowExchangeCardBeforeExpired = (memberPlus == null || mProConfig.CardSwitch) ? true : false,
                //到期前多少天内允许变更卡级
                ExchangeDayBeforeExpired = mProConfig.ChangeCardAdvanceDay,
                //当前允许变更付费会员卡级时，是否在可变更日期区间,限制天数为0时表示不限制
                NowExchangeCardUnderPeriod = (memberPlus != null && mProConfig.CardSwitch && mProConfig.ChangeCardAdvanceDay > 0 && nowTime.AddDays(mProConfig.ChangeCardAdvanceDay) < memberPlus.ExpireTime) ? false : true,
            };

            #region 实名认证赋值
            if (idCardConfig != null)
            {
                response.Data.IsCheckIdCard = idCardConfig.IsCheckIdCard;
                response.Data.CheckIdCardType = idCardConfig.CheckIdCardType;

                if (idCardConfig.IsCheckIdCard && idCardConfig.CheckIdCardType == CheckIdCardType.VerifyForMember)
                {
                    if (memberPlus != null)
                    {
                        response.Data.BindIDNumber = memberPlus.IDNumber;
                        response.Data.BindRealName = memberPlus.RealName;
                    }
                }
            }
            #endregion

            #region 获取当前卡等级数据,并计算当前卡级剩余补偿金额
            decimal RemainMoney = 0;
            CardLevel currentCardLevel = new CardLevel();
            if (memberPlus != null && nowTime < memberPlus.ExpireTime)
            {
                currentCardLevel = await cardLevelRepAsync.GetByID(memberPlus.CardLevelID);

                response.Data.CardLevelID = currentCardLevel != null ? currentCardLevel.ID : 0;
                response.Data.CardLevelName = currentCardLevel != null ? currentCardLevel.CardLevelName : "";

                if (currentCardLevel != null && currentCardLevel.IsExchangeCompensate && currentCardLevel.ExchangeCompensateList != null)
                {
                    int remainDays = GetRemainDays(memberPlus);
                    foreach (var ExchangeCompensate in currentCardLevel.ExchangeCompensateList)
                    {
                        if (remainDays >= ExchangeCompensate.StartDay && remainDays <= ExchangeCompensate.EndDay)
                        {
                            RemainMoney = ExchangeCompensate.Cash;
                            break;
                        }
                    }
                }
            }
            response.Data.RemainMoney = RemainMoney;
            response.Data.IsExchangeCompensate = currentCardLevel.IsExchangeCompensate;
            response.Data.ExchangeCardList = !string.IsNullOrEmpty(currentCardLevel.ExchangeCardList) ? currentCardLevel.ExchangeCardList.Split(',').ToList().Select(A => Convert.ToInt64(A)).ToList() : new List<long>();

            #endregion

            #region 获取有效卡级列表,并且当前生效卡级置顶

            var CardLevelList = await GetValidCardLevel(request.MallID, isRedeeming, redeemCodeDetail == null ? 0 : redeemCodeDetail.SkuID);

            if (currentCardLevel.ID != 0)
            {
                //如果当前卡级已经失效,则不返回
                if (CardLevelList.Exists(x => x.ID == currentCardLevel.ID))
                {
                    var cuCardLevel = Mc.Util.ModelConverter.ConvertObject<CardLevel, ContractModel.ClientApp.Public.CardLevel>(currentCardLevel);

                    CardLevelList = CardLevelList.Where(A => A.ID != currentCardLevel.ID).ToList();

                    CardLevelList.Insert(0, cuCardLevel);
                }
            }
            //如果指定某个卡级，则该卡级置顶
            if (request.CardLevelID != null && request.CardLevelID > 0)
            {
                var targetCardLevel = CardLevelList.FirstOrDefault(x => x.ID == request.CardLevelID);
                if (targetCardLevel != null)
                {
                    CardLevelList.Remove(targetCardLevel);
                    CardLevelList.Insert(0, targetCardLevel);
                }
            }

            response.Data.CardLevelList = CardLevelList;
            #endregion

            #region 兑换码兑换时返回值

            if (isRedeeming)
            {
                response.Data.IsRedeemCode = true;//兑换码兑换

                RedeemCode redeemCode = await RedeemCodeRepoAsync.GetOne(request.MallID, redeemCodeDetail.RedeemCodeID);

                if (redeemCode != null && redeemCodeDetail != null)
                {
                    response.Data.RedeemCodeTitle = redeemCode.Title;
                    response.Data.RedeemCode = redeemCodeDetail.RedeemCode;
                    response.Data.RedeemSkuID = redeemCodeDetail.SkuID;
                }
            }

            #endregion

            #endregion

            return response;
        }
        #endregion

        #region 兑换码检查
        /// <summary>
        /// 兑换码检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<OrderConfirmModel> CheckRedeemCode(OrderConfirmRequest request)
        {
            ResponseModel<OrderConfirmModel> response = new ResponseModel<OrderConfirmModel>();

            if (request == null || request.MallID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }

            if (string.IsNullOrEmpty(request.RedeemCode))
            {
                response.Code = CodeEnum.RedeemCodeIsNull.GetValue();
                return response;
            }
            request.RedeemCode = request.RedeemCode.Replace(" ", "");

            var redeemCodeDetail = RedeemCodeDetailRepoAsync.GetCodeByID(request.MallID, request.RedeemCode);

            if (redeemCodeDetail == null || redeemCodeDetail.RedeemCodeStatus != RedeemCodeStatus.NotRedeem)
            {
                response.Code = CodeEnum.RedeemCodeNotExistOrRedeemed.GetValue();
                return response;
            }

            return response;
        }
        #endregion

        #region 获取此商场的付费会员协议配置内容
        /// <summary>
        /// 获取此商场的付费会员协议配置内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<Tuple<string, string>>> GetAgreement(GetAgreementRequest request)
        {
            ResponseModel<Tuple<string, string>> response = new ResponseModel<Tuple<string, string>>();
            #region 参数校验
            if (request == null || request.MallID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }
            #endregion

            #region 获取此商场的付费会员协议内容
            var mProConfig = await MemberProConfigRepAsync.GetAgreement(request.MallID);
            if (mProConfig == null)
            {
                response.Code = CodeEnum.DataIsError.GetValue();
                return response;
            }
            #endregion

            #region 拼接结果集
            response.Data = new Tuple<string, string>(mProConfig.AgreementName, mProConfig.Agreement);
            #endregion

            return response;
        }
        #endregion

        #region 获取订单支付结果
        /// <summary>
        /// 获取支付结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetPayResultModel>> GetPayResult(GetPayResultRequest request)
        {
            ResponseModel<GetPayResultModel> response = new ResponseModel<GetPayResultModel>();

            #region 参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrEmpty(request.OrderNo))
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }
            #endregion

            #region 基础数据获取
            var order = await OrderRepAsync.GetByOrderNo(request.MallID, request.OrderNo);
            var mProConfig = await MemberProConfigRepAsync.GetBuyByInfo(request.MallID);
            if (order == null || mProConfig == null)
            {
                response.Code = CodeEnum.DataIsError.GetValue();
                response.Message = "未找到对应订单或配置";
                return response;
            }
            if (order.OrderStatus == OrderStatus.System_Close || order.OrderStatus == OrderStatus.User_Close)
            {
                response.Code = CodeEnum.OrderIsClose.GetValue();
                return response;
            }
            //判断当前用户是 购买 还是 续费
            var memberPlus = await MemberPlusRepAsync.GetUseByUID(request.MallID, order.UserID);
            #endregion

            response.Data = new GetPayResultModel();

            #region 如果有支付中心的支付单ID，且支付金额大于0，则去支付中心查询支付单状态
            if (order.TotalPrice > 0 && !string.IsNullOrWhiteSpace(order.PayOrderId))
            {
                var orderQueryRequest = new Mc.PayCenter.Protocol.Std.OrderQueryRequest()
                {
                    MallId = request.MallID,
                    OrderNo = request.OrderNo
                };
                var orderQueryResponse = Mc.PayCenter.Client.PayService.Instance.OrderStateQuery(orderQueryRequest);
                if (orderQueryResponse.Code != (int)CodeEnum.Success)
                {
                    response.Code = orderQueryResponse.Code;
                    response.Message = orderQueryResponse.Message;
                    return response;
                }

                #region 支付状态赋值
                switch (orderQueryResponse.Data.PayOrderState)
                {
                    case Mc.PayCenter.Enum.Std.PayState.Watting:
                        response.Data.PayOrderState = 1;
                        break;
                    case Mc.PayCenter.Enum.Std.PayState.Paying:
                        response.Data.PayOrderState = 2;
                        break;
                    case Mc.PayCenter.Enum.Std.PayState.Success:
                        response.Data.PayOrderState = 3;
                        break;
                    default:
                        response.Data.PayOrderState = 999;
                        break;
                }
                #endregion
            }
            else //如果没有跟支付中心交互，则表示不用付现金，直接从OrderTrade中取支付状态即可
            {
                if (order.OrderStatus == OrderStatus.Payed)
                {
                    response.Data.PayOrderState = 3;
                }
            }
            #endregion

            #region 拼接返回结果
            response.Data.OrderID = order.ID;
            response.Data.Title = mProConfig.Title;
            response.Data.PayOrderID = order.PayOrderId;
            response.Data.TotalPrice = order.TotalPrice;
            response.Data.TotalPoint = order.TotalPoint;
            response.Data.BuyCategory = 1;
            response.Data.RedirectURL = System.Web.HttpUtility.UrlDecode(order.RedirectURL);
            //当 有付费会员数据，且第一次购买时间距当前时间至少1个小时之前的，都属于续费
            if (memberPlus != null && memberPlus.FirstBuyTime.AddHours(1) < DateTime.Now)
            {
                response.Data.BuyCategory = 2;
            }
            //当order的支付类型为CDKey时，表示兑换码兑换
            if (order.BuyTheWayType == BuyTheWayType.CDKey)
            {
                response.Data.BuyCategory = 3;
            }

            #endregion

            return response;
        }
        #endregion

        #region 获取有效卡等级

        /// <summary>
        /// 获取有效卡等级
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="isRedeeming"></param>
        /// <param name="redeemCodeDetailSkuID"></param>
        /// <returns></returns>
        public async Task<List<ContractModel.ClientApp.Public.CardLevel>> GetValidCardLevel(long mallID, bool isRedeeming, long redeemCodeDetailSkuID)
        {
            //获取所有有效的卡等级信息列表
            var _CardLevelList = await cardLevelRepAsync.GetCardLevelList(mallID, isRedeeming, redeemCodeDetailSkuID);

            //过滤掉未配置价格规格 || 所有价格规格都失效的卡等级
            var _PriceSpec = await priceSpecRepositoryAsync.GetAllActivePriceSpecList(mallID, redeemCodeDetailSkuID);
            var _ActiveCardLevelIDs = _PriceSpec.Select(A => A.CardLevelID).Distinct().ToList();
            _CardLevelList = _CardLevelList.Where(A => _ActiveCardLevelIDs.Contains(A.ID)).ToList();

            var CardLevelList = new List<ContractModel.ClientApp.Public.CardLevel>();
            if (_CardLevelList != null && _CardLevelList.Count > 0)
            {
                CardLevelList = _CardLevelList.Select(x => Mc.Util.ModelConverter.ConvertObject<CardLevel, ContractModel.ClientApp.Public.CardLevel>(x)).ToList();

                ////排序值较大的价格规格靠前，所对应的卡级也靠前
                //_PriceSpec = _PriceSpec.Where(x => CardLevelList.Select(z => z.ID).ToList().Contains(x.CardLevelID)).ToList();
                //var bigRankPriceSpec = _PriceSpec.OrderByDescending(x => x.Rank).FirstOrDefault();
                //var bigRankCardLevel = CardLevelList.FirstOrDefault(x => x.ID == bigRankPriceSpec.CardLevelID);
                //CardLevelList = CardLevelList.Where(x => x.ID != bigRankCardLevel.ID).ToList();
                //CardLevelList.Insert(0, bigRankCardLevel);

            }

            return CardLevelList;
        }
        #endregion

        /// <summary>
        /// 获取付费会员操作类型
        /// </summary>
        /// <param name="memberPlus"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        private MemberPlusOperateType GetOperateType(MemberPlus memberPlus, DateTime nowTime, long selectCardLevelID, long skuID = 0)
        {
            MemberPlusOperateType operateType = MemberPlusOperateType.Pay;

            //表示兑换码兑换
            if (skuID > 0)
            {
                var priceSpec = priceSpecRepositoryAsync.GetAsync(A => A.ID == skuID);
                selectCardLevelID = priceSpec.Result.CardLevelID;
            }

            if (memberPlus == null || memberPlus.ID <= 0)
            {
                operateType = MemberPlusOperateType.Pay;//初次购买
            }
            else
            {
                if (memberPlus.ExpireTime < nowTime || memberPlus.MemberPlusStatus == MemberPlusStatus.Lost_Effect)
                {
                    operateType = MemberPlusOperateType.Activate;//激活
                }
                else
                {
                    if (memberPlus.CardLevelID != selectCardLevelID)
                    {
                        operateType = MemberPlusOperateType.ExchangeCardLevel;//切换卡级
                    }
                    else
                    {
                        operateType = MemberPlusOperateType.Renew;//续费
                    }
                }
            }
            return operateType;
        }
    }
}
