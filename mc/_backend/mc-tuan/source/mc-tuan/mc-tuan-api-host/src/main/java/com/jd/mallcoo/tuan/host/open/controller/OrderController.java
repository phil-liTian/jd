package com.jd.mallcoo.tuan.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.base.UserRequestBase;
import com.jd.mallcoo.tuan.api.contract.dto.*;
import com.jd.mallcoo.tuan.api.contract.request.*;
import com.jd.mallcoo.tuan.api.contract.response.*;
import com.jd.mallcoo.tuan.api.contract.response.ListModel;
import com.jd.mallcoo.tuan.api.core.client.PayCenterApiClient;
import com.jd.mallcoo.tuan.api.core.client.dto.GetCouponListByBusinessIDsOut;
import com.jd.mallcoo.tuan.api.core.client.request.OrderQueryRequest;
import com.jd.mallcoo.tuan.api.core.client.response.CVRByMallIDAndIDs;
import com.jd.mallcoo.tuan.api.core.client.response.PayOrderStatus;
import com.jd.mallcoo.tuan.api.core.service.*;
import com.jd.mallcoo.tuan.common.cache.CacheConst;
import com.jd.mallcoo.tuan.common.cache.RedisService;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.utils.*;
import com.jd.mallcoo.tuan.pojo.mongo.GlobalConfig;
import com.jd.mallcoo.tuan.pojo.mongo.GoodsInfo;
import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderGoodsInfo;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.LoginUtil;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.apache.commons.lang3.StringUtils;
import org.apache.commons.lang3.math.NumberUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;
import reactor.util.function.Tuple3;

import javax.swing.*;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

@RestController
@RequestMapping("/Order/")
@Tag(name = "订单管理")
public class OrderController {

    @Autowired
    private OrderPayService orderPayService;
    @Autowired
    private TuanSettingService tuanSettingService;
    @Autowired
    private OrderCommonService orderCommonService;
    @Autowired
    private OrderRefundService orderRefundService;
    @Autowired
    private TuanQueryService tuanQueryService;
    @Autowired
    private RedisService redisService;
    @Autowired
    private CaptchaService captchaService;
    @Autowired
    private UserRiskService userRiskService;
    @Autowired
    private Coupon2Service coupon2Service;
    @Autowired
    private MallService mallService;
    @Autowired
    private PayCenterApiClient payCenterApiClient;

    @PostMapping("CreateNew")
    @Operation(summary = "创建订单(支付中心版接口)")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<CreateModel> createNew(@RequestBody CreateRequest request) {
        try {
            if (request == null) {
                return ResultVOUtil.fail(CodeEnum.OrderCreateRequestEmpty);
            }

            //先判断团购库存是否还有
            TuanOffer tuan = tuanQueryService.getTuan(request.getTuanId(), true);
            //由于拼团库存处理方式为库存一次性库存扣减，所以不能通过剩余库存处理
            if (tuan.getType() != TuanType.Group.getCode()) {
                if (tuan.getStock() < 1) {
                    //此团购已售罄
                    return ResultVOUtil.fail(CodeEnum.TuanSaleout);
                }
                // 判断 团购 支持积分抵扣 积分大于0 且
                if (tuan.getType() == TuanType.Common.getCode() && tuan.getIsAllowScoreDeduct() && tuan.getTuanPayScore() > 0 && tuan.getIsAllowDynamicDeduct() != null && !tuan.getIsAllowDynamicDeduct()) {
                    String mess = "此团购仅支持混合支付";
                    BigDecimal scorePrice;
                    if (!request.getIsUseScroe()) {
                        return ResultVOUtil.fail(CodeEnum.ScoreDeductFailed.getCode(), mess);
                    }
                    // 未开启会员优惠的情况下才去做判断
                    if (!tuan.getIsOpenMemberLevelDiscount()) {
                        if (StringUtils.isBlank(request.getScorePrice())) {
                            return ResultVOUtil.fail(CodeEnum.ScoreDeductFailed.getCode(), mess);
                        }
                        if (!NumberUtils.isCreatable(request.getScorePrice())) {
                            return ResultVOUtil.fail(CodeEnum.ScoreDeductFailed.getCode(), mess);
                        }
                        scorePrice = new BigDecimal(request.getScorePrice());
                        BigDecimal tuanPayAmount = request.getTuanPrice().multiply(BigDecimal.valueOf(request.getCount())).subtract(scorePrice);
                        if (tuanPayAmount.compareTo(BigDecimal.ZERO) < 0) {
                            return ResultVOUtil.fail(CodeEnum.ScoreDeductFailed.getCode(), mess);
                        }
                        // 团购 需要支付积分，动态积分未打开
                        if (request.getUsedScore() < 1 || (request.getUsedScore() != tuan.getTuanPayScore() * request.getCount()) || (tuan.getTuanPayAmount().multiply(BigDecimal.valueOf(request.getCount())).setScale(2, RoundingMode.HALF_UP).compareTo(tuanPayAmount.setScale(2, RoundingMode.HALF_UP)) != 0)) {
                            return ResultVOUtil.fail(CodeEnum.ScoreDeductFailed.getCode(), mess);
                        }
                    }
                }
                //限流要求
                String tuanLimitCacheKey = String.format(CacheConst.TuanLimitCacheKey, request.getTuanId());
                //限流数-1，准备按需要测试，如果当前没有缓存，是否可以进去，目前看起来，如果没有数据，会直接下单失败
                if (redisService.hasKey(tuanLimitCacheKey) && redisService.decrementValue(tuanLimitCacheKey, 1) < 0) {
                    //此流量超过上限
                    return ResultVOUtil.fail(CodeEnum.CreateOrderLimited);
                }
            }

            ResultVO<CreateModel> captchResult = captchaService.checkCaptcha(request);
            if (captchResult == null || captchResult.code != CodeEnum.SUCCESS.getCode()) {
                return captchResult;
            }
            request.setUserId(LoginUtil.getUserId());
            ResultVO<OrderDetailDto> res = orderPayService.createOrderForPayCenter(request);
            userRiskService.analysisResponse(request.getMallId(), request.getUserId(), res.code);
            if (res.code == CodeEnum.SUCCESS.getCode()) {
                var order = res.data;
                boolean isFullScorePayment = order.getTotalPrice().compareTo(BigDecimal.ZERO) > 0 && order.getPayCash().compareTo(BigDecimal.ZERO) <= 0 && order.getUsedScore().compareTo(BigDecimal.ZERO) > 0;
                CreateModel model = new CreateModel();
                model.setOrderId(order.getId());
                model.setPayOrderCreated(order.isPayOrderCreated());
                model.setIsFullScorePayment(isFullScorePayment);
                model.setPayOrderId(order.getPayOrderId());
                return ResultVOUtil.create(res.code, res.msg, model);
            } else {
                return ResultVOUtil.fail((int) res.code, res.msg);
            }
        } catch (Exception ex) {
            return ResultVOUtil.fail(501, ex.toString());
        }
    }

    /**
     * 刷新图形验证码
     */
    @PostMapping("RefreshCaptch")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<CaptchModel> refreshCaptch(@RequestBody UserRequestBase request) {
        var captch = captchaService.newCaptcha(request.getMallId());
        CaptchModel captchModel = new CaptchModel();
        captchModel.setCaptch(captch.getData().getImage());
        captchModel.setCaptchKey(captch.getData().getKeyword());

        return ResultVOUtil.success(captchModel);
    }

    @PostMapping("CreatePayOrder")
    @Operation(summary = "创建支付单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<Integer> createPayOrder(@RequestBody CreatePayOrderRequest request) {
        if (request == null || StringUtils.isEmpty(request.getId())) {
            return ResultVOUtil.fail(CodeEnum.CreatePayOrderRequestEmpty);
        }
        return orderPayService.createPayOrder(request);
    }

    /**
     * 订单详情
     */
    @PostMapping("TuanDetail")
    @Operation(summary = "订单详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<TuanOrderDetailModel> tuanDetail(@RequestBody TuanOrderDetailRequest request) {
        request.setUserId(LoginUtil.getUserId());
        if (StringUtils.isEmpty(request.getOrderId())) {
            return ResultVOUtil.fail(CodeEnum.OrderIdEmpty);
        }
        Order order = orderCommonService.getOrder(request.getOrderId());
        if (order == null) {
            return ResultVOUtil.fail(CodeEnum.OrderNotFound);
        }
        //只是判断券是否支持过期自动退款，所以此处可以使用缓存，因为团购的券是否过期自动退款是不会变化的
        TuanOffer tuan = tuanQueryService.getTuan(order.getTuanId(), true);
        if (tuan == null) {
            return ResultVOUtil.fail(CodeEnum.TuanNotFound);
        }
        List<OrderItem> orderItems = orderCommonService.getOrderItems(request.getOrderId());
        if (orderItems == null || orderItems.isEmpty()) {
            return ResultVOUtil.fail(CodeEnum.OrderItemNotFound);
        }

        List<String> orderItemIds = orderItems.stream().map(OrderItem::getId).collect(Collectors.toList());

        List<OrderGoodsInfo> orderGoods = orderCommonService.getOrderGoodsInfosByOrderItemIds(orderItemIds);
        if (orderGoods == null || orderGoods.isEmpty()) {
            return ResultVOUtil.fail(CodeEnum.NoGoodsInfos);
        }

        TuanOrderDetailModel data = new TuanOrderDetailModel();
        data.setOrder(tuanQueryService.convertDto(order));
        List<OrderItemDto> itemDtoList = new ArrayList<>(orderItems.size());

        //分页获取所有订单项对应的券数据
        int pageSize = 10;

        int total = orderItemIds.size();
        int curPage = 1;
        int totalPage = 0;
        if (total % pageSize == 0) {
            totalPage = total / pageSize;
        } else {
            totalPage = (total / pageSize) + 1;
        }

        Map<String, List<GetCouponListByBusinessIDsOut>> allCoupons = new HashMap<>();

        while (curPage <= totalPage) {
            Map<String, List<GetCouponListByBusinessIDsOut>> coupons = coupon2Service.getCouponList(order.getMallId(), LoginUtil.getUserId(), orderItemIds.stream().skip((long) pageSize * (curPage - 1)).limit(pageSize).collect(Collectors.toList()));
            if (coupons != null && !coupons.isEmpty()) {
                allCoupons.putAll(coupons);
            }
            curPage++;
        }

        boolean refundExpire = order.getRefundAvailableTime().isAfter(TimeUtil.MinValue) && order.getRefundAvailableTime().isBefore(LocalDateTime.now());
        List<String> bussinessIds = new ArrayList<>();
        int totalOrderItemCount = orderItems.size();
        int refundedOrderItemCount = 0;
        //遍历每个订单项，按过滤条件获取对应的券数据
        for (OrderItem orderItem : orderItems) {
            OrderItemDto dto = tuanQueryService.convertDto(orderItem);
            dto.setExpireAutoRefund(tuan.getExpireAutoRefund());

            List<GetCouponListByBusinessIDsOut> couponList = new ArrayList<>();

            if (allCoupons.containsKey(orderItem.getId())) {
                //找到订单项下边的所有券列表
                couponList = allCoupons.get(orderItem.getId());
                if (!couponList.isEmpty()) {
                    boolean isRefund = (orderItem.getRefundStatus() == OrderRefundStatus.Auditing.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.Refunded.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.WaitRefund.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.ManualRefund.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.RefundApplying.getCode());

                    List<OrderGoodsInfo> orderItemGoods = orderGoods.stream().filter(p -> p.getOrderItemId().equals(orderItem.getId())).toList();
                    //没有退款，券状态正常，团购允许随时退款，订单项下的券均已发券
                    if (!isRefund && couponList.stream().allMatch(x -> (x.getUseState() == UseCouponState.Normal.getCode() || x.getUseState() == UseCouponState.Expire.getCode()) && x.getState() == CouponStatusEnum.NORMAL.getCode()) && tuan.getCanRefund() && !orderItemGoods.isEmpty() && couponList.size() == orderItemGoods.size()) {
                        data.getOrder().setCanRefund(true);
                    }
                }
            }

            if (orderItem.getRefundStatus() == OrderRefundStatus.Refunded.getCode()) {
                refundedOrderItemCount++;
            }

            //是否添加订单项
            boolean isAddOrderItem = true;

            switch (CommonEnum.getEnum(request.getCouponFilterStatus(), CouponFilterStatus.class)) {
                //未使用
                case Normal:
                    //过滤出订单项中所有未使用的券
                    couponList = couponList.stream().filter(x -> x.getUseState() == UseCouponState.Normal.getCode() && x.getState() == CouponStatusEnum.NORMAL.getCode()).collect(Collectors.toList());
                    //没有券，则删除
                    if (couponList.isEmpty()) {
                        isAddOrderItem = false;
                    }
                    break;
                //已经使用
                case Used:
                    //过滤出订单项中所有已使用的券
                    couponList = couponList.stream().filter(x -> x.getUseState() == UseCouponState.Used.getCode()).collect(Collectors.toList());
                    //没有券，则删除
                    if (couponList.isEmpty()) {
                        isAddOrderItem = false;
                    }
                    break;
                //退款
                case Refunded:
                    //订单项退款状态为退款中或退款完成，才是有效退款数据
                    if (orderItem.getRefundStatus() == OrderRefundStatus.Auditing.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.Refunded.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.WaitRefund.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.ManualRefund.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.RefundApplying.getCode()) {
                        dto.setIsRefund(true);
                        couponList.forEach(x -> x.setUseState(UseCouponState.GroupbuyCancel.getCode()));
                    } else {
                        //否则，清空数据，不是有效退款数据
                        couponList = null;
                        isAddOrderItem = false;
                    }
                    break;
                //全部，默认就全部数据，不过滤,只判断下IsRefund
                case None:
                    if (orderItem.getRefundStatus() == OrderRefundStatus.Auditing.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.Refunded.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.WaitRefund.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.ManualRefund.getCode() ||
                            orderItem.getRefundStatus() == OrderRefundStatus.RefundApplying.getCode()) {
                        dto.setIsRefund(true);
                    }
                    break;
                default:
                    throw new IllegalArgumentException();
            }
            //没有券，则删除
            if (!isAddOrderItem) {
                continue;
            }

            if (!couponList.isEmpty()) {
                //经过过滤后，还有数据才算是有效的券和订单项数据
                dto.setCoupons(couponList.stream().map(c -> {
                    CouponDetail detail = new CouponDetail();
                    detail.setCardVcode(c.getVCode());
                    detail.setCouponId(c.getCviid());
                    detail.setCouponStatus(EnumUtil.getDesc(c.getUseState(), UseCouponState.class));
                    detail.setName(c.getName());
                    detail.setImgUrl(c.getCodeUrl());
                    return detail;
                }).collect(Collectors.toList()));
            }
            itemDtoList.add(dto);

            if (!dto.getCanRefund()) {
                continue;
            }
            if (refundExpire) {
                dto.setInAvailableReason("退款期限已过");
                dto.setRefundAvailable(false);
            } else {
                bussinessIds.add(orderItem.getId());
            }
        }

        if (refundedOrderItemCount == totalOrderItemCount) {
            data.getOrder().setAllRefunded(true);
        }
        if (!bussinessIds.isEmpty()) {
            List<Tuple3<String, Boolean, String>> couponCanRefund = coupon2Service.batchCanReturnCouponAsyncV2(request.getMallId(), request.getUserId(), bussinessIds);
            if (couponCanRefund != null && !couponCanRefund.isEmpty()) {
                for (Tuple3<String, Boolean, String> tuple : couponCanRefund) {
                    OrderItemDto dto = itemDtoList.stream().filter(c -> c.getId().equals(tuple.getT1())).findFirst().orElse(null);
                    if (dto != null) {
                        dto.setRefundAvailable(tuple.getT2());
                        if (!dto.getRefundAvailable()) {
                            dto.setInAvailableReason(tuple.getT3());
                        }
                    }
                }
            }
        }
        //设置团购单顺序号
        int index = 1;
        for (OrderItemDto orderItemDto : itemDtoList) {
            orderItemDto.setSequenceCode(index++);
        }

        List<RefundOrder> refundOrderList = new ArrayList<>();
        //退款单Id列表
        List<String> refundorderIdList = itemDtoList.stream().map(OrderItemDto::getRefundOrderId).distinct().toList();
        if (!refundorderIdList.isEmpty()) {
            refundOrderList = orderRefundService.getRefundOrderByMallIdOrderId(request.getOrderId(), request.getMallId());
        }
        for (int i = 0; i < itemDtoList.size(); i++) {
            OrderItemDto orderItemDto = itemDtoList.get(i);
            if (orderItemDto.getIsCalculate() || orderItemDto.getIsRefund() == false) {
                continue;
            }
            String refundOrderId = orderItemDto.getRefundOrderId();
            Integer orderRefundStatus = orderItemDto.getRefundStatus();
            Integer scoreReturnStatus = OrderResourceStatus.None.getCode();
            BigDecimal returnedScore = BigDecimal.ZERO;
            BigDecimal returnedCash = BigDecimal.ZERO;
            //退款信息
            if (refundOrderList != null && !refundOrderList.isEmpty()) {
                RefundOrder refundOrder = refundOrderList.stream().filter(it -> it.getId().equals(refundOrderId)).findFirst().orElse(null);
                if (refundOrder != null) {
                    if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0 && orderItemDto.getRefundStatus() != OrderRefundStatus.Auditing.getCode() && orderItemDto.getRefundStatus() != OrderRefundStatus.RefundApplying.getCode()) {
                        if (refundOrder.getScoreRefundStatus() == OrderResourceStatus.Returned.getCode()) {
                            returnedScore = refundOrder.getScore();
                        } else {
                            orderRefundStatus = OrderRefundStatus.WaitRefund.getCode();
                        }
                    }
                    returnedCash = refundOrder.getCash();
                    scoreReturnStatus = refundOrder.getScoreRefundStatus();
                }
            }
            var removeList = itemDtoList.stream().filter(x -> Objects.equals(x.getRefundOrderId(), refundOrderId)).toList();
            int removeCount = removeList.size();
            itemDtoList.removeAll(removeList);
            OrderItemDto newOrderItemDto = new OrderItemDto();
            newOrderItemDto.setRefundOrderId(refundOrderId);
            newOrderItemDto.setSequenceCodeText(String.valueOf(removeCount));
            newOrderItemDto.setIsCalculate(true);
            newOrderItemDto.setRefundStatus(orderRefundStatus);
            newOrderItemDto.setIsRefund(true);
            newOrderItemDto.setSequenceCodeScore(returnedScore);
            newOrderItemDto.setScoreReturnStatus(scoreReturnStatus);
            newOrderItemDto.setSequenceRefundedCash(returnedCash);
            itemDtoList.add(i, newOrderItemDto);
        }
        data.setOrders(itemDtoList);
        return ResultVOUtil.success(data);
    }

    /**
     * 订单详情
     */
    @PostMapping("Detail")
    @Operation(summary = "订单详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<DetailModel> detail(@RequestBody DetailRequest request) {
        request.setUserId(LoginUtil.getUserId());
        if (StringUtils.isEmpty(request.getOrderId())) {
            return ResultVOUtil.fail(CodeEnum.OrderIdEmpty);
        }
        Order order = orderCommonService.getOrder(request.getOrderId());
        if (order == null) {
            return ResultVOUtil.fail(CodeEnum.OrderNotFound);
        }

        //查询团购商品信息
        List<GoodsInfo> tuanGoodsInfos = tuanQueryService.getTuanGoodsInfos(order.getTuanId(), true);
        if (tuanGoodsInfos == null || tuanGoodsInfos.isEmpty()) {
            return ResultVOUtil.fail(CodeEnum.TuanGoodsInfoNotFound);
        }

        List<OrderItem> orderItems = orderCommonService.getOrderItems(request.getOrderId());
        if (orderItems == null || orderItems.isEmpty()) {
            return ResultVOUtil.fail(CodeEnum.OrderItemNotFound);
        }

        DetailModel data = new DetailModel();
        data.setNewPay(tuanSettingService.useNewPay(request.getMallId()));
        data.setOrder(tuanQueryService.convertDto(order));

        int pageSize = 10;
        List<String> orderItemIds = orderItems.stream().map(OrderItem::getId).collect(Collectors.toList());
        int total = orderItemIds.size();
        int curPage = 1;
        int totalPage = 0;
        if (total % pageSize == 0) {
            totalPage = total / pageSize;
        } else {
            totalPage = (total / pageSize) + 1;
        }
        List<GetCouponListByBusinessIDsOut> couponList = new ArrayList<>();
        while (curPage <= totalPage) {
            Map<String, List<GetCouponListByBusinessIDsOut>> coupons = coupon2Service.getCouponList(order.getMallId(), LoginUtil.getUserId(), orderItemIds.stream().skip((long) pageSize * (curPage - 1)).limit(pageSize).collect(Collectors.toList()));
            if (coupons != null && !coupons.isEmpty()) {
                for (Map.Entry<String, List<GetCouponListByBusinessIDsOut>> couponItem : coupons.entrySet()) {
                    List<GetCouponListByBusinessIDsOut> couponItemList = couponItem.getValue();
                    if (couponItemList != null && !couponItemList.isEmpty()) {
                        couponList.addAll(couponItemList);
                    }
                }
            }
            curPage++;
        }

        List<TuanGoodsInfoDto> goodsInfoDtoList = new ArrayList<>();

        //已支付状态下，判断是否已发券(拼单订单只有等到拼单成功才会发券)
        boolean isDelivered = false;
        if (order.getTuanType() == TuanType.Group.getCode() && order.getGroupId() > 0) {
            if (order.getGroupStatus() == GroupStatus.SpellSuccess.getCode()) {
                isDelivered = true;
            }
        } else {
            isDelivered = true;
        }

        if (order.getOrderStatus() == OrderStatus.Payed.getCode() && isDelivered || order.getOrderStatus() == OrderStatus.Deliveried.getCode()) {
            //已经支付，从卡券获取数据
            int totalCount = orderItems.size();
            for (GoodsInfo tuanGoodsInfo : tuanGoodsInfos) {
                //根据券规则ID获取券数据列表
                int remainingCount = 0;
                String imageUrl = "";
                String vcode = "";
                String expDate = "";
                String goodsName = "";
                List<GetCouponListByBusinessIDsOut> goodsCouponList = couponList.stream().filter(x -> x.getCouponRuleId() == (tuanGoodsInfo.getCvrId())).toList();
                if (!goodsCouponList.isEmpty()) {
                    //在未使用券中取第一个数据
                    expDate = goodsCouponList.get(0).getEnableTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd"))
                            + "至" + goodsCouponList.get(0).getOverdueTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")) + "有效";
                    goodsName = goodsCouponList.get(0).getName();
                    List<GetCouponListByBusinessIDsOut> remainingList = goodsCouponList
                            .stream().filter(c -> c.getUseState() == UseCouponState.Normal.getCode() && c.getState() == CouponStatusEnum.NORMAL.getCode()).toList();
                    if (!remainingList.isEmpty()) {
                        imageUrl = remainingList.get(0).getCodeUrl();
                        vcode = remainingList.get(0).getVCode();
                        remainingCount = remainingList.size();
                    }

                    TuanGoodsInfoDto goodsInfo = new TuanGoodsInfoDto();
                    goodsInfo.setGoodsName(goodsName);
                    goodsInfo.setCardVoucherType(tuanGoodsInfo.getCardVoucherTypeId());
                    goodsInfo.setCardVoucherTypeShort(CouponUtil.getCouponTypeShort(CommonEnum.getEnum(tuanGoodsInfo.getCardVoucherTypeId(), CardVoucherType.class)));
                    goodsInfo.setRemainingCount(remainingCount);
                    goodsInfo.setTotalCount(totalCount);
                    goodsInfo.setImageUrl(imageUrl);
                    goodsInfo.setCardVcode(vcode);
                    goodsInfo.setExpDate(expDate);
                    goodsInfo.setCouponPutId(tuanGoodsInfo.getCouponPutId());
                    goodsInfo.setBusinessIDList(orderItemIds);
                    goodsInfoDtoList.add(goodsInfo);
                }
            }
        } else {
            //未支付或订单关闭,从卡券规则获取数据
            List<CVRByMallIDAndIDs> couponRuleList =
                    coupon2Service.getBatchCVRByMallIDAndID(order.getMallId(), tuanGoodsInfos.stream().map(GoodsInfo::getCvrId).collect(Collectors.toList()));
            if (couponRuleList != null && !couponRuleList.isEmpty()) {
                for (CVRByMallIDAndIDs couponRule : couponRuleList) {
                    GoodsInfo tuangoodInfo = tuanGoodsInfos.stream().filter(it -> it.getCvrId() == (couponRule.getCVRID())).findFirst().orElse(null);

                    TuanGoodsInfoDto goodsInfo = new TuanGoodsInfoDto();
                    goodsInfo.setGoodsName(couponRule.getName());
                    goodsInfo.setCardVoucherTypeShort(
                            CouponUtil.getCouponTypeShort(CommonEnum.getEnum(couponRule.getType(), CardVoucherType.class)));
                    goodsInfo.setExpDate(couponRule.getExpDate());
                    goodsInfo.setCouponPutId(tuangoodInfo != null && tuangoodInfo.getCouponPutId() > 0 ? tuangoodInfo.getCouponPutId() : 0);
                    goodsInfoDtoList.add(goodsInfo);
                }
            }
        }

        data.setGoodsInfos(goodsInfoDtoList);

        if (order.getOrderStatus() == OrderStatus.Created.getCode()) {
            String rawStr = String.format("mid=%s&m=%s&orderno=%s&totalamount=%s%s", request.getMallId(), LoginUtil.getUserId(), order.getId(), order.getPayCash(), "*&^%%^uhgfg7645FGJH745F$%&^");
            data.setSign(McUtilEncryptHelper.md5EncryptTo32(rawStr).toUpperCase());
        }

        String phone = mallService.getMallTelphone(request.getMallId());
        data.setPhone(phone);
        //默认开启买家留言
        boolean isOpenBuyerMsg = true;

        //获取全局配置
        GlobalConfig globalconfig = tuanQueryService.getGlobalConfig(request.getMallId());
        //是否展示买家留言
        if (globalconfig != null && globalconfig.getIsOpenBuyerMsg() != null && !globalconfig.getIsOpenBuyerMsg()) {
            isOpenBuyerMsg = false;
        }
        data.setOpenBuyerMsg(isOpenBuyerMsg);

        //获取订单扩展，如果有买家留言，则查该团购的买家留言标题
        OrderExtend orderExtend = orderCommonService.getOrderExtend(order.getId());

        if (isOpenBuyerMsg) {
            data.getOrder().setBuyerMsg(orderExtend != null ? orderExtend.getBuyerMessage() : "");
            TuanOffer tuan = tuanQueryService.getTuan(order.getTuanId(), false);
            data.getOrder().setBuyerMsgTitle(tuan.getBuyerMessageTitle() != null ? tuan.getBuyerMessageTitle() : "");
        }
        //会员优惠金额
        data.getOrder().setMemberDiscountPrice(orderExtend != null ? orderExtend.getMemberDiscountPrice() : BigDecimal.ZERO);
        data.getOrder().setPaidMemberDiscountPrice(orderExtend != null ? orderExtend.getPaidMemberDiscountPrice() : BigDecimal.ZERO);
        //支付中心订单号
        data.getOrder().setPayOrderId(orderExtend != null ? orderExtend.getPayOrderId() : "");

        return ResultVOUtil.success(data);
    }

    /**
     * 订单列表
     */
    @PostMapping("ListById")
    @Operation(summary = "订单列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<List<OrderDto>> listById(@RequestBody ListRequestById request) {
        if (request == null) {
            return ResultVOUtil.fail(CodeEnum.UserIdEmpty);
        }
        request.setUserId(LoginUtil.getUserId());
        List<Order> res = orderCommonService.getUserOrders(request.getMallId(), request.getUserId(), request.getCount(), request.getCutId(), request.getOrderStatus(), request.getPageIndex(), false);
        List<OrderDto> list = List.of();
        if (res != null && !res.isEmpty()) {
            list = res.stream().map(o -> tuanQueryService.convertDto(o)).toList();
        }
        return ResultVOUtil.success(list);
    }

    @PostMapping("ListById2")
    @Operation(summary = "订单列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<ListResponse2Model> listById2(@RequestBody ListRequestById request) {
        boolean isWxMin = request.getDataSource() != null && request.getDataSource() == 10;

        request.setUserId(LoginUtil.getUserId());
        List<Order> res = orderCommonService.getUserOrders(request.getMallId(), request.getUserId(), request.getCount(), request.getCutId(), request.getOrderStatus(), request.getPageIndex(), isWxMin);
        ListResponse2Model model = new ListResponse2Model();
        if (res != null && !res.isEmpty()) {
            model.setOrders(res.stream().map(o -> tuanQueryService.convertDto(o)).collect(Collectors.toList()));
            model.setNewPay(tuanSettingService.useNewPay(request.getMallId()));
        }

        return ResultVOUtil.success(model);
    }

    @PostMapping("CouponList")
    @Operation(summary = "查看券包")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<List<ListModel>> couponList(@RequestBody ListRequest request) {
        request.setUserId(LoginUtil.getUserId());
        List<GetCouponListByBusinessIDsOut> result = coupon2Service.getCouponList(request.getMallId(), request.getUserId(), request.getOrderId());
        if (result != null) {
            List<ListModel> list = result.stream().map(item -> {
                ListModel model = new ListModel();
                model.setId(item.getCviid());
                model.setLifeTime(item.getValidityPeriodDesc());
                model.setName(item.getName());
                model.setType(item.getType());
                return model;
            }).collect(Collectors.toList());

            return ResultVOUtil.success(list);
        } else {
            return ResultVOUtil.fail("获取数据失败");
        }
    }

    @PostMapping("CouponListByOrder")
    @Operation(summary = "根据订单查看券包")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<List<OrderItemCoupon>> couponListByOrder(@RequestBody ListRequest request) {
        List<OrderItem> orders = orderCommonService.getOrderItems(request.getOrderId());
        List<String> oids = orders != null ? orders.stream().map(OrderItem::getId).collect(Collectors.toList()) : new ArrayList<>();
        if (oids.isEmpty()) {
            return ResultVOUtil.fail("未找到订单信息");
        }

        request.setUserId(LoginUtil.getUserId());
        Map<String, List<GetCouponListByBusinessIDsOut>> result = coupon2Service.getCouponList(request.getMallId(), request.getUserId(), oids);
        if (result != null) {
            List<OrderItemCoupon> list = result.entrySet().stream().map(t -> {
                OrderItemCoupon orderItemCoupon = new OrderItemCoupon();
                orderItemCoupon.setOrderItemId(t.getKey());
                orderItemCoupon.setList(t.getValue().stream().map(a -> {
                    CouponDetail detail = new CouponDetail();
                    detail.setCardVcode("");
                    detail.setCouponId(0L);
                    detail.setCouponStatus("");
                    return detail;
                }).collect(Collectors.toList()));
                return orderItemCoupon;
            }).collect(Collectors.toList());

            return ResultVOUtil.success(list);
        } else {
            return ResultVOUtil.fail("获取数据失败");
        }
    }

    /**
     * 查询支付结果
     */
    @PostMapping("GetPayResult")
    @Operation(summary = "查询支付结果")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<PayResult> getPayResult(@RequestBody ListRequest request) {
        Order order = orderCommonService.getOrder(request.getOrderId());
        if (order == null) {
            return ResultVOUtil.fail(CodeEnum.OrderNotFound);
        }

        boolean payed = false;
        if (order.getCashPayStatus() == MoneyPayStatus.Payed.getCode()) {
            payed = true;
        } else if (order.isPayOrderCreated()) {
            try {
                OrderQueryRequest queryRequest = new OrderQueryRequest();
                queryRequest.setMallId(request.getMallId());
                queryRequest.setOrderNo(request.getOrderId());
                ResponseModel<PayOrderStatus> queryResult = payCenterApiClient.orderStateQuery(queryRequest);

                payed = queryResult != null && queryResult.getCode() == 1 && queryResult.getData() != null && queryResult.getData().getPayOrderState() == PayState.Success.getCode();
            } catch (Exception e) {
                // 忽略异常
            }
        }

        // 订单已关闭，交易失败
        if (order.getOrderStatus() == OrderStatus.GroupExpire.getCode() || order.getOrderStatus() == OrderStatus.Expire.getCode()
                || order.getOrderStatus() == OrderStatus.ScoreDeductFailed.getCode() || order.getOrderStatus() == OrderStatus.UserCanceled.getCode()) {
            payed = false;
        }

        long groupId = order.getGroupId() > 0 ? order.getGroupId() : 0;
        PayResult data = new PayResult();
        data.setPayed(payed);
        data.setCoupons(new ArrayList<>());
        data.setGroupId(groupId);
        data.setTuanId(order.getTuanId());
        data.setTuanType(order.getTuanType());
        data.setScoreStatus(OrderResourceStatus.None.getCode());
        data.setUsedScore(false);

        // 支付成功，获取券信息
        if (payed) {
            if (order.getUsedScore() > 0) {
                data.setUsedScore(true);
                data.setScoreStatus(order.getScoreStatus());
            }

            try {
                List<OrderItem> orderItems = orderCommonService.getOrderItems(request.getOrderId());
                List<String> oids = orderItems.stream().map(OrderItem::getId).collect(Collectors.toList());
                Map<String, List<GetCouponListByBusinessIDsOut>> coupons = coupon2Service.getCouponList(order.getMallId(), LoginUtil.getUserId(), oids);
                if (coupons != null) {
                    for (Map.Entry<String, List<GetCouponListByBusinessIDsOut>> coupon : coupons.entrySet()) {
                        List<CouponDetail> couponDetails = coupon.getValue().stream()
                                .filter(c -> c.getVCode() != null && !c.getVCode().isEmpty())
                                .map(c -> {
                                    CouponDetail detail = new CouponDetail();
                                    detail.setCardVcode(c.getVCode());
                                    detail.setCouponId(c.getCviid());
                                    detail.setCouponStatus(EnumUtil.getDesc(c.getUseState(), UseCouponState.class));
                                    detail.setName(c.getName());
                                    detail.setImgUrl(c.getCodeUrl());
                                    return detail;
                                }).toList();
                        data.getCoupons().addAll(couponDetails);
                    }
                }
            } catch (Exception ex) {
                // 忽略异常
            }
        }

        return ResultVOUtil.success(data);
    }

    /**
     * 取消订单
     */
    @PostMapping("CancelOrder")
    @Operation(summary = "取消订单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<CancelOrderModel> cancelOrder(@RequestBody ListRequest request) {
        try {
            if (request == null) {
                return ResultVOUtil.fail(CodeEnum.OrderCreateRequestEmpty);
            }

            request.setUserId(LoginUtil.getUserId());
            ResultVO<Boolean> res = orderCommonService.cancelOrder(request);
            if (res.code == CodeEnum.SUCCESS.getCode()) {
                CancelOrderModel model = new CancelOrderModel();
                model.setOrderCanceled(res.data);
                return ResultVOUtil.success(model);
            } else {
                return ResultVOUtil.fail(res);
            }
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

}
