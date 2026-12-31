package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.dto.OrderDetailDto;
import com.jd.mallcoo.tuan.api.contract.dto.TuanBuyLimitDto;
import com.jd.mallcoo.tuan.api.contract.request.CreatePayOrderRequest;
import com.jd.mallcoo.tuan.api.contract.request.CreateRequest;
import com.jd.mallcoo.tuan.api.contract.response.MallCardGetResponse;
import com.jd.mallcoo.tuan.api.core.client.MarketingApiClient;
import com.jd.mallcoo.tuan.api.core.client.PayCenterApiClient;
import com.jd.mallcoo.tuan.api.core.client.UserApiClient;
import com.jd.mallcoo.tuan.api.core.client.dto.CreatOrderResActivityInfo;
import com.jd.mallcoo.tuan.api.core.client.dto.SharingDataExtend;
import com.jd.mallcoo.tuan.api.core.client.dto.SubPaymentOrder;
import com.jd.mallcoo.tuan.api.core.client.dto.SubsidyDataExtend;
import com.jd.mallcoo.tuan.api.core.client.request.*;
import com.jd.mallcoo.tuan.api.core.client.response.*;
import com.jd.mallcoo.tuan.api.core.repository.mongo.GroupFoundRepository;
import com.jd.mallcoo.tuan.api.core.repository.mongo.GroupItemRepository;
import com.jd.mallcoo.tuan.api.core.repository.mongo.OrderExtendRepository;
import com.jd.mallcoo.tuan.common.exception.BizException;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.api.core.repository.mysql.OrderRepository;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.utils.IdBuilderUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import com.jd.mallcoo.tuan.pojo.mongo.*;
import com.jd.mallcoo.tuan.pojo.mongo.model.BuyLimitExtend;
import com.jd.mallcoo.tuan.pojo.mongo.model.MallCardDiscountObj;
import com.jd.mallcoo.tuan.pojo.mongo.model.MallCardTypeObj;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import io.reactivex.rxjava3.functions.Function3;
import jakarta.annotation.PostConstruct;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Service;

@Service
public class OrderPayService {

    private final static Logger log = LoggerFactory.getLogger(OrderPayService.class);

    @PostConstruct
    public void init() {
        httpsPayResultUrl = "https:" + PayResultUrl;
        payResultUrl = "http:" + PayResultUrl;
    }

    @Value("${url.config.PayResultUrl}")
    private String PayResultUrl;
    @Value("${url.config.GroupDefaultAvatarUrl}")
    private String GroupDefaultAvatarUrl;
    private String httpsPayResultUrl;
    private String payResultUrl;

    @Autowired
    private TaskCenter taskCenter;
    @Autowired
    private RedissonClient redissonClient;
    @Autowired
    private OrderRepository orderRepository;
    @Autowired
    private OrderTransService orderTransService;
    @Autowired
    private TuanService tuanService;
    @Autowired
    private TuanQueryService tuanQueryService;
    @Autowired
    private UserRiskService userRiskService;
    @Autowired
    private MallService mallService;
    @Autowired
    private PayCenterApiClient payCenterApiClient;
    @Autowired
    private OrderExtendRepository orderExtendRepository;
    @Autowired
    private UserApiClient userApiClient;
    @Autowired
    private ClientUserService clientUserService;
    @Autowired
    private MemberService memberService;
    @Autowired
    private GroupFoundRepository groupFoundRepository;
    @Autowired
    private GroupItemRepository groupItemRepository;
    @Autowired
    private MarketingApiClient marketingApiClient;

    /**
     * 创建支付中心订单
     */
    public ResultVO<OrderDetailDto> createOrderForPayCenter(CreateRequest request) {
        return createOrderInternal(request, onCreateOrder());
    }

    private Function3<Order, GlobalConfig, CreateRequest, ResponseModel<Integer>> onCreateOrder() {
        // 这里返回的是“一段代码”，而不是这段代码的执行结果
        return (order, globalConfig, request) -> {
            ResponseModel<Integer> res = createPayOrderInternal(order, globalConfig, request.getSsl());
            if (res != null && res.getCode() == CodeEnum.SUCCESS.getCode()) {
                order.setPayOrderCreated(true);
            }
            return res;   // 别忘了把结果 return 出去
        };
    }

    /**
     * 创建支付中心支付单
     */
    public ResponseModel<Integer> createPayOrderInternal(Order order, GlobalConfig globalConfig, boolean ssl) {
        try {
            TuanOffer tuan = tuanQueryService.getTuan(order.getTuanId(), false);
            // 支持分账，适用合单下单
            if (tuan.getEnableShareProfit() != null && tuan.getEnableShareProfit() == true && globalConfig.getSharingConfig() != null && globalConfig.getSharingConfig().isEnableShareProfit()) {
                return createCombinePayOrder(order, tuan, globalConfig, ssl);
            } else {
                // 适用普通支付
                return createCommonPayOrder(order, tuan, ssl);
            }
        } catch (Exception ex) {
            log.error("", ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        }
    }

    /**
     * 异步创建支付中心合单订单
     */
    private ResponseModel<Integer> createCombinePayOrder(Order order, TuanOffer tuan, GlobalConfig globalConfig, boolean ssl) {
        CombineOrderRequest request = new CombineOrderRequest();
        request.setAmount(order.getPayCash());
        request.setTotalAmount(order.getPayCash());
        Map<String, String> body = new HashMap<>();
        body.put("tid", String.valueOf(order.getTuanId()));
        body.put("tname", order.getTuanName());
        request.setBody(body);
        request.setCreateTime(order.getCreateTime());
        request.setExpireMintues(getOrderExpireMinute(order));
        request.setExtendStr(String.format("{\"%s\":\"数量 x %s\",\"单价\":%s}", tuan.getName(), order.getBuyCount(), order.getTuanPrice()));

        switch (CommonEnum.getEnum(order.getTuanType(), TuanType.class)) {
            case Common:
                request.setOrderType("团购");
                break;
            case Flash:
                request.setOrderType("秒杀");
                break;
            case Group:
                request.setOrderType("拼团");
                if (order.getGroupId() > 0) {
                    request.setExtendStr(String.format("{\"%s\":\"数量 x %s\",\"单价\":%s}", tuan.getName(), order.getBuyCount(), order.getGroupPrice()));
                }
                break;
        }
        request.setMallId(order.getMallId());
        request.setOrderDes(order.getTuanName());
        request.setOrderNo(order.getId());
        request.setPayTarget(PayApp.Tuan.getCode());
        request.setProjectId(mallService.getProjectId(order.getMallId()));
        request.setAllowPaPayOnly(tuan.getAllowPaPayOnly());
        String payResultFormatUrl = ssl ? httpsPayResultUrl : payResultUrl;
        request.setReturnUrl(String.format(payResultFormatUrl, order.getMallId(), order.getId()));
        request.setUserId(order.getUserId());
        Map<String, String> routeParam = new HashMap<>();
        routeParam.put("tuanid", String.valueOf(order.getTuanId()));
        request.setRouteParam(routeParam);
        request.setCombineOrderNo(order.getId());

        List<SubPaymentOrder> paymentOrderList = new ArrayList<>();

        SubPaymentOrder subPaymentOrder = new SubPaymentOrder();
        subPaymentOrder.setOrderNo(order.getId());
        subPaymentOrder.setAmount(order.getPayCash());
        subPaymentOrder.setOrderDes(order.getTuanName());
        subPaymentOrder.setMchId(0L);
        subPaymentOrder.setShopId(0L);
        SharingDataExtend sharingDataExtend = new SharingDataExtend();
        sharingDataExtend.setNeedShare(true);
        sharingDataExtend.setNeedFreeze(true);
        sharingDataExtend.setSharingData(new ArrayList<>());
        sharingDataExtend.setNeedAsyncShare(true);
        subPaymentOrder.setSharingDataExtend(sharingDataExtend);
        subPaymentOrder.setSubsidyDataExtend(new SubsidyDataExtend());
        paymentOrderList.add(subPaymentOrder); // 支付中心支付

        request.setPaymentOrderList(paymentOrderList);
        ResponseModel<CombinePayOrderResponse> res = payCenterApiClient.createPayOrder(request);
        if (res.getCode() == 4104) { //支付单已存在
            res.setCode(CodeEnum.SUCCESS.getCode());
        }
        if (res.getCode() == 1) {
            // 更新orderextend payorderid
            OrderExtend orderExtend = new OrderExtend();
            orderExtend.setId(order.getId());
            orderExtend.setPayOrderId(res.getData().getPayOrderId());
            orderExtend.setEnableShareProfit(true);
            orderExtend.setAutoShareHours(globalConfig.getSharingConfig() != null ? globalConfig.getSharingConfig().getAutoShareHours() : 0);
            orderExtendRepository.insertOrderUpdate(orderExtend);
        }
        return new ResponseModel<>(res.getCode());
    }

    /**
     * 异步创建支付中心普通订单
     */
    private ResponseModel<Integer> createCommonPayOrder(Order order, TuanOffer tuan, boolean ssl) {
        PayOrderRequest request = new PayOrderRequest();
        request.setAmount(order.getPayCash());
        Map<String, String> body = new HashMap<>();
        body.put("tid", String.valueOf(order.getTuanId()));
        body.put("tname", order.getTuanName());
        request.setBody(body);
        request.setCreateTime(order.getCreateTime());
        request.setExpireMintues(getOrderExpireMinute(order));
        request.setExtendStr(String.format("{\"%s\":\"数量 x %s\",\"单价\":%s}", tuan.getName(), order.getBuyCount(), order.getTuanPrice()));
        switch (CommonEnum.getEnum(order.getTuanType(), TuanType.class)) {
            case Common:
                request.setOrderType("团购");
                break;
            case Flash:
                request.setOrderType("秒杀");
                break;
            case Group:
                request.setOrderType("拼团");
                if (order.getGroupId() > 0) {
                    request.setExtendStr(String.format("{\"%s\":\"数量 x %s\",\"单价\":%s}", tuan.getName(), order.getBuyCount(), order.getGroupPrice()));
                }
                break;
        }
        request.setMallId(order.getMallId());
        request.setOrderDes(order.getTuanName());
        request.setOrderNo(order.getId());
        request.setPayTarget(PayApp.Tuan.getCode());
        request.setProjectId(mallService.getProjectId(order.getMallId()));
        request.setAllowPaPayOnly(tuan.getAllowPaPayOnly());
        String payResultFormatUrl = ssl ? httpsPayResultUrl : payResultUrl;
        request.setReturnUrl(String.format(payResultFormatUrl, order.getMallId(), order.getId()));
        request.setUserId(order.getUserId());
        Map<String, String> routeParam = new HashMap<>();
        routeParam.put("tuanid", String.valueOf(order.getTuanId()));
        request.setRouteParam(routeParam);
        ResponseModel<PayOrderResponse> res = payCenterApiClient.createPayOrder(request);
        if (res.getCode() == 4104) { //支付单已存在
            res.setCode(CodeEnum.SUCCESS.getCode());
        }
        if (res.getCode() == 1) {
            // 更新orderextend payorderid
            OrderExtend orderExtend = new OrderExtend();
            orderExtend.setId(order.getId());
            orderExtend.setPayOrderId(res.getData().getPayOrderId());
            orderExtend.setEnableShareProfit(false);
            orderExtend.setAutoShareHours(0);
            orderExtendRepository.insertOrderUpdate(orderExtend);
        }
        return new ResponseModel<>(res.getCode());
    }

    /**
     * 创建支付中心订单
     */
    public ResultVO<OrderDetailDto> createOrderInternal(CreateRequest request, Function3<Order, GlobalConfig, CreateRequest, ResponseModel<Integer>> onCreate) {
        try {
            // 参数校验
            if (request.getTuanId() <= 0) {
                return ResultVOUtil.fail(CodeEnum.TuanIdEmpty);
            }
            if (request.getMallId() <= 0) {
                return ResultVOUtil.fail(CodeEnum.MallIdEmpty);
            }
            if (request.getUserId() <= 0) {
                return ResultVOUtil.fail(CodeEnum.UserIdEmpty);
            }
            if (request.getCount() <= 0) {
                return ResultVOUtil.fail(CodeEnum.BuyCountEmpty);
            }
            // todo config count
            if (request.getCount() > 99999) {
                return ResultVOUtil.fail(CodeEnum.BuyCountTooLarge);
            }
            if (request.getTuanPrice().compareTo(BigDecimal.ZERO) <= 0) {
                return ResultVOUtil.fail(CodeEnum.TuanPriceEmpty);
            }
            if (request.getTuanVersion() < 0) {
                return ResultVOUtil.fail(CodeEnum.TuanVersionError);
            }

            // 检查团购
            TuanOffer tuan = tuanQueryService.getTuan(request.getTuanId(), false);
            // 这边获取营销活动数据，并且覆盖团购数据
            tuan = tuanQueryService.getActivityDetail(tuan);

            String msgTitle = StringUtils.isEmpty(tuan.getBuyerMessageTitle()) ? "买家留言" : tuan.getBuyerMessageTitle();
            CodeEnum code = CodeEnum.SUCCESS;
            if (!checkTuanForPay(tuan, code)) {
                return ResultVOUtil.fail(code);
            }

            // 获取全局配置
            GlobalConfig globalconfig = tuanQueryService.getGlobalConfig(request.getMallId());

            // 支持分账
            if (globalconfig.getSharingConfig() != null && globalconfig.getSharingConfig().isEnableShareProfit() && tuan.getEnableShareProfit() != null && tuan.getEnableShareProfit() == true && !request.getIsSupportShareProfit()) {
                return ResultVOUtil.fail(CodeEnum.NeedTheNewestVersion);
            }
            // 是否展示买家留言
            boolean isOpenBuyerMsg = globalconfig.getIsOpenBuyerMsg() == null || globalconfig.getIsOpenBuyerMsg();

            if (isOpenBuyerMsg && tuan.getBuyerMessageRequired() && StringUtils.isBlank(request.getBuyerMessage())) {
                return ResultVOUtil.fail(CodeEnum.BuyerMsgEmpty, String.format(CodeEnum.BuyerMsgEmpty.getDesc(), msgTitle));
            }
            if (request.getBuyerMessage() != null && request.getBuyerMessage().length() > 2000) {
                return ResultVOUtil.fail(CodeEnum.BuyerMsgOutOfLength, String.format(CodeEnum.BuyerMsgOutOfLength.getDesc(), msgTitle));
            }

            if (tuan.getVersion() != request.getTuanVersion()) {
                return ResultVOUtil.fail(CodeEnum.TuanVersionChanged);
            }
            if (tuan.getMallId() != request.getMallId()) {
                return ResultVOUtil.fail(CodeEnum.ErrorMall);
            }

            // 检查个人
            // 是否开启限购
            if (tuan.getBuyLimitParams() != null && (tuan.getBuyLimitParams().getGeneralBuyLimit() > 0 || tuan.getBuyLimitParams().getDayBuyLimit() > 0 || tuan.getBuyLimitParams().getWeekBuyLimit() > 0 || tuan.getBuyLimitParams().getMonthBuyLimit() > 0 || tuan.getBuyLimitParams().getSingleBuyLimit() > 0)) {
                TuanBuyLimitDto buyLimitDto = tuanService.getTuanUserBuyLimit(tuan, request.getUserId());

                if (buyLimitDto != null && (buyLimitDto.getBuyableQuantity() <= 0 || buyLimitDto.getBuyableQuantity() < request.getCount())) {
                    return ResultVOUtil.fail(CodeEnum.BuyLimit);
                }
            }

            // 起购数量
            if (request.getCount() < tuan.getBuyMinLimit()) {
                return ResultVOUtil.fail(CodeEnum.BuyMinLimit, String.format(CodeEnum.BuyMinLimit.getDesc(), tuan.getBuyMinLimit()));
            }
            // 积分抵扣
            if (request.getIsUseScroe() && request.getUsedScore() > 0 && !tuan.getIsAllowScoreDeduct()) {
                return ResultVOUtil.fail(CodeEnum.MarketNotAllowMixPay);
            }
            if (tuan.getType() == TuanType.Group.getCode() && request.getIsGroupOrder()) {
                // 开团并且设置了拼主价
                if (request.getGroupId() <= 0 && tuan.getGroupMasterPrice().compareTo(BigDecimal.ZERO) > 0) {
                    if (tuan.getGroupMasterPrice().compareTo(request.getTuanPrice()) != 0) {
                        return ResultVOUtil.fail(CodeEnum.GroupVersionIsTooLow);
                    }
                } else {
                    if (tuan.getGroupPrice().compareTo(request.getTuanPrice()) != 0) {
                        return ResultVOUtil.fail(CodeEnum.GroupPriceChanged);
                    }
                }
            } else {
                // 校验会员优惠价格
                if (tuan.getIsOpenMemberLevelDiscount()) {
                    if (tuan.getPaidMemberCardDiscount() != null && !tuan.getPaidMemberCardDiscount().isEmpty() && request.getPaidMemberCardLevelId() > 0) {
                        var paidMemberCardDiscount = tuan.getPaidMemberCardDiscount().stream().filter(t -> t.getId() == request.getPaidMemberCardLevelId()).findFirst().orElse(null);
                        if (paidMemberCardDiscount != null && paidMemberCardDiscount.getPrice().compareTo(request.getTuanPrice()) != 0) {
                            return ResultVOUtil.fail(CodeEnum.TuanPriceChanged);
                        }
                    }
                    if (tuan.getMallCardDiscount() != null && !tuan.getMallCardDiscount().isEmpty() && request.getMemberCardLevelId() > 0) {
                        var memberCardDiscount = tuan.getMallCardDiscount().stream().filter(t -> t.getId() == request.getMemberCardLevelId()).findFirst().orElse(null);
                        if (memberCardDiscount != null && memberCardDiscount.getPrice().compareTo(request.getTuanPrice()) != 0) {
                            return ResultVOUtil.fail(CodeEnum.TuanPriceChanged);
                        }
                    }
                } else {
                    if (tuan.getPrice().compareTo(request.getTuanPrice()) != 0) {
                        return ResultVOUtil.fail(CodeEnum.TuanPriceChanged);
                    }
                }
            }

            // 验证是否进入黑名单
            if (userRiskService.checkUserRisk(request.getMallId(), request.getUserId(), UserRiskLevel.Four)) {
                return ResultVOUtil.fail(CodeEnum.UserRiskReach);
            }

            String resourceId;
            resourceId = String.format("CreateOrder_%s_%s", request.getMallId(), request.getUserId());
            int expire = request.getCount() > 10 ? request.getCount() * 100 : 1000;// 锁过期时间

            RLock lockResult = redissonClient.getLock(resourceId);
            try {
                if (request.getGroupId() > 0) {
                    if (!lockResult.tryLock(expire, TimeUnit.MILLISECONDS)) {
                        return ResultVOUtil.fail(CodeEnum.ResourceBusy);
                    }

                    String groupResourceId = String.format("CheckGroupOrder_%s_%s_%s", request.getMallId(), request.getTuanId(), request.getGroupId());
                    RLock lockGroupItem = redissonClient.getLock(groupResourceId);
                    try {
                        if (!lockGroupItem.tryLock(expire, TimeUnit.MILLISECONDS)) {
                            return ResultVOUtil.fail(CodeEnum.ResourceBusy);
                        }

                        return createTuanOrder(tuan, request, globalconfig, onCreate);
                    } finally {
                        if (lockGroupItem.isHeldByCurrentThread()) {
                            lockGroupItem.unlock();
                        }
                    }
                } else {
                    if (!lockResult.tryLock(20000, TimeUnit.MILLISECONDS)) {
                        return ResultVOUtil.fail(CodeEnum.ResourceBusy);
                    }
                    return createTuanOrder(tuan, request, globalconfig, onCreate);
                }
            } finally {
                if (lockResult.isHeldByCurrentThread()) {
                    lockResult.unlock();
                }
            }

        } catch (Exception ex) {
            log.error("", ex);
            return ResultVOUtil.fail(CodeEnum.FAIL);
        }
    }

    /**
     * 创建团购订单
     */
    private ResultVO<OrderDetailDto> createTuanOrder(TuanOffer tuan, CreateRequest request, GlobalConfig globalConfig, Function3<Order, GlobalConfig, CreateRequest, ResponseModel<Integer>> onCreate) {
        String orderId = null;
        boolean activityOrderCreated = false;
        // 生成订单
        Order order = new Order();
        order.setUserId(request.getUserId());
        orderId = IdBuilderUtil.createOrderId(order.getUserId());
        order.setId(orderId);

        boolean stockDecred = false;
        boolean buyLimitDecred = false;
        boolean createOrderSuccess = false;
        boolean createGroupOrderSuccess = false;
        long activityId = 0;
        // 扣减库存
        int deductStock = 0;
        // 是否使用混合支付
        boolean isUseMixedPay = false;
        // 是否使用会员优惠
        boolean isUseMemberCardDiscount = false;
        List<Long> applyActivityInfoIds = null; // 参与的营销活动列表
        long marketingOrderId = 0; // 营销活动订单号

        // 周期性购买次数
        boolean cyclicBuyLimitDecred = false;
        BuyLimitType buyLimitType = BuyLimitType.None;
        boolean isGroupOrder = tuan.getType() == TuanType.Group.getCode() && request.getIsGroupOrder();
        // 使用混合支付
        if (tuan.getIsAllowScoreDeduct() && request.getIsUseScroe() && request.getUsedScore() > 0) {
            isUseMixedPay = true;
        }

        if (tuan.getIsOpenMemberLevelDiscount() && (tuan.getPaidMemberCardDiscount() != null && !tuan.getPaidMemberCardDiscount().isEmpty() || tuan.getMallCardDiscount() != null && !tuan.getMallCardDiscount().isEmpty()) && (request.getMemberCardLevelId() > 0 || request.getPaidMemberCardLevelId() > 0)) {
            isUseMemberCardDiscount = true;
        }

        try {
            // 拼团逻辑
            GroupFound groupFoundInfo = new GroupFound();
            // 拼团处理逻辑
            if (isGroupOrder) {
                // 最大可够买库存
                int canBuyMaxStock = 0;
                // 发起拼单，则扣减库存为购买数量+成团人数
                if (request.getGroupId() <= 0) {
                    // 剩余库存数>=成团人数
                    if (tuan.getStock() < tuan.getGroupPeopleNumber()) {
                        return ResultVOUtil.fail(CodeEnum.StockNotEnough);
                    }
                    // 最大购买数
                    canBuyMaxStock = tuan.getStock() - tuan.getGroupPeopleNumber() + 1;
                    // 扣减库存
                    deductStock = request.getCount() + tuan.getGroupPeopleNumber() - 1;
                    if (canBuyMaxStock < request.getCount()) {
                        ResultVOUtil.fail(CodeEnum.TuanStockNotEnough, String.format("%s，还剩%s个", CodeEnum.TuanStockNotEnough.getDesc(), canBuyMaxStock));
                    }
                } else {
                    // 参加拼团
                    // 获取拼团信息
                    groupFoundInfo = tuanQueryService.getGroupFoundInfo(request.getMallId(), tuan.getId(), request.getGroupId());

                    if (groupFoundInfo == null) {
                        return ResultVOUtil.fail(CodeEnum.GroupIsNotExist);
                    }
                    // 拼团已结束
                    if (groupFoundInfo.getGroupStatus() != GroupStatus.Spelling.getCode() || groupFoundInfo.getExpireTime().isBefore(LocalDateTime.now())) {
                        return ResultVOUtil.fail(CodeEnum.GroupIsOver);
                    }
                    // 获取用户是否已经参加该拼团
                    GroupItem groupItem = tuanQueryService.getUserGroupItemByGroupId(request.getMallId(), request.getTuanId(), request.getGroupId(), request.getUserId());
                    if (groupItem != null) {
                        return ResultVOUtil.fail(CodeEnum.RepeatJoinGroupRequest);
                    }
                    // 扣减库存
                    deductStock = request.getCount() == 1 ? 0 : request.getCount() - 1;
                    if (groupFoundInfo.getOfferedNumber() >= groupFoundInfo.getGroupPeopleNumber()) {
                        return ResultVOUtil.fail(CodeEnum.GroupIsFull);
                    }
                    // 最大购买数
                    canBuyMaxStock = tuan.getStock() + 1;
                    if (canBuyMaxStock < request.getCount()) {
                        ResultVOUtil.fail(CodeEnum.TuanStockNotEnough, String.format("%s，还剩%s个", CodeEnum.TuanStockNotEnough.getDesc(), canBuyMaxStock));
                    }
                }
            } else {
                deductStock = request.getCount();
                if (tuan.getStock() <= 0) {
                    return ResultVOUtil.fail(CodeEnum.TuanSaleout);
                }
                if (tuan.getStock() < request.getCount()) {
                    ResultVOUtil.fail(CodeEnum.TuanStockNotEnough, String.format("%s，还剩%s个", CodeEnum.TuanStockNotEnough.getDesc(), tuan.getStock()));
                }
            }

            // 新版营销活动
            try {
                // 检查是否在营销活动中，如果在营销活动中就进行营销活动的下单,如果在就下单
                Pair<Boolean, OrderExtend> marketingCheckResult = checkAndPlaceOrderForMarketing(request, orderId);
                activityOrderCreated = marketingCheckResult.getFirst();
                if (activityOrderCreated) {
                    applyActivityInfoIds = marketingCheckResult.getSecond().getActivityRuleIds();
                    marketingOrderId = marketingCheckResult.getSecond().getMarketingOrderId();
                }
            } catch (BizException mcTuanException) {
                return ResultVOUtil.fail(mcTuanException.getCode(), mcTuanException.getMessage());
            }

            // 积分支付判断
            if (isUseMixedPay) {
                CodeEnum scorePayCheckResult = scorePayCheck(tuan, request);
                if (scorePayCheckResult != CodeEnum.SUCCESS) {
                    return ResultVOUtil.fail(scorePayCheckResult);
                }
            }

            List<GoodsInfo> goodsInfos = tuanQueryService.getTuanGoodsInfos(request.getTuanId(), true);
            if (goodsInfos == null || goodsInfos.isEmpty()) {
                return ResultVOUtil.fail(CodeEnum.NoGoodsInfos);
            }

            UserGetRequest userGetRequest = new UserGetRequest();
            userGetRequest.setMallId(request.getMallId());
            userGetRequest.setUid(request.getUserId());
            ResultVO<UserCModel> response = userApiClient.getUser(userGetRequest);
            UserCModel user = response != null ? response.data : null;
            if (user == null) {
                return ResultVOUtil.fail(CodeEnum.UserNotFound);
            }
            if (user.getId() != request.getUserId()) {
                return ResultVOUtil.fail(CodeEnum.UserDataError);
            }
            if (StringUtils.isEmpty(user.getMobile())) {
                return ResultVOUtil.fail(CodeEnum.UserMobileEmpty);
            }
            ResponseModel<MallCardGetResponse> mallCardResponse = null;
            // 使用会员卡
            boolean isUserCard = tuan.getNeedMallCard() && tuan.getMallCardTypes() != null && !tuan.getMallCardTypes().isEmpty();
            if (isUserCard || isUseMixedPay || tuan.getIsOpenMemberLevelDiscount() && request.getMemberCardLevelId() > 0) {
                // mallCardTask = ClientUser.Service.Client.APIClient.getInstance.getMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                // {
                //     MallID = request.MallId,
                //     UserID = request.UserId,
                //     ISRealBonus = false,
                //     IsDynamicCode = false
                // });
                mallCardResponse = clientUserService.getMallCard(request.getMallId(), request.getUserId(), false);
            }
            if (mallCardResponse != null) {
                if (mallCardResponse.getData() == null) {
                    return ResultVOUtil.fail(CodeEnum.MallCardNotFound);
                }
                MallCardGetResponse card = mallCardResponse.getData();
                if (isUserCard && (card.getCardTypeId() == null || tuan.getMallCardTypes().stream().noneMatch(t -> t.getId() == card.getCardTypeId()))) {
                    if (!tuan.getPaidMembersOnly() && tuan.getPaidMemberCardLevels() != null && !tuan.getPaidMemberCardLevels().isEmpty()) {
                        boolean paidCardNotMatch = memberService.checkFitPaidMembersOnlyByUID(request.getMallId(), request.getUserId(), tuan.getPaidMemberCardLevels().stream().map(MallCardTypeObj::getId).collect(Collectors.toList()));
                        if (!paidCardNotMatch) {
                            return ResultVOUtil.fail(CodeEnum.MallCardTypeError);
                        }
                    } else {
                        return ResultVOUtil.fail(CodeEnum.MallCardTypeError);
                    }
                }
                // 会员卡优惠，等级不匹配
                if (tuan.getIsOpenMemberLevelDiscount() && request.getMemberCardLevelId() > 0 && (card.getCardTypeId() == null || !card.getCardTypeId().equals(request.getMemberCardLevelId()) || tuan.getMallCardDiscount().stream().noneMatch(t -> t.getId() == request.getMemberCardLevelId()))) {
                    return ResultVOUtil.fail(CodeEnum.MallCardDiscountTypeNotMatch);
                }

                // 积分不足
                if (isUseMixedPay && card.getBonus() < request.getUsedScore()) {
                    return ResultVOUtil.fail(CodeEnum.ScoreNotEnough);
                }
            }
            // 验证付费会员专享
            if (tuan.getPaidMembersOnly()) {
                boolean isPaidMembersOnly = false;

                if (tuan.getPaidMemberCardLevels() != null && !tuan.getPaidMemberCardLevels().isEmpty()) {
                    isPaidMembersOnly = memberService.checkFitPaidMembersOnlyByUID(request.getMallId(), request.getUserId(), tuan.getPaidMemberCardLevels().stream().map(MallCardTypeObj::getId).collect(Collectors.toList()));
                } else {
                    isPaidMembersOnly = memberService.getPaidMembersOnlyByUID(request.getMallId(), request.getUserId());
                }
                if (!isPaidMembersOnly) {
                    return ResultVOUtil.fail(CodeEnum.MallCardTypeError);
                }
            } else {
                // 验证是否使用付费会员等级
                if (!isUserCard && tuan.getNeedMallCard() && tuan.getPaidMemberCardLevels() != null && !tuan.getPaidMemberCardLevels().isEmpty()) {
                    boolean isMatchPaidMembers = memberService.checkFitPaidMembersOnlyByUID(request.getMallId(), request.getUserId(), tuan.getPaidMemberCardLevels().stream().map(MallCardTypeObj::getId).collect(Collectors.toList()));
                    if (!isMatchPaidMembers) {
                        return ResultVOUtil.fail(CodeEnum.MallCardTypeError);
                    }
                }
            }

            // 付费会员优惠，等级是否匹配
            if (tuan.getIsOpenMemberLevelDiscount() && request.getPaidMemberCardLevelId() > 0) {
                if (tuan.getPaidMemberCardDiscount().stream().noneMatch(t -> t.getId() == request.getPaidMemberCardLevelId())) {
                    return ResultVOUtil.fail(CodeEnum.MallCardDiscountTypeNotMatch);
                }
                List<Long> paidMemberCardIds = new ArrayList<>();
                paidMemberCardIds.add(request.getPaidMemberCardLevelId());
                boolean isMatchPaidMembers = memberService.checkFitPaidMembersOnlyByUID(request.getMallId(), request.getUserId(), paidMemberCardIds);
                if (!isMatchPaidMembers) {
                    return ResultVOUtil.fail(CodeEnum.MallCardDiscountTypeNotMatch);
                }
            }

            // 创建订单
            LocalDateTime nowTime = LocalDateTime.now();
            order.setPayChannel(request.getChannel());
            order.setBuyCount(request.getCount());
            order.populateTuanInfo(tuan);
            order.setMallId(request.getMallId());
            order.setUserName(user.getName());
            order.setNickName(user.getNickName());

            order.setUserMobile(user.getMobile());
            order.setOrderStatus(OrderStatus.Created.getCode());
            order.setCashPayStatus(MoneyPayStatus.WaitPay.getCode());
            order.setDataSource(request.getDatasource());
            order.setCreateTime(nowTime);
            order.setCreateTimestamp(TimeUtil.convertDateTimeInt(order.getCreateTime()));
            if (order.getTuanType() == TuanType.Flash.getCode()) {
                order.setExpireTime(order.getCreateTime().plusMinutes(getOrderExpireMinute(order)));
            } else {
                order.setExpireTime(order.getCreateTime().plusMinutes(getOrderExpireMinute(order)));
            }

            // 团购单价
            BigDecimal unitPrice = BigDecimal.ZERO;
            // 团购应付积分
            long unitPayScore = 0;
            // 团购应付金额
            BigDecimal unitPayAmount = BigDecimal.ZERO;
            boolean isAllScorePay = false;
            if (isGroupOrder) {
                // 创建拼单记录
                GroupItem groupItem = new GroupItem();
                groupItem.setOrderId(order.getId());
                groupItem.setAvatar(StringUtils.isEmpty(user.getAvatar()) ? GroupDefaultAvatarUrl : user.getAvatar());
                groupItem.setNickName(user.getNickName());
                groupItem.setUserId(user.getId());
                groupItem.setTuanId(tuan.getId());
                groupItem.setMallId(tuan.getMallId());
                groupItem.setCreateTime(nowTime);
                groupItem.setOfferedStatus(OfferedGroupStatus.Offering.getCode());
                groupItem.setGroupStatus(GroupStatus.None.getCode());
                // 开团
                if (request.getGroupId() <= 0) {
                    order.setGroupStatus(GroupStatus.WaitOpen.getCode());
                    GroupFound group_FoundInfo = new GroupFound();
                    group_FoundInfo.setMallId(tuan.getMallId());
                    group_FoundInfo.setTuanId(tuan.getId());
                    group_FoundInfo.setGroupStatus(GroupStatus.WaitOpen.getCode());
                    group_FoundInfo.setGroupPeopleNumber(tuan.getGroupPeopleNumber());
                    group_FoundInfo.setOfferedNumber(1);
                    group_FoundInfo.setCreateTime(nowTime);
                    group_FoundInfo.setUserId(user.getId());
                    group_FoundInfo.setTuanName(tuan.getName());
                    group_FoundInfo.setAvatar(StringUtils.isEmpty(user.getAvatar()) ? GroupDefaultAvatarUrl : user.getAvatar());
                    group_FoundInfo.setNickName(user.getNickName());
                    group_FoundInfo.setMobile(user.getMobile());
                    group_FoundInfo.setHasMasterPriceType(tuan.getGroupMasterPrice().compareTo(BigDecimal.ZERO) > 0 ? GroupMasterPriceType.HasMasterPrice.getCode() : GroupMasterPriceType.NotHasMasterPrice.getCode());

                    groupFoundRepository.insert(group_FoundInfo);

                    if (group_FoundInfo.getId() > 0) {
                        order.setGroupId(group_FoundInfo.getId());
                        groupItem.setGroupId(group_FoundInfo.getId());
                        groupItem.setIdentityType(GroupIdentityType.Leader.getCode());
                        groupItemRepository.insert(groupItem);
                    }
                    // 是否采用拼主价
                    if (tuan.getGroupMasterPrice().compareTo(BigDecimal.ZERO) > 0) {
                        order.setGroupMasterPrice(tuan.getGroupMasterPrice());
                        order.setTotalPrice(tuan.getGroupMasterPrice().multiply(BigDecimal.valueOf(request.getCount())).setScale(2, RoundingMode.HALF_UP));
                        unitPrice = tuan.getGroupMasterPrice();
                        unitPayScore = tuan.getGroupMasterPayScore();
                        unitPayAmount = tuan.getGroupMasterPayAmount();
                    } else {
                        order.setGroupMasterPrice(BigDecimal.ZERO);
                        order.setTotalPrice(tuan.getGroupPrice().multiply(BigDecimal.valueOf(request.getCount())).setScale(2, RoundingMode.HALF_UP));
                        unitPrice = tuan.getGroupPrice();
                        unitPayScore = tuan.getGroupPayScore();
                        unitPayAmount = tuan.getGroupPayAmount();
                    }
                } else {
                    // 参团
                    order.setGroupId(request.getGroupId());
                    groupItem.setGroupId(request.getGroupId());
                    groupItem.setIdentityType(GroupIdentityType.Member.getCode());
                    order.setGroupStatus(GroupStatus.None.getCode());

                    // updateGroupOfferedNumber(request.GroupId, request.MallId, tuan.ID);

                    ResultVO<Integer> joinResult = updateGroupOfferedNumberInc(request.getGroupId(), request.getMallId(), tuan.getId(), groupFoundInfo.getGroupPeopleNumber());
                    if (joinResult.code != 1) {
                        return ResultVOUtil.fail(CodeEnum.GroupIsFull);
                    }

                    groupItemRepository.insert(groupItem);
                    order.setTotalPrice(tuan.getGroupPrice().multiply(BigDecimal.valueOf(request.getCount())).setScale(2, RoundingMode.HALF_UP));
                    unitPrice = tuan.getGroupPrice();
                    unitPayScore = tuan.getGroupPayScore();
                    unitPayAmount = tuan.getGroupPayAmount();
                }

                createGroupOrderSuccess = groupItem.getId() > 0;
                if (!createGroupOrderSuccess) {
                    return ResultVOUtil.fail(CodeEnum.FAIL);
                }
            } else {
                // 使用会员优惠
                if (isUseMemberCardDiscount) {
                    // 付费会员
                    if (request.getPaidMemberCardLevelId() > 0) {
                        var paidMemberAmountInfo = tuan.getPaidMemberCardDiscount().stream().filter(p -> p.getId() == request.getPaidMemberCardLevelId()).findFirst().orElse(new MallCardDiscountObj());
                        unitPayScore = paidMemberAmountInfo.getPayScore();
                        unitPayAmount = paidMemberAmountInfo.getPayAmount();
                        unitPrice = paidMemberAmountInfo.getPrice();
                    } else {
                        var memberAmountInfo = tuan.getMallCardDiscount().stream().filter(p -> p.getId() == request.getMemberCardLevelId()).findFirst().orElse(new MallCardDiscountObj());
                        unitPayScore = memberAmountInfo.getPayScore();
                        unitPayAmount = memberAmountInfo.getPayAmount();
                        unitPrice = memberAmountInfo.getPrice();
                    }
                } else {
                    unitPrice = tuan.getPrice();
                    unitPayScore = tuan.getTuanPayScore();
                    unitPayAmount = tuan.getTuanPayAmount();
                }
                order.setTotalPrice(unitPrice.multiply(BigDecimal.valueOf(request.getCount())).setScale(2, RoundingMode.HALF_UP));
            }
            //使用混合支付
            if (isUseMixedPay) {
                order.setScoreStatus(OrderResourceStatus.WaitConsume.getCode());
                order.setUsedScore(request.getUsedScore());
                order.setScorePrice(new BigDecimal(request.getScorePrice()).setScale(2, RoundingMode.HALF_UP));
                order.setPayCash(order.getTotalPrice().subtract(order.getScorePrice()));

                //全积分支付
                if (tuan.getIsAllowDynamicDeduct() != null && order.getScorePrice().compareTo(order.getTotalPrice()) == 0 && order.getPayCash().compareTo(BigDecimal.ZERO) <= 0) {
                    isAllScorePay = true;
                    order.setOrderStatus(OrderStatus.Paying.getCode());
                    order.setCashPayStatus(MoneyPayStatus.Payed.getCode());
                    order.setPayTime(LocalDateTime.now());
                }
            } else {
                order.setPayCash(order.getTotalPrice());
            }
            //营销活动
            if (activityId > 0) {
                order.setActivityId(activityId);
            }

            //创建orderExtend表数据
            OrderExtend orderExtend = new OrderExtend();
            orderExtend.setId(order.getId());
            orderExtend.setBuyLimitExtend(new BuyLimitExtend());

            if (request.getBuyerMessage() != null && !request.getBuyerMessage().isEmpty()) {
                orderExtend.setBuyerMessage(request.getBuyerMessage());
            }

//使用会员优惠
            if (isUseMemberCardDiscount) {
                //付费会员
                if (request.getPaidMemberCardLevelId() > 0) {
                    orderExtend.setPaidMemberDiscountPrice(unitPrice);
                } else {
                    orderExtend.setMemberDiscountPrice(unitPrice);
                }
            }

            if (activityOrderCreated) {
                orderExtend.setActivityRuleIds(applyActivityInfoIds);
                orderExtend.setMarketingOrderId(marketingOrderId);

                StringBuilder activityInfo = new StringBuilder();
                for (Long applyActivityId : applyActivityInfoIds) {
                    activityInfo.append("#").append(applyActivityId).append("#,");
                }
                //去掉最后一个,
                if (!activityInfo.isEmpty()) {
                    order.setActivityInfo(activityInfo.substring(0, activityInfo.length() - 1));
                }
            }

            //创建订单详情&订单详情商品
            List<OrderItem> items = new ArrayList<>(request.getCount());
            List<OrderGoodsInfo> orderGoodsList = new ArrayList<>(request.getCount() * goodsInfos.size());
            BigDecimal remainCash = order.getPayCash();
            long remainScore = request.getUsedScore();

            long itemScore = 0;
            BigDecimal itemCash = BigDecimal.ZERO;
            //平均分配后多出的金额
            BigDecimal spareCash = BigDecimal.ZERO;
            //平均分配后多出的积分
            long spareScore = 0;

            //使用混合支付
            if (isUseMixedPay) {
                //计算每个订单项使用的积分,取整
                itemScore = request.getUsedScore() / request.getCount();
                //空余的积分
                spareScore = remainScore - itemScore * request.getCount();
                //计算每个订单项使用的金额，以分为单位
                BigDecimal itemCent = new BigDecimal(Math.floor(remainCash.multiply(new BigDecimal("100")).doubleValue() / request.getCount()));
                itemCash = itemCent.multiply(new BigDecimal("0.01")).setScale(2, RoundingMode.HALF_UP);
                //空余金额
                spareCash = remainCash.subtract(itemCash.multiply(new BigDecimal(request.getCount())));
            }

            for (int i = 0; i < request.getCount(); i++) {
                OrderItem item = new OrderItem();
                item.setSort(i);
                //全积分支付
                if (isAllScorePay) {
                    item.setOrderStatus(OrderStatus.Paying.getCode());
                    item.setCashPayStatus(MoneyPayStatus.Payed.getCode());
                } else {
                    item.setOrderStatus(OrderStatus.Created.getCode());
                    item.setCashPayStatus(MoneyPayStatus.WaitPay.getCode());
                }
                item.populateTuanInfo(tuan);
                item.populateOrderInfo(order);

                //计算订单详情价格
                if (isUseMixedPay) {
                    if (remainScore > 0) {
                        item.setScoreStatus(OrderResourceStatus.WaitConsume.getCode());
                    }
                    if (isAllScorePay) {
                        item.setItemScore(BigDecimal.valueOf(unitPayScore));
                        item.setScoreStatus(OrderResourceStatus.WaitConsume.getCode());
                        item.setCashPayStatus(MoneyPayStatus.Payed.getCode());
                        item.setItemCash(BigDecimal.ZERO);
                    } else {
                        //未勾选动态抵扣积分
                        if (tuan.getIsAllowDynamicDeduct() != null && tuan.getIsAllowDynamicDeduct() == false) {
                            item.setScoreStatus(OrderResourceStatus.WaitConsume.getCode());
                            item.setCashPayStatus(MoneyPayStatus.WaitPay.getCode());
                            item.setItemScore(BigDecimal.valueOf(unitPayScore));
                            item.setItemCash(unitPayAmount);
                        } else {
                            //动态抵扣积分和老版本的最高抵扣金额
                            //最后的订单项,承担最后的计算
                            if (i == (request.getCount() - 1)) {
                                item.setItemCash(remainCash);
                                item.setItemScore(BigDecimal.valueOf(remainScore));
                            } else {
                                //计算订单项金额
                                if (spareCash.compareTo(BigDecimal.ZERO) > 0) {
                                    BigDecimal presentCash = itemCash.add(new BigDecimal("0.01"));
                                    item.setItemCash(presentCash);
                                    remainCash = remainCash.subtract(presentCash);
                                    spareCash = spareCash.subtract(new BigDecimal("0.01"));
                                } else {
                                    item.setItemCash(itemCash);
                                    remainCash = remainCash.subtract(itemCash);
                                }

                                //四舍五入计算每个订单项使用的积分
                                if (itemScore > 0) {
                                    if (spareScore > 0) {
                                        long presentScore = itemScore + 1;
                                        item.setItemScore(BigDecimal.valueOf(presentScore));
                                        remainScore -= presentScore;
                                        spareScore -= 1;
                                    } else {
                                        item.setItemScore(BigDecimal.valueOf(itemScore));
                                        remainScore -= itemScore;
                                    }
                                } else {
                                    //积分无法整除（使用积分数小于订单项），则每个订单项使用积分为1
                                    if (remainScore > 0) {
                                        item.setItemScore(BigDecimal.ONE);
                                        remainScore -= 1;
                                    } else {
                                        item.setItemScore(BigDecimal.ZERO);
                                        remainScore = 0;
                                    }
                                }
                            }
                        }
                    }
                } else {
                    if (i == (request.getCount() - 1)) {
                        item.setItemCash(remainCash);
                    } else {
                        itemCash = order.getPayCash().divide(new BigDecimal(request.getCount()), 2, RoundingMode.HALF_UP);
                        item.setItemCash(itemCash);
                        remainCash = remainCash.subtract(itemCash);
                    }
                }

                item.generateId();
                items.add(item);

                for (GoodsInfo goodsInfo : goodsInfos) {
                    OrderGoodsInfo goods = new OrderGoodsInfo();
                    goods.setCouponPutId(goodsInfo.getCouponPutId());
                    goods.setOrderItemId(item.getId());
                    goods.setTuanId(tuan.getId());
                    goods.setUserId(request.getUserId());
                    goods.setMallId(tuan.getMallId());
                    orderGoodsList.add(goods);
                }
            }

            //扣团购库存&用户限购数量
            //扣团购库存
            ResultVO<Integer> res = new ResultVO<>();

            if (deductStock > 0) {
                res = tuanService.decreStock(tuan.getId(), deductStock, order.getId());
                if (res.code != CodeEnum.SUCCESS.getCode()) {
                    boolean orderIdRebuild = false;
                    while (res.code == CodeEnum.StockDecred.getCode() && !orderIdRebuild) {
                        orderIdRebuild = true;
                        orderId = rebuildOrderId(order, items, orderGoodsList);
                        res = tuanService.decreStock(tuan.getId(), deductStock, order.getId());
                    }
                    if (res.code != CodeEnum.SUCCESS.getCode()) {
                        if (res.code == CodeEnum.TuanStockNotEnough.getCode()) {
                            return ResultVOUtil.fail(CodeEnum.TuanSaleout);
                        } else {
                            return ResultVOUtil.fail(res);
                        }
                    }
                }
            }
            stockDecred = true;

            //扣除用户可购买数以及周期性可购买数
            if (tuan.getBuyLimitParams() != null) {
                //扣用户可购买数
                if (tuan.getBuyLimitParams().getGeneralBuyLimit() > 0) {
                    res = tuanService.decreUserBuyLimit(tuan.getId(), request.getUserId(), tuan.getBuyLimitParams().getGeneralBuyLimit(), request.getCount(), order.getId());
                    if (res.code != CodeEnum.SUCCESS.getCode()) {
                        return ResultVOUtil.fail(res);
                    }
                    buyLimitDecred = true;
                    orderExtend.getBuyLimitExtend().setGeneralDeducted(true);
                }

                boolean isOpenCyclicBuyLimit = false;

                if (tuan.getBuyLimitParams().getDayBuyLimit() > 0) {
                    isOpenCyclicBuyLimit = true;
                    buyLimitType = BuyLimitType.Day;
                    orderExtend.getBuyLimitExtend().setDayDeducted(true);
                } else if (tuan.getBuyLimitParams().getWeekBuyLimit() > 0) {
                    isOpenCyclicBuyLimit = true;
                    buyLimitType = BuyLimitType.Week;
                    orderExtend.getBuyLimitExtend().setWeekDeducted(true);
                } else if (tuan.getBuyLimitParams().getMonthBuyLimit() > 0) {
                    isOpenCyclicBuyLimit = true;
                    buyLimitType = BuyLimitType.Month;
                    orderExtend.getBuyLimitExtend().setMonthDeducted(true);
                }
                //扣周期性用户可购买数
                if (isOpenCyclicBuyLimit) {

                    res = tuanService.decreTuanUserBuyLimit(tuan, request.getUserId(), request.getCount(), buyLimitType, order.getCreateTime());
                    if (res.code != CodeEnum.SUCCESS.getCode()) {
                        return ResultVOUtil.fail(res);
                    }
                    cyclicBuyLimitDecred = true;
                }
            }
            //写入orderExtend表
            orderExtendRepository.insert(orderExtend);

            //写入数据库
            //非全积分支付即使用了现金，并且需要创建支付中心订单
            if (!isAllScorePay && onCreate != null) {
                try {
                    onCreate.apply(order, globalConfig, request);
                } catch (Throwable e) {
                    log.error("", e);
                    throw new RuntimeException(e);
                }
            }
            if (orderTransService.insertOrder(order, items, orderGoodsList)) {
                createOrderSuccess = true;

                //全积分支付，插入扣积分任务
                if (isAllScorePay) {
                    TaskInfo taskInfo = new TaskInfo();
                    taskInfo.setKey(TaskConstant.DeductScoreTaskKey);
                    taskInfo.setId(order.getId());
                    taskCenter.createTask(taskInfo);
                }

                String expireTask = null;
                if (order.getTuanType() == TuanType.Flash.getCode()) {
                    expireTask = TaskConstant.ExpireFlushOrderTaskKey;
                } else {
                    expireTask = TaskConstant.ExpireOrderTaskKey;
                }
                TaskInfo expireTaskInfo = new TaskInfo();
                expireTaskInfo.setKey(expireTask);
                expireTaskInfo.setId(order.getId());
                taskCenter.createTask(expireTaskInfo);

                OrderExtend tuanOrderExtend = orderExtendRepository.getByIdPrimary(order.getId());

                OrderDetailDto orderDto = new OrderDetailDto();
                orderDto.setId(order.getId());
                orderDto.setTotalPrice(order.getTotalPrice());
                orderDto.setPayCash(order.getPayCash());
                orderDto.setUsedScore(BigDecimal.valueOf(order.getUsedScore()));
                orderDto.setPayOrderCreated(order.isPayOrderCreated());
                orderDto.setPayOrderId(tuanOrderExtend != null ? tuanOrderExtend.getPayOrderId() : null);

                return ResultVOUtil.success(orderDto);
            }
            return ResultVOUtil.fail();
        } finally {
            if (!createOrderSuccess) {
                if (stockDecred) {
                    tuanService.createRollbackStockTask(request.getTuanId(), deductStock, orderId, OrderStatus.Init);
                }
                if (buyLimitDecred) {
                    tuanService.createRollbackUserBuyLimitTask(request.getTuanId(), request.getUserId(), request.getCount(), orderId, OrderStatus.Init);
                }

                //创建营销活动回滚订单任务
                if (activityOrderCreated) {
                    tuanService.createRollbackActivityOrder(request.getTuanId(), request.getUserId(), request.getMallId(), orderId, false);
                }

                //创建回滚周期性限购任务
                if (cyclicBuyLimitDecred) {
                    tuanService.createRollbackCyclicUserBuyLimitTask(request.getTuanId(), request.getUserId(), request.getCount(), orderId, OrderStatus.Init, buyLimitType);
                }
            }
        }
    }

    /**
     * 检查是否在营销活动中，如果在营销活动中就进行营销活动的下单,如果在就下单
     */
    private Pair<Boolean, OrderExtend> checkAndPlaceOrderForMarketing(CreateRequest request, String orderId) {
        // 先进行机会查询
        MarketingCheckChanceRequest marketingCheckChanceRequest = new MarketingCheckChanceRequest();
        marketingCheckChanceRequest.setBusinessType(1);
        marketingCheckChanceRequest.setGoodsId(request.getTuanId());
        marketingCheckChanceRequest.setMallId(request.getMallId());
        marketingCheckChanceRequest.setUserId(request.getUserId());

        ResultVO<MarketingCheckChanceResponse> marketingResponse = marketingApiClient.marketingCheckChance(marketingCheckChanceRequest);

        if (marketingResponse.code != 1 || marketingResponse.data == null) {
            throw new BizException(CodeEnum.ActivityOrderNotCreated, String.format(CodeEnum.ActivityOrderNotCreated.getDesc(), marketingResponse.msg));
        }

        // 不在营销活动中
        if (marketingResponse.data.getIsActivityGoods() == null || !marketingResponse.data.getIsActivityGoods()) {
            return Pair.of(false, new OrderExtend());
        }

        // 没有购买机会
        if (marketingResponse.data.getHasChance() == null || !marketingResponse.data.getHasChance()) {
            throw new BizException(CodeEnum.ActivityOrderNotCreated, String.format(CodeEnum.ActivityOrderNotCreated.getDesc(), marketingResponse.data.getNoChanceMsg()));
        }

        CreateOrderRequest createOrderRequest = new CreateOrderRequest();
        createOrderRequest.setMallId(request.getMallId());
        createOrderRequest.setGoodsId(request.getTuanId());
        createOrderRequest.setBusinessType(1);
        createOrderRequest.setOrderNo(orderId);
        createOrderRequest.setUserId(request.getUserId());
        createOrderRequest.setGoodsCount(request.getCount());

        ResultVO<CreatOrderResponse> activityOrderResponse = marketingApiClient.createOrder(createOrderRequest);

        if (activityOrderResponse.code != 1 || activityOrderResponse.data == null || activityOrderResponse.data.getMarketingOrderId() <= 0) {
            throw new BizException(CodeEnum.ActivityOrderNotCreated, String.format(CodeEnum.ActivityOrderNotCreated.getDesc(), activityOrderResponse.msg));
        }

        OrderExtend orderExtend = new OrderExtend();
        orderExtend.setActivityRuleIds(activityOrderResponse.data.getCreatOrderResActivityInfos().stream().map(CreatOrderResActivityInfo::getActivityId).collect(Collectors.toList()));
        orderExtend.setMarketingOrderId(activityOrderResponse.data.getMarketingOrderId());

        return Pair.of(true, orderExtend);
    }

    /**
     * 积分支付判断
     */
    private CodeEnum scorePayCheck(TuanOffer tuan, CreateRequest request) {
        CodeEnum result = CodeEnum.SUCCESS;
        // 使用混合支付
        if (tuan.getIsAllowScoreDeduct() && request.getIsUseScroe() && request.getUsedScore() > 0) {
            // 积分抵扣金额
            BigDecimal scoreDeductAmount = BigDecimal.ZERO;
            long tuanUnitPayScore = 0;
            BigDecimal tuanUnitPayAmount = BigDecimal.ZERO;
            BigDecimal tuanUnitPayPrice = BigDecimal.ZERO;
            // 积分应抵扣金额
            BigDecimal needPayScoreAmount = BigDecimal.ZERO;

            // 抵扣金额
            BigDecimal deductAmount = BigDecimal.valueOf(((double) request.getUsedScore() / tuan.getMinDeductScore()) * tuan.getMinDeductAmount() * 0.01);
            scoreDeductAmount = deductAmount.setScale(2, RoundingMode.HALF_UP);

            // 动态抵扣积分字段是否有值(即是否兼容全积分支付版本)
            if (tuan.getIsAllowDynamicDeduct() != null) {
                // 可以使用的最大积分
                long maxUsedScore = 0;

                // C端和后台验证积分金额
                if (scoreDeductAmount.compareTo(new BigDecimal(request.getScorePrice()).setScale(2, RoundingMode.HALF_UP)) != 0) {
                    return CodeEnum.ScorePriceNotRight;
                }
                // 拼团
                if (tuan.getType() == TuanType.Group.getCode() && request.getIsGroupOrder()) {
                    // 开团并且设置了拼主价
                    if (request.getGroupId() <= 0 && tuan.getGroupMasterPrice().compareTo(BigDecimal.ZERO) > 0) {
                        maxUsedScore = request.getCount() * tuan.getGroupMasterPayScore();
                        // 开启动态抵扣积分
                        if (tuan.getIsAllowDynamicDeduct() == true) {
                            // 验证积分
                            if (maxUsedScore < request.getUsedScore()) {
                                return CodeEnum.ScorePriceNotRight;
                            }
                            // 验证积分金额
                            if (scoreDeductAmount.compareTo(tuan.getGroupMasterPrice().multiply(BigDecimal.valueOf(request.getCount()))) > 0) {
                                return CodeEnum.ScorePriceNotRight;
                            }
                        } else {
                            // 积分应抵扣金额
                            needPayScoreAmount = tuan.getGroupMasterPrice().multiply(BigDecimal.valueOf(request.getCount())).subtract(
                                    tuan.getGroupMasterPayAmount().multiply(BigDecimal.valueOf(request.getCount()))
                            );
                            // 未开启自动抵扣积分
                            if (maxUsedScore != request.getUsedScore() || scoreDeductAmount.compareTo(needPayScoreAmount) != 0) {
                                return CodeEnum.ScorePriceNotRight;
                            }
                        }
                    } else {
                        // 参团
                        maxUsedScore = request.getCount() * tuan.getGroupPayScore();
                        // 开启动态抵扣积分
                        if (tuan.getIsAllowDynamicDeduct() == true) {
                            // 验证积分
                            if (maxUsedScore < request.getUsedScore()) {
                                return CodeEnum.ScorePriceNotRight;
                            }
                            // 验证积分金额GroupPrice
                            if (scoreDeductAmount.compareTo(tuan.getGroupPrice().multiply(BigDecimal.valueOf(request.getCount()))) > 0) {
                                return CodeEnum.ScorePriceNotRight;
                            }
                        } else {
                            // 积分应抵扣金额
                            needPayScoreAmount = tuan.getGroupPrice().multiply(BigDecimal.valueOf(request.getCount())).subtract(
                                    tuan.getGroupPayAmount().multiply(BigDecimal.valueOf(request.getCount()))
                            );
                            // 未开启自动抵扣积分
                            if (maxUsedScore != request.getUsedScore() || scoreDeductAmount.compareTo(needPayScoreAmount) != 0) {
                                return CodeEnum.ScorePriceNotRight;
                            }
                        }
                    }
                } else {
                    // 使用会员优惠
                    if (tuan.getIsOpenMemberLevelDiscount() && (tuan.getPaidMemberCardDiscount() != null && !tuan.getPaidMemberCardDiscount().isEmpty() || tuan.getMallCardDiscount() != null
                            && !tuan.getMallCardDiscount().isEmpty()) && (request.getMemberCardLevelId() > 0 || request.getPaidMemberCardLevelId() > 0)) {
                        // 付费会员
                        if (request.getPaidMemberCardLevelId() > 0) {
                            var paidMemberAmountInfo = tuan.getPaidMemberCardDiscount().stream().filter(p -> p.getId() == request.getPaidMemberCardLevelId()).findFirst().orElse(null);
                            if (paidMemberAmountInfo == null) {
                                return CodeEnum.MallCardDiscountTypeNotMatch;
                            }

                            tuanUnitPayScore = paidMemberAmountInfo.getPayScore();
                            tuanUnitPayAmount = paidMemberAmountInfo.getPayAmount();
                            tuanUnitPayPrice = paidMemberAmountInfo.getPrice();
                        } else {
                            var memberAmountInfo = tuan.getMallCardDiscount().stream().filter(p -> p.getId() == request.getMemberCardLevelId()).findFirst().orElse(null);
                            if (memberAmountInfo == null) {
                                return CodeEnum.MallCardDiscountTypeNotMatch;
                            }
                            tuanUnitPayScore = memberAmountInfo.getPayScore();
                            tuanUnitPayAmount = memberAmountInfo.getPayAmount();
                            tuanUnitPayPrice = memberAmountInfo.getPrice();
                        }
                        // 单独购买或者纯现金购买
                        maxUsedScore = request.getCount() * tuanUnitPayScore;
                    } else {
                        // 单独购买或者纯现金购买
                        maxUsedScore = request.getCount() * tuan.getTuanPayScore();
                        tuanUnitPayAmount = tuan.getTuanPayAmount();
                        tuanUnitPayPrice = tuan.getPrice();
                    }
                    // 开启动态抵扣积分
                    if (tuan.getIsAllowDynamicDeduct() == true) {
                        // 验证积分
                        if (maxUsedScore < request.getUsedScore()) {
                            return CodeEnum.ScorePriceNotRight;
                        }
                        // 验证积分金额
                        if (scoreDeductAmount.compareTo(tuanUnitPayPrice.multiply(BigDecimal.valueOf(request.getCount()))) > 0) {
                            return CodeEnum.ScorePriceNotRight;
                        }
                    } else {
                        // 积分应抵扣金额
                        needPayScoreAmount = tuanUnitPayPrice.multiply(BigDecimal.valueOf(request.getCount())).subtract(
                                tuanUnitPayAmount.multiply(BigDecimal.valueOf(request.getCount()))
                        );
                        // 未开启自动抵扣积分
                        if (maxUsedScore != request.getUsedScore() || scoreDeductAmount.compareTo(needPayScoreAmount) != 0) {
                            return CodeEnum.ScorePriceNotRight;
                        }
                    }
                }
            } else {
                var totalAmount = tuan.getMaxDeductAmount().multiply(BigDecimal.valueOf(request.getCount()));
                if (scoreDeductAmount.compareTo(new BigDecimal(request.getScorePrice()).setScale(2, RoundingMode.HALF_UP)) != 0 || scoreDeductAmount.compareTo(totalAmount) > 0) {
                    return CodeEnum.ScorePriceNotRight;
                }
            }
        }
        return result;
    }

    /**
     * 参加拼团，增加参团人数
     */
    public ResultVO<Integer> updateGroupOfferedNumberInc(long groupId, long mallId, long tuanId, int groupPeopleNumber) {
        try {
            boolean joinResult = groupFoundRepository.updateGroupOfferedNumberInc(groupId, mallId, tuanId, groupPeopleNumber);
            if (!joinResult) {
                return ResultVOUtil.fail(CodeEnum.GroupIsFull);
            }
            return ResultVOUtil.success();
        } catch (Exception ex) {
            log.error("", ex);
            return ResultVOUtil.fail(CodeEnum.FAIL);
        }
    }

    /**
     * 创建支付中心支付单，创建订单时可能创建支付单失败
     */
    public ResultVO<Integer> createPayOrder(CreatePayOrderRequest request) {
        try {
            if (request == null || StringUtils.isEmpty(request.getId())) {
                return ResultVOUtil.fail(CodeEnum.OrderIdEmpty);
            }
            Order order = orderRepository.getOrder(request.getId());
            if (order == null) {
                return ResultVOUtil.fail(CodeEnum.OrderNotFound);
            }
            if (order.isPayOrderCreated()) {
                return ResultVOUtil.success();
            }

            //获取全局配置
            GlobalConfig globalconfig = tuanQueryService.getGlobalConfig(request.getMallId());
            ResponseModel<Integer> res = createPayOrderInternal(order, globalconfig, request.isSsl());
            if (res.getCode() != CodeEnum.SUCCESS.getCode()) {
                return ResultVOUtil.create(res.getCode(), res.getMessage(), res.getData());
            }
            OrderItemLog log = new OrderItemLog(order);
            log.setContent("CreatePayOrder");
            order.setPayOrderCreated(true);
            boolean success = orderTransService.updateOrder(order, log);
            if (success) {
                return ResultVOUtil.create(res.getCode(), res.getMessage(), res.getData());
            } else {
                return ResultVOUtil.fail(CodeEnum.FAIL);
            }
        } catch (Exception ex) {
            log.error("", ex);
            return ResultVOUtil.fail(CodeEnum.FAIL);
        }
    }

    private String rebuildOrderId(Order order, List<OrderItem> items, List<OrderGoodsInfo> goodsInfos) {
        String orderId = IdBuilderUtil.createOrderId(order.getUserId());
        order.setId(orderId);
        for (var orderItem : items) {
            String oldId = orderItem.getId();
            orderItem.setOrderId(orderId);
            orderItem.generateId();

            goodsInfos.forEach(g -> {
                if (g.getOrderItemId().equals(oldId)) {
                    g.setOrderItemId(orderItem.getId());
                }
            });
        }
        return orderId;
    }

    private boolean checkTuanForPay(TuanOffer tuan, CodeEnum code) {
        code = CodeEnum.SUCCESS;
        if (tuan == null || tuan.getStatus() == BizStatusEnum.DELETED.getCode()) {
            code = CodeEnum.TuanNotFound;
            return false;
        }
        if (tuan.getBeginTime().isAfter(LocalDateTime.now())) {
            code = CodeEnum.TuanNotStarted;
            return false;
        }
        if (tuan.getEndTime().isBefore(LocalDateTime.now())) {
            code = CodeEnum.TuanStopped;
            return false;
        }
        if (tuan.getStatus() == BizStatusEnum.FROZEN.getCode()) {
            code = CodeEnum.TuanFrozen;
            return false;
        }
        if (tuan.getShelfStatus() == ShelfStatusType.ShelfOff.getCode()) {
            code = CodeEnum.TuanShelfOff;
            return false;
        }
        return true;
    }

    private int getOrderExpireMinute(Order order) {
        return switch (CommonEnum.getEnum(order.getTuanType(), TuanType.class)) {
            case Common, Group -> 15;
            case Flash -> 3;
            default -> throw new UnsupportedOperationException();
        };
    }
}
