package com.jd.mallcoo.tuan.task.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.task.TaskRunInfo;
import com.jd.mallcoo.tuan.common.utils.IdBuilderUtil;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.pojo.mongo.*;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import com.jd.mallcoo.tuan.task.core.client.Msg2ApiClient;
import com.jd.mallcoo.tuan.task.core.client.MsgApiClient;
import com.jd.mallcoo.tuan.task.core.client.PayCenterApiClient;
import com.jd.mallcoo.tuan.task.core.client.UserApiClient;
import com.jd.mallcoo.tuan.task.core.client.dto.*;
import com.jd.mallcoo.tuan.task.core.client.request.*;
import com.jd.mallcoo.tuan.task.core.client.response.MallCardCModel;
import com.jd.mallcoo.tuan.task.core.repository.mongo.*;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderRepository;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

@Service
public class OrderPayService {

    private final static Logger log = LoggerFactory.getLogger(OrderPayService.class);

    @Autowired
    private TaskCenter taskCenter;

    @Autowired
    private RedissonClient redissonClient;

    @Autowired
    private OrderRepository orderRepository;

    @Autowired
    private OrderRefundService orderRefundService;

    @Autowired
    private OrderItemRepository orderItemRepository;

    @Autowired
    private OrderTransService orderTransService;

    @Autowired
    private TuanService tuanService;

    @Autowired
    private TuanRepository tuanRepository;

    @Autowired
    private GroupFoundRepository groupFoundRepository;

    @Autowired
    private GroupItemRepository groupItemRepository;

    @Autowired
    private OrderExtendRepository orderExtendRepository;

    @Autowired
    private UserApiClient userApiClient;

    @Autowired
    private MsgApiClient msgApiClient;

    @Autowired
    private Msg2ApiClient msg2ApiClient;

    @Autowired
    private Coupon2Service coupon2Service;

    @Autowired
    private TuanShareDetailRepository tuanShareDetailRepository;

    @Autowired
    private PayCenterApiClient payCenterApiClient;

    @Autowired
    private TuanShareOrderRepository tuanShareOrderRepository;

    @Autowired
    private OrderCommonService orderCommonService;

    @Autowired
    private GlobalConfigRepository globalConfigRepository;


    public boolean onPayCallbackTask(TaskRunInfo message) {
        Map<String, Object> context = message.getContext();
        String timeStr = context.get("payTime").toString();
        LocalDateTime payTime = LocalDateTime.parse(timeStr);
        int channel = Integer.parseInt(context.get("channel").toString());
        BigDecimal fee = new BigDecimal(context.get("fee").toString());
        ResponseModel<Void> res = onPayCallback(channel, context.get("orderId").toString(), context.get("payNumber").toString(), fee, payTime);
        return res.getCode() == CodeEnum.SUCCESS.getCode();
    }

    public boolean onEnoughPeopleGroupTask(TaskRunInfo message) {
        if (message.isExpire()) {
            return true;
        }
        long mallId = Integer.parseInt(message.getContext().get("MallID").toString());
        long tuanId = Long.parseLong(message.getContext().get("TuanId").toString());
        long groupId = Long.parseLong(message.getContext().get("GroupId").toString());

        int code = 0;
        if (mallId > 0 && tuanId > 0 && groupId > 0) {
            code = doEnoughPeopleFoundGroup(mallId, tuanId, groupId);
        }
        return code == CodeEnum.SUCCESS.getCode();
    }

    public boolean onExpireFoundGroupTask(TaskRunInfo message) {
        if (message.isExpire()) {
            return true;
        }
        int code = 0;
        long mallId = Integer.parseInt(message.getContext().get("MallID").toString());
        long tuanId = Long.parseLong(message.getContext().get("TuanId").toString());
        long groupId = Long.parseLong(message.getContext().get("GroupId").toString());

        if (mallId > 0 && tuanId > 0 && groupId > 0) {
            code = doAutoFoundGroup(mallId, tuanId, groupId);
        }
        return code == CodeEnum.SUCCESS.getCode();
    }

    public boolean onDeductScoreTask(TaskRunInfo message) {
        Order order = orderRepository.getOrder(message.getInfoId());
        if (order == null || order.getUsedScore() <= 0) {
            return true;
        }
        if (message.isExpire()) {
            return deductScoreFailed(order, OrderStatus.ScoreDeductFailed, message.getRetryCount());
        } else {
            return runDeductScoreTask(order, message.getRetryCount());
        }
    }

    public boolean onGroupResultMessageTask(TaskRunInfo message) {
        if (message.isExpire()) {
            return true;
        }
        int code = 0;
        long mallId = Integer.parseInt(message.getContext().get("MallID").toString());
        long tuanId = Long.parseLong(message.getContext().get("TuanId").toString());
        long groupId = Long.parseLong(message.getContext().get("GroupId").toString());

        if (mallId > 0 && tuanId > 0 && groupId > 0) {
            code = runGroupResultMessageTask(mallId, tuanId, groupId);
        }
        return code == CodeEnum.SUCCESS.getCode();
    }

    /**
     * 订单分账任务
     */
    public boolean onOrderShareProfitTask(TaskRunInfo message) {
        if (message.isExpire()) {
            return true;
        }
        int code = doOrderShareProfit(message.getInfoId());
        return code == CodeEnum.SUCCESS.getCode();
    }

    /**
     * 执行券全部使用处理业务
     */
    public boolean onCouponAllUsedOrderShareTask(TaskRunInfo message) {
        if (message.isExpire()) {
            return true;
        }
        int code = doCouponAllUsedProcess(message.getInfoId());
        return code == CodeEnum.SUCCESS.getCode();
    }


















    /**
     * 执行券全部使用处理业务
     * @param orderId 订单ID
     * @return 响应码
     */
    public Integer doCouponAllUsedProcess(String orderId) {

        Order order = orderRepository.getOrder(orderId);
        if (order == null) {
            return CodeEnum.OrderNotFound.getCode();
        }

        //(int)PayChannel.WxBusinessCirclePay)当前支持分账，2025-07-14
        //if (order.PayChannel != (int)PayChannel.WxBusinessCirclePay)
        //    return APIResponseCode.ChannelNotSupportShare;

        List<OrderItem> orderItems = orderCommonService.getOrderItemsByOrderId(orderId);

        if (orderItems == null || orderItems.isEmpty()) {
            return CodeEnum.OrderItemNotFound.getCode();
        }

        OrderExtend orderExtend = orderExtendRepository.getByIdPrimary(orderId);

        if (orderExtend == null) {
            return CodeEnum.OrderNotFound.getCode();
        }

        // 资源Id
        String resourceId = String.format("tuan_couponallused_%s", order.getId());
        int lockExpire = 1000;

        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                return CodeEnum.ResourceBusy.getCode();
            }

            // 获取券分账明细
            List<TuanShareDetail> shareDetailList = tuanShareDetailRepository.getListByTuanOrderId(order.getMallId(), order.getId(), false);
            if (!shareDetailList.stream().allMatch(p -> p.getCouponStatus() == TuanCouponUseStatus.Used.getCode()) ||
                    shareDetailList.stream().anyMatch(p -> p.getShareStatus() == TuanShareStatus.Waiting.getCode() || p.getShareStatus() == TuanShareStatus.CreateFailed.getCode())) {
                return CodeEnum.ShareFailed.getCode();
            }

            // 支付中心抽佣支付账号Id
            long mallCommissionMchId = 0;

            // 是否继续执行下一步
            boolean isExecuteNextStep = true;

            // 如果不存在商场抽佣，则进行完结分账
            boolean isExistCommission = shareDetailList.stream().anyMatch(p ->
                    p.getMallCommissionAmount() > 0 && p.getMallCommissionRate().compareTo(BigDecimal.ZERO) > 0 &&
                            p.getVerificationType() == CouponVerificationType.ShopVerification.getCode() &&
                            (p.getShareStatus() == TuanShareStatus.Success.getCode() || p.getShareStatus() == TuanShareStatus.Sharing.getCode()));

            // 存在商场需要抽佣得
            if (isExistCommission) {
                List<TuanShareOrder> shareOrderList = tuanShareOrderRepository.getListByTuanOrderId(order.getMallId(), order.getId());
                TuanShareOrder commissionShareOrder = shareOrderList.stream()
                        .filter(p -> p.getShareType() == TuanShareType.Commission.getCode())
                        .findFirst()
                        .orElse(null);

                if (commissionShareOrder == null || commissionShareOrder.getShareStatus() == TuanShareStatus.CreateFailed.getCode()) {
                    // 获取团购全局配置
                    GlobalConfig globalConfig = globalConfigRepository.getGlobalConfig(order.getMallId());
                    if (globalConfig != null && globalConfig.getSharingConfig() != null) {
                        mallCommissionMchId = globalConfig.getSharingConfig().getMallCommissionMchId();
                    }
                    if (mallCommissionMchId <= 0) {
                        return CodeEnum.ShareFailed.getCode();
                    }

                    long commissionAmount = shareDetailList.stream()
                            .filter(p -> p.getMallCommissionAmount() > 0 && p.getMallCommissionRate().compareTo(BigDecimal.ZERO) > 0 &&
                                    p.getVerificationType() == CouponVerificationType.ShopVerification.getCode() &&
                                    (p.getShareStatus() == TuanShareStatus.Sharing.getCode() || p.getShareStatus() == TuanShareStatus.Success.getCode()))
                            .mapToLong(TuanShareDetail::getMallCommissionAmount)
                            .sum();

                    if (commissionAmount > 0) {
                        if (commissionShareOrder == null) {
                            commissionShareOrder = new TuanShareOrder();
                            commissionShareOrder.setId(IdBuilderUtil.createTuanShareOrderId(order.getUserId()));
                            commissionShareOrder.setTuanId(order.getTuanId());
                            commissionShareOrder.setShareAmount(commissionAmount);
                            commissionShareOrder.setShareType(TuanShareType.Commission.getCode());
                            commissionShareOrder.setCreateTime(LocalDateTime.now());
                            commissionShareOrder.setShopId(0L);
                            commissionShareOrder.setShareStatus(TuanShareStatus.Waiting.getCode());
                            commissionShareOrder.setTuanOrderId(order.getId());
                            commissionShareOrder.setMallId(order.getMallId());
                        }

                        AsyncShareOrderRequest request = new AsyncShareOrderRequest();
                        AsyncSharingDataExtend sharingDataExtend = new AsyncSharingDataExtend();
                        request.setSharingDataExtend(sharingDataExtend);
                        request.setPayTarget(PayApp.Tuan.getCode());
                        request.setMallId(order.getMallId());
                        request.setOrderNo(order.getId());
                        request.setMchId(mallCommissionMchId);

                        List<SharingData> sharingDataList = new ArrayList<>();
                        request.getSharingDataExtend().setSharingData(sharingDataList);

                        SharingData sharingData = new SharingData();
                        sharingData.setAmount(BigDecimal.valueOf(commissionAmount * 0.01));
                        sharingData.setType(ProfitShareType.Commission.getCode());
                        sharingData.setDescription(ProfitShareType.Commission.getDesc() != null ? ProfitShareType.Commission.getDesc() : "商场抽佣");
                        sharingData.setMchId(mallCommissionMchId);
                        sharingData.setShopId(0L);
                        sharingData.setShareOrderNo(commissionShareOrder.getId());
                        sharingDataList.add(sharingData);

                        // 创建分帐单
                        var res = payCenterApiClient.asyncCreateShareOrder(request);
                        if (res.getCode() == 1 && res.getData() != null && res.getData().isSuccess() &&
                                res.getData().getShareOrderList() != null && !res.getData().getShareOrderList().isEmpty()) {

                            TuanShareOrder finalCommissionShareOrder = commissionShareOrder;
                            String payShareOrderId = res.getData().getShareOrderList().stream()
                                    .filter(p -> p.getOrderNo().equals(finalCommissionShareOrder.getId()))
                                    .map(SharePaymentOrderResponse::getPayShareOrderId)
                                    .findFirst()
                                    .orElse("");

                            commissionShareOrder.setPayShareOrderId(payShareOrderId);
                            commissionShareOrder.setUpdateTime(LocalDateTime.now());
                            commissionShareOrder.setShareStatus(TuanShareStatus.Sharing.getCode());
                            tuanShareOrderRepository.saveOrUpdate(commissionShareOrder);
                        } else {
                            commissionShareOrder.setErrMsg(String.format("%s:%s", res.getCode(), res.getMessage()));
                            commissionShareOrder.setShareStatus(TuanShareStatus.CreateFailed.getCode());
                            commissionShareOrder.setUpdateTime(LocalDateTime.now());
                            isExecuteNextStep = false;
                            tuanShareOrderRepository.saveOrUpdate(commissionShareOrder);
                        }
                    }
                }
            }

            if (isExecuteNextStep) {
                if (orderExtend.getEnableShareProfit() && orderExtend.getFreezeStatus() != FundFreezeStatus.UnFreezing.getCode() &&
                        orderExtend.getFreezeStatus() != FundFreezeStatus.UnFreezed.getCode()) {

                    String tuanFinishShareOrderId = IdBuilderUtil.createTuanFinishShareOrderId(order.getUserId());

                    SharingFinishOrderRequest finishRequest = new SharingFinishOrderRequest();
                    finishRequest.setMallId(order.getMallId());
                    finishRequest.setOrderNo(order.getId());
                    finishRequest.setSharingOrderNo(tuanFinishShareOrderId);
                    finishRequest.setDescription("团购解冻");
                    finishRequest.setPayTarget(PayApp.Tuan.getCode());

                    // 调用完结分账接口
                    var resFinish = payCenterApiClient.sharingFinishOrder(finishRequest);

                    if (resFinish.getCode() == 1 && resFinish.getData() != null &&
                            !StringUtils.isEmpty(resFinish.getData().getPayFinishSharingOrderId())) {

                        orderExtend.setPayFinishShareOrderId(resFinish.getData().getPayFinishSharingOrderId());
                        orderExtend.setFreezeStatus(FundFreezeStatus.UnFreezing.getCode());
                        orderExtend.setTuanFinishShareOrderId(tuanFinishShareOrderId);
                        orderCommonService.updateUnFreezeInfo(orderExtend);
                        return CodeEnum.SUCCESS.getCode();
                    } else {
                        orderExtend.setTuanFinishShareOrderId(tuanFinishShareOrderId);
                        orderCommonService.updateUnFreezeInfo(orderExtend);
                        return CodeEnum.ShareFailed.getCode();
                    }
                } else {
                    return CodeEnum.SUCCESS.getCode();
                }
            }
            return CodeEnum.ShareFailed.getCode();
        }catch (Exception ex) {
            log.error("", ex);
            return CodeEnum.FAIL.getCode();
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 执行订单分账
     *
     * @param detailId 分账明细ID
     * @return 响应码
     */
    public Integer doOrderShareProfit(String detailId) {

        // 获取券分账明细
        TuanShareDetail shareDetail = tuanShareDetailRepository.get(detailId);

        if (shareDetail == null) {
            return CodeEnum.SUCCESS.getCode();
        }

        if (shareDetail.getShareStatus() == TuanShareStatus.Success.getCode() || shareDetail.getShareStatus() == TuanShareStatus.Sharing.getCode()) {
            return CodeEnum.SUCCESS.getCode();
        }

        // 资源Id
        String resourceId = String.format("tuan_ordershareprofit_%s", shareDetail.getId());
        int lockExpire = 1000;
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                return CodeEnum.ResourceBusy.getCode();
            }

            // 获取订单项下所有得卡券
            List<GetCouponListByBusinessIDsOut> orderItemCoupons = coupon2Service.getCouponList(shareDetail.getMallId(), shareDetail.getUserId(), shareDetail.getTuanOrderItemId());

            GetCouponListByBusinessIDsOut currentCouponInfo = orderItemCoupons.stream()
                    .filter(p -> p.getCouponId() == shareDetail.getCouponId())
                    .findFirst()
                    .orElse(new GetCouponListByBusinessIDsOut());

            // 本张券已经被最终核销
            boolean isUsed = orderItemCoupons.stream()
                    .anyMatch(p -> p.getUseState() == UseCouponState.Used.getCode() && shareDetail.getCouponId() == (p.getCouponId()));

            if (isUsed) {
                if (StringUtils.isEmpty(shareDetail.getTuanShareOrderId())) {
                    shareDetail.setTuanShareOrderId(IdBuilderUtil.createTuanShareOrderId(shareDetail.getUserId()));
                }

                AsyncShareOrderRequest request = new AsyncShareOrderRequest();
                AsyncSharingDataExtend sharingDataExtend = new AsyncSharingDataExtend();
                request.setSharingDataExtend(sharingDataExtend);
                request.setPayTarget(PayApp.Tuan.getCode());
                request.setMallId(shareDetail.getMallId());
                request.setOrderNo(shareDetail.getTuanOrderId());
                request.setShopId(shareDetail.getShopId());

                if (shareDetail.getVerificationType() == CouponVerificationType.MallVerification.getCode()) {
                    request.setMchId(shareDetail.getMallCommissionMchId());
                }

                List<SharingData> sharingDataList = new ArrayList<>();
                request.getSharingDataExtend().setSharingData(sharingDataList);

                SharingData sharingData = new SharingData();
                sharingData.setAmount(BigDecimal.valueOf(shareDetail.getShareAmount() * 0.01));
                sharingData.setType(ProfitShareType.ShopPayment.getCode());
                sharingData.setDescription(ProfitShareType.ShopPayment.getDesc() != null ? ProfitShareType.ShopPayment.getDesc() : "商户收款");
                sharingData.setMchId(shareDetail.getVerificationType() == CouponVerificationType.MallVerification.getCode() ? shareDetail.getMallCommissionMchId() : 0);
                sharingData.setShopId(shareDetail.getShopId());
                sharingData.setShareOrderNo(shareDetail.getTuanShareOrderId());
                sharingDataList.add(sharingData);

                TuanShareOrder tuanShareOrder = new TuanShareOrder();
                tuanShareOrder.setMallId(shareDetail.getMallId());
                tuanShareOrder.setTuanId(shareDetail.getTuanId());
                tuanShareOrder.setShareAmount(shareDetail.getShareAmount());
                tuanShareOrder.setShareType(shareDetail.getVerificationType() == CouponVerificationType.ShopVerification.getCode() ? TuanShareType.ShopPayment.getCode() : TuanShareType.MallPayment.getCode());
                tuanShareOrder.setId(shareDetail.getTuanShareOrderId());
                tuanShareOrder.setCreateTime(LocalDateTime.now());
                tuanShareOrder.setUpdateTime(LocalDateTime.now());
                tuanShareOrder.setPayOrderId(shareDetail.getPayOrderId());
                tuanShareOrder.setShopId(shareDetail.getShopId());
                tuanShareOrder.setShareStatus(shareDetail.getShareStatus());
                tuanShareOrder.setTuanOrderId(shareDetail.getTuanOrderId());

                var res = payCenterApiClient.asyncCreateShareOrder(request);

                if (res.getCode() == 1 && res.getData() != null && res.getData().isSuccess() && res.getData().getShareOrderList() != null && !res.getData().getShareOrderList().isEmpty()) {
                    String payShareOrderId = res.getData().getShareOrderList().stream()
                            .filter(p -> p.getOrderNo().equals(shareDetail.getTuanShareOrderId()))
                            .map(SharePaymentOrderResponse::getPayShareOrderId)
                            .findFirst()
                            .orElse("");

                    shareDetail.setPayShareOrderId(payShareOrderId);
                    tuanShareOrder.setPayShareOrderId(payShareOrderId);
                    shareDetail.setShareStatus(TuanShareStatus.Sharing.getCode());
                    tuanShareOrder.setShareStatus(TuanShareStatus.Sharing.getCode());

                    tuanShareDetailRepository.updateById(shareDetail);
                    tuanShareOrderRepository.saveOrUpdate(tuanShareOrder);

                    return CodeEnum.SUCCESS.getCode();
                } else {
                    tuanShareOrder.setErrMsg(res.getMessage());
                    tuanShareOrder.setShareStatus(TuanShareStatus.CreateFailed.getCode());

                    tuanShareDetailRepository.updateById(shareDetail);
                    tuanShareOrderRepository.saveOrUpdate(tuanShareOrder);

                    return CodeEnum.ShareFailed.getCode();
                }
            } else {
                shareDetail.setCouponStatus(getTuanCouponUseStatus(currentCouponInfo.getUseState()));
                shareDetail.setUpdateTime(LocalDateTime.now());
                tuanShareDetailRepository.updateById(shareDetail);
            }

            return CodeEnum.SUCCESS.getCode();
        } catch (Exception ex) {
            log.error("", ex);
            return CodeEnum.FAIL.getCode();
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 运行拼团结果通知任务
     */
    public Integer runGroupResultMessageTask(long mallId, long tuanId, long groupId) {
        GroupFound groupFoundInfo = groupFoundRepository.getGroupFound(mallId, tuanId, groupId);
        if (groupFoundInfo == null) {
            return CodeEnum.GroupIsNotExist.getCode();
        }
        //拼团中返回true
        if (groupFoundInfo.getGroupStatus() != GroupStatus.SpellSuccess.getCode() && groupFoundInfo.getGroupStatus() != GroupStatus.SpellFailed.getCode()) {
            return CodeEnum.SUCCESS.getCode();
        }
        //获取参团成功记录
        List<GroupItem> groupItemList = groupItemRepository.getGroupItemList(mallId, tuanId, groupId, OfferedGroupStatus.OfferedSuccess.getCode());
        if (groupItemList.size() <= 0) {
            return CodeEnum.GroupItemIsNotExist.getCode();
        }
        List<String> orderIdList = groupItemList.stream().map(GroupItem::getOrderId).distinct().collect(Collectors.toList());
        List<Order> orderList = orderRepository.getGroupOrder(mallId, tuanId, groupId, orderIdList);
        if (!orderList.isEmpty()) {
            List<Order> groupSuccessList;
            //拼团人员昵称
            StringBuilder groupMembersName = new StringBuilder();
            if (groupFoundInfo.getGroupStatus() == GroupStatus.SpellSuccess.getCode()) {
                groupSuccessList = orderList.stream().filter(it -> it.getGroupStatus() == GroupStatus.SpellSuccess.getCode()).toList();
                for (int i = 0; i < groupSuccessList.size(); i++) {
                    if (i == 0) {
                        groupMembersName.append(groupSuccessList.get(i).getNickName());
                    } else {
                        groupMembersName.append("、").append(groupSuccessList.get(i).getNickName());
                    }
                }
            }
            TemplateMessage request = new TemplateMessage();
            request.setBusinessId("group");
            request.setBusinessModuleId("group");
            request.setBusinessNodeId("spellgroupsuccess");
            request.setMallId((int) groupFoundInfo.getMallId());

            Map<String, String> parameters = new HashMap<>();
            SendMessageRequest sendMessageRequest = new SendMessageRequest();
            sendMessageRequest.setModule("group");
            sendMessageRequest.setOrder(new OrderCollection());
            sendMessageRequest.setMallId(groupFoundInfo.getMallId());

            for (Order order : orderList) {
                if (order.getGroupStatus() == GroupStatus.SpellSuccess.getCode()) {
                    request.setBusinessNodeId("spellgroupsuccess");
                    parameters = new HashMap<>();
                    parameters.put("OrderId", order.getId());
                    parameters.put("GroupMembers", groupMembersName.toString());
                    parameters.put("Cash", order.getPayCash().toString());
                    parameters.put("TuanName", order.getTuanName());

                    sendMessageRequest.setEvent("spellgroupsuccess");
                } else if (order.getGroupStatus() == GroupStatus.SpellFailed.getCode()) {
                    request.setBusinessNodeId("spellgroupfailure");
                    parameters = new HashMap<>();
                    parameters.put("OrderId", order.getId());
                    parameters.put("GoodsAmount", order.getPayCash().toString());
                    parameters.put("RefundAmont", order.getPayCash().toString());
                    parameters.put("TuanName", order.getTuanName());

                    sendMessageRequest.setEvent("spellgroupfailure");
                }
                request.setUserId(order.getUserId());
                request.setParameters(parameters);
                if (TemplateMessage.validateMessage(request, null)) {
                    msgApiClient.send(new TemplateMessageRequest(request));
                }

                sendMessageRequest.setParameters(parameters);
                UserAuth userAuth = new UserAuth();
                userAuth.setUserId(order.getUserId());
                sendMessageRequest.setUserAuth(userAuth);

                msg2ApiClient.sendMessage(sendMessageRequest);
            }
        }
        return CodeEnum.SUCCESS.getCode();
    }

    /**
     * 积分扣除失败
     */
    public boolean deductScoreFailed(Order order, OrderStatus closeOrderStatus, int retryCount) {
        log.info("经过{}次抵扣积分失败，订单需关闭，订单状态:{}积分状态:{}", retryCount, order.getOrderStatus().toString(), order.getScoreStatus());
        boolean success = true;
        if (order.getScoreStatus() == OrderResourceStatus.Consumed.getCode() || order.getScoreStatus() == OrderResourceStatus.ConsumeFailed.getCode()) {
            return success;
        }
        if (order.getCashPayStatus() == MoneyPayStatus.Payed.getCode()) {
            String refundReason = closeOrderStatus.getDesc() + ",系统退款";
            //自动退款
            var res = orderRefundService.applySystemRefundOrder(order, refundReason, order.getPayChannel());

            if (res.getCode() == CodeEnum.SUCCESS.getCode()) {
                //订单关闭
                success = addCloseOrderAtOnceTask(order.getId(), closeOrderStatus.getDesc(), closeOrderStatus.getCode());
            } else {
                success = false;
            }
        }
        return success;
    }

    /**
     * 运行积分扣除Task
     */
    public boolean runDeductScoreTask(Order order, int retryCount) {
        log.info("第{}次，调用积分扣除接口，订单状态:{}积分状态:{}", retryCount, order.getOrderStatus().toString(), order.getScoreStatus());

        if (order.getOrderStatus() == OrderStatus.GroupExpire.getCode()) {
            return deductScoreFailed(order, OrderStatus.GroupExpire, retryCount);
        } else if (order.getOrderStatus() == OrderStatus.Expire.getCode()) {
            return deductScoreFailed(order, OrderStatus.Expire, retryCount);
        } else if (order.getOrderStatus() != OrderStatus.Paying.getCode()) {
            return true;
        }

        List<OrderItem> orderItems = orderItemRepository.getOrderItemsByOrderId(order.getId());
        if (orderItems == null || orderItems.isEmpty()) {
            return true;
        }

        String resourceId = String.format("tuan_deductscore_%s", order.getId());
        int lockExpire = 1000;

        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                return false;
            }
            boolean isDeductScore = false;
            if (order.getUsedScore() > 0) {
                StringBuilder logSb = new StringBuilder();
                //验证积分
                MallCardGetRequest mallCardRequest = new MallCardGetRequest();
                mallCardRequest.setMallID(order.getMallId());
                mallCardRequest.setUserID(order.getUserId());
                mallCardRequest.setIsRealBonus(true);
                mallCardRequest.setIsDynamicCode(false);

                ResultVO<MallCardCModel> mallCardResponse = userApiClient.getMallCard(mallCardRequest);
                if (mallCardResponse != null && mallCardResponse.data != null) {
                    //积分不足
                    if (mallCardResponse.data.getBonus() < order.getUsedScore()) {
                        boolean result = deductScoreFailed(order, OrderStatus.ScoreDeductFailed, retryCount);
                        log.info("订单号:{},第{}次，调用积分扣除接口，积分不足:", order.getId(), retryCount);
                        return result;
                    }
                }
                //抵扣积分
                BonusPostRequest bonusRequest = new BonusPostRequest();
                bonusRequest.setMallId(order.getMallId());
                bonusRequest.setBonus(-order.getUsedScore());
                bonusRequest.setUserId(order.getUserId());
                bonusRequest.setBonusAction(BonusAction.Groupon_Redu.getCode());
                bonusRequest.setBonusTime(LocalDateTime.now());
                bonusRequest.setRefId(order.getId());
                bonusRequest.setReason("积分抵团购");

                //扣积分接口
                var bonusResponse = userApiClient.modifyVipBonus(bonusRequest);
                log.info("第{}次，调用积分扣除接口，订单状态:{},抵扣结果:{}", retryCount, order.getOrderStatus().toString(), bonusResponse.code.toString());
                if (bonusResponse.code == 1 || bonusResponse.code == 3) {
                    order.setScoreStatus(OrderResourceStatus.Consumed.getCode());
                    isDeductScore = true;
                }
                //积分不足
                else if (bonusResponse.code == 5) {
                    boolean result = deductScoreFailed(order, OrderStatus.ScoreDeductFailed, retryCount);
                    log.info("第{}次，调用积分扣除接口，订单状态:{},扣除失败结果:{}", retryCount, order.getOrderStatus().toString(), result);
                    return result;
                }
            } else {
                return true;
            }
            if (!isDeductScore) {
                return false;
            }
            List<OrderItemLog> logs = new ArrayList<>(orderItems.size() + 1);

            //判断现有订单状态,是否过期
            order = orderRepository.getOrder(order.getId());
            boolean isOrderExpire = false;
            OrderItemLog orderLog = new OrderItemLog(order);
            orderLog.setOldScoreStatus(order.getScoreStatus());
            orderLog.setNewScoreStatus(OrderResourceStatus.Consumed.getCode());
            order.setScoreStatus(OrderResourceStatus.Consumed.getCode());
            if (order.getOrderStatus() == OrderStatus.Expire.getCode() || order.getOrderStatus() == OrderStatus.GroupExpire.getCode()) {
                isOrderExpire = true;
                orderItems = orderItemRepository.getOrderItemsByOrderId(order.getId());
            } else {
                orderLog.setOldOrderStatus(order.getOrderStatus());
                orderLog.setNewOrderStatus(OrderStatus.Payed.getCode());
                order.setOrderStatus(OrderStatus.Payed.getCode());
                order.setSendCouponStatus(SendCouponStatus.Delivering.getCode());
            }
            orderLog.setContent("积分抵团购");
            logs.add(orderLog);

            //改变订单积分状态
            for (OrderItem item : orderItems) {
                OrderItemLog itemLog = new OrderItemLog(item);
                if (item.getItemScore().compareTo(BigDecimal.ZERO) > 0) {
                    itemLog.setOldScoreStatus(item.getScoreStatus());
                    itemLog.setNewScoreStatus(OrderResourceStatus.Consumed.getCode());
                    itemLog.setContent("积分抵团购,支付完成");
                    item.setScoreStatus(OrderResourceStatus.Consumed.getCode());
                } else {
                    itemLog.setContent("支付完成");
                }
                if (!isOrderExpire) {
                    itemLog.setOldOrderStatus(item.getOrderStatus());
                    itemLog.setNewOrderStatus(OrderStatus.Payed.getCode());
                    item.setOrderStatus(OrderStatus.Payed.getCode());
                }
                logs.add(itemLog);
            }
            //订单过期,退积分
            if (isOrderExpire) {
                if (!StringUtils.isEmpty(order.getSystemRefundOrderId())) {
                    RefundOrder refundOrder = orderRefundService.getRefundOrder(order.getSystemRefundOrderId());
                    RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
                    refundOrderLog.setOldScoreRefundStatus(refundOrder.getScoreRefundStatus());
                    refundOrderLog.setNewScoreRefundStatus(OrderResourceStatus.Returning.getCode());
                    refundOrderLog.setContent("异常抵扣积分,之前退还积分:" + refundOrder.getScore() + "分,现需退还积分:" + order.getUsedScore() + "分");
                    refundOrder.setScoreRefundStatus(OrderResourceStatus.Returning.getCode());
                    refundOrder.setScore(BigDecimal.valueOf(order.getUsedScore()));
                    boolean isRollBackScore = orderTransService.updateRefundOrder(refundOrder, refundOrderLog, order, orderItems, logs);
                    if (isRollBackScore) {
                        TaskInfo taskInfo = new TaskInfo();
                        taskInfo.setKey(TaskConstant.ReturnScoreTaskKey);
                        taskInfo.setId(order.getSystemRefundOrderId());
                        taskInfo.setIsNeedGuid(true);
                        taskCenter.createTask(taskInfo);
                    }
                }
                return true;
            }

            boolean success = orderTransService.updateOrder(order, orderItems, logs);

            if (!success) {
                return false;
            }

            //增加已售数量
            tuanService.addSaledNumber(order.getTuanId(), order.getId(), order.getBuyCount());
            //拼团增加参团成功逻辑
            if (order.getTuanType() == TuanType.Group.getCode() && order.getGroupId() > 0) {
                success = addOfferedGroupSucceedTask(order);
            }
            //其余团购发券
            else {
                success = addDeliveryCouponTask(order);
                //新增新天地自动化营销任务
                try {
                    addAutoMatetask(order);
                } catch (Exception ignore) {
                    log.error("", ignore);
                }
            }
            return success;
        } catch (Exception ex) {
            log.error("", ex);
            return false;
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    public Integer doAutoFoundGroup(long mallId, long tuanId, long groupId) {
        TuanOffer tuan = tuanRepository.getTuan(mallId, tuanId);
        if (tuan == null) {
            return CodeEnum.TuanNotFound.getCode();
        }

        GroupFound groupFoundInfo = groupFoundRepository.getGroupFound(mallId, tuanId, groupId);
        if (groupFoundInfo == null) {
            return CodeEnum.GroupIsNotExist.getCode();
        }
        //拼团成功返回true
        if (groupFoundInfo.getGroupStatus() == GroupStatus.SpellSuccess.getCode() || groupFoundInfo.getGroupStatus() == GroupStatus.SpellFailed.getCode()) {
            return CodeEnum.SUCCESS.getCode();
        }
        //获取拼团已参团记录(参团中，参团成功)
        List<Integer> statusList = new ArrayList<>();
        statusList.add(OfferedGroupStatus.Offering.getCode());
        statusList.add(OfferedGroupStatus.OfferedSuccess.getCode());
        List<GroupItem> groupItemList = groupItemRepository.getGroupItemList(mallId, tuanId, groupId, statusList);

        if (groupItemList.size() <= 0) {
            return CodeEnum.GroupItemIsNotExist.getCode();
        }
        List<String> orderIdList = groupItemList.stream().map(GroupItem::getOrderId).distinct().collect(Collectors.toList());
        List<Order> orderList = orderRepository.getGroupOrder(mallId, tuanId, groupId, orderIdList);
        if (!orderList.isEmpty()) {

            List<Order> notPaidOrderList = orderList.stream().filter(it -> it.getOrderStatus() == OrderStatus.Created.getCode() || it.getOrderStatus() == OrderStatus.Paying.getCode()).toList();
            String resourceId = String.format("tuan_expirefoundgroup_%d", groupId);
            int lockExpire = 100 * orderList.size();
            lockExpire = Math.max(lockExpire, 1000);

            RLock lock = redissonClient.getLock(resourceId);
            try {
                if (!lock.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                    return CodeEnum.ResourceBusy.getCode();
                }

                //到期自动成团
                if (tuan.getIsFormedAtMaturity()) {
                    //更改拼团状态
                    groupFoundInfo.setGroupStatus(GroupStatus.SpellSuccess.getCode());
                    groupFoundInfo.setFormSuccessTime(groupFoundInfo.getExpireTime());
                    groupFoundInfo.setFoundGroupWay(FoundGroupWayType.SystemAuto.getCode());
                    groupFoundRepository.updateGroupResult(groupFoundInfo);
                    //需回滚库存数量
                    int roallBackStock = 0;
                    for (Order order : orderList) {
                        if (order.getOrderStatus() == OrderStatus.Payed.getCode()) {
                            //新增发券业务
                            addDeliveryCouponTask(order);
                            //新天地自动化营销
                            addAutoMatetask(order);

                            //改变订单团购状态
                            List<OrderItemLog> logs = new ArrayList<>();
                            OrderItemLog orderLog = new OrderItemLog();
                            orderLog.setOrderId(order.getId());
                            orderLog.setOldGroupStatus(order.getGroupStatus());
                            orderLog.setNewGroupStatus(GroupStatus.SpellSuccess.getCode());

                            String logInfo = String.format("拼单成功,拼团号:%d", order.getGroupId());
                            orderLog.setVersion(order.getVersion() + 1);
                            orderLog.setContent(logInfo);
                            logs.add(orderLog);
                            order.setGroupStatus(GroupStatus.SpellSuccess.getCode());
                            orderTransService.updateOrder(order, new ArrayList<>(), logs);
                        } else if (order.getOrderStatus() == OrderStatus.Created.getCode()) {
                            //过期订单中已有回退库存操作
                            addCloseOrderAtOnceTask(order.getId(), "拼团已过期", OrderStatus.GroupExpire.getCode());
                        } else if (order.getOrderStatus() == OrderStatus.Paying.getCode()) {
                            //自动退款
                            var res = orderRefundService.applySystemRefundOrder(order, "拼团已过期,系统退款", order.getPayChannel());
                            if (res.getCode() == CodeEnum.SUCCESS.getCode()) {
                                //订单关闭
                                addCloseOrderAtOnceTask(order.getId(), "拼团已过期", OrderStatus.GroupExpire.getCode());
                            }
                        } else {
                        }
                    }
                    //计算需返还的库存
                    GroupItem masterGroupItem = groupItemList.stream().filter(it -> it.getIdentityType() == GroupIdentityType.Leader.getCode()).findFirst().orElse(null);
                    int notOfferedNumber = groupFoundInfo.getGroupPeopleNumber() - groupFoundInfo.getOfferedNumber();
                    roallBackStock = !notPaidOrderList.isEmpty() ? notPaidOrderList.size() + notOfferedNumber : notOfferedNumber;
                    if (masterGroupItem != null && roallBackStock > 0) {
                        //退库存
                        tuanService.rollbackStock(tuanId, roallBackStock, masterGroupItem.getOrderId());
                    }
                }
                //未勾选到期自动成团 退款退积分
                else {
                    //更改拼团状态
                    groupFoundInfo.setGroupStatus(GroupStatus.SpellFailed.getCode());
                    groupFoundInfo.setFormFailedTime(groupFoundInfo.getExpireTime());
                    groupFoundRepository.updateGroupResult(groupFoundInfo);

                    //获取订单扩展表
                    List<OrderExtend> orderExtendList = orderExtendRepository.getByIds(orderIdList);

                    for (Order order : orderList) {
                        if (order.getOrderStatus() == OrderStatus.Payed.getCode()) {
                            //已扣除的库存
                            int deductedStock = order.getBuyCount() - 1;
                            if (order.getUserId() == groupFoundInfo.getUserId()) {
                                deductedStock = order.getBuyCount() + groupFoundInfo.getGroupPeopleNumber() - 1;
                            }
                            //退库存
                            tuanService.rollbackStock(order.getTuanId(), deductedStock, order.getId());

                            //获取订单扩展表
                            OrderExtend orderExtend = orderExtendList.stream().filter(p -> p.getId().equals(order.getId())).findFirst().orElse(null);

                            //团购用户购买数
                            if (orderExtend != null && orderExtend.getBuyLimitExtend() != null) {
                                //全局限购
                                if (orderExtend.getBuyLimitExtend().getGeneralDeducted()) {
                                    //退可购买数
                                    tuanService.rollbackUserBuyLimit(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId());
                                }
                                //每月限购
                                if (orderExtend.getBuyLimitExtend().getMonthDeducted()) {
                                    tuanService.rollbackTuanCyclicUserBuyLimit(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId(), BuyLimitType.Month, order.getCreateTime());
                                } else if (orderExtend.getBuyLimitExtend().getWeekDeducted()) {
                                    tuanService.rollbackTuanCyclicUserBuyLimit(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId(), BuyLimitType.Week, order.getCreateTime());
                                } else if (orderExtend.getBuyLimitExtend().getDayDeducted()) {
                                    tuanService.rollbackTuanCyclicUserBuyLimit(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId(), BuyLimitType.Day, order.getCreateTime());
                                }
                            }

                            //拼单失败,系统退款，已有退积分任务
                            Map<String, Object> taskContext = new HashMap<>();
                            taskContext.put("refundReason", "拼单失败,系统退款");
                            taskContext.put("channel", order.getPayChannel());

                            TaskInfo taskInfo = new TaskInfo();
                            taskInfo.setKey(TaskConstant.SystemRefundTaskKey);
                            taskInfo.setId(order.getId());
                            taskInfo.setContext(taskContext);
                            taskCenter.createTask(taskInfo);

                            //进行新版营销活动相关回收
                            tuanService.createRollbackActivityOrder(order.getTuanId(), order.getUserId(), order.getMallId(), order.getId(), false);
                        } else if (order.getOrderStatus() == OrderStatus.Created.getCode()) {
                            //过期订单中已有回退库存操作
                            addCloseOrderAtOnceTask(order.getId(), "拼单已过期", OrderStatus.GroupExpire.getCode());
                        } else if (order.getOrderStatus() == OrderStatus.Paying.getCode()) {
                            //自动退款
                            var res = orderRefundService.applySystemRefundOrder(order, "拼团已过期,系统退款", order.getPayChannel());
                            if (res.getCode() == CodeEnum.SUCCESS.getCode()) {
                                //订单关闭
                                addCloseOrderAtOnceTask(order.getId(), "拼团已过期", OrderStatus.ScoreDeductFailed.getCode());
                            }
                        }
                    }
                }
                //新增拼团通知任务
                addGroupResultMessageTask(mallId, tuanId, groupId);
            } catch (Exception ignore) {
                log.error("", ignore);
                return CodeEnum.FAIL.getCode();
            } finally {
                if (lock.isHeldByCurrentThread()) {
                    lock.unlock();
                }
            }
        }
        return CodeEnum.SUCCESS.getCode();
    }

    public Integer doEnoughPeopleFoundGroup(long mallId, long tuanId, long groupId) {
        TuanOffer tuan = tuanRepository.getTuan(mallId, tuanId);
        if (tuan == null) {
            return CodeEnum.TuanNotFound.getCode();
        }
        GroupFound groupFoundInfo = groupFoundRepository.getGroupFound(mallId, tuanId, groupId);
        if (groupFoundInfo == null) {
            return CodeEnum.GroupIsNotExist.getCode();
        }
        //拼团成功返回true
        if (groupFoundInfo.getGroupStatus() == GroupStatus.SpellSuccess.getCode() || groupFoundInfo.getGroupStatus() == GroupStatus.SpellFailed.getCode()) {
            return CodeEnum.SUCCESS.getCode();
        }
        //获取拼团参团成功记录
        List<GroupItem> groupItemList = groupItemRepository.getGroupItemList(mallId, tuanId, groupId, OfferedGroupStatus.OfferedSuccess.getCode());
        if (groupItemList.isEmpty()) {
            return CodeEnum.GroupItemIsNotExist.getCode();
        }
        if (groupItemList.size() == groupFoundInfo.getGroupPeopleNumber() && groupFoundInfo.getGroupPeopleNumber() == groupFoundInfo.getOfferedNumber()) {
            List<String> orderIdList = groupItemList.stream().map(GroupItem::getOrderId).distinct().collect(Collectors.toList());
            List<Order> orderList = orderRepository.getGroupOrder(mallId, tuanId, groupId, orderIdList);
            if (!orderList.isEmpty()) {
                String resourceId = String.format("tuan_enoughpeoplegroup_%d", groupId);
                int lockExpire = 100 * orderList.size();
                lockExpire = Math.max(lockExpire, 1000);

                RLock lock = redissonClient.getLock(resourceId);
                try {
                    if (!lock.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                        return CodeEnum.ResourceBusy.getCode();
                    }

                    //更改拼团状态
                    groupFoundInfo.setGroupStatus(GroupStatus.SpellSuccess.getCode());
                    groupFoundInfo.setFormSuccessTime(LocalDateTime.now());
                    groupFoundInfo.setFoundGroupWay(FoundGroupWayType.ActiveJoin.getCode());
                    groupFoundRepository.updateGroupResult(groupFoundInfo);

                    for (Order order : orderList) {
                        //新增发券业务
                        addDeliveryCouponTask(order);
                        //新天地自动化营销
                        addAutoMatetask(order);
                        //改变订单状态
                        List<OrderItemLog> logs = new ArrayList<>();
                        OrderItemLog orderLog = new OrderItemLog();
                        orderLog.setOrderId(order.getId());
                        orderLog.setOldGroupStatus(order.getGroupStatus());
                        orderLog.setNewGroupStatus(GroupStatus.SpellSuccess.getCode());

                        String logInfo = String.format("拼单成功,拼团号:%d", order.getGroupId());
                        orderLog.setVersion(order.getVersion() + 1);
                        orderLog.setContent(logInfo);

                        logs.add(orderLog);
                        order.setGroupStatus(GroupStatus.SpellSuccess.getCode());
                        orderTransService.updateOrder(order, new ArrayList<>(), logs);
                    }
                    //新增拼团通知任务
                    addGroupResultMessageTask(mallId, tuanId, groupId);
                } catch (Exception ignore) {
                    log.error("", ignore);
                    return CodeEnum.FAIL.getCode();
                } finally {
                    if (lock.isHeldByCurrentThread()) {
                        lock.unlock();
                    }
                }
            }
        }
        return CodeEnum.SUCCESS.getCode();
    }

    private ResponseModel<Void> onPayCallback(int channel, String orderId, String payNumber, BigDecimal fee, LocalDateTime payTime) {
        log.debug("OnPayCallback called, channel:{}, orderId:{}, payNumber:{}, fee:{}, payTime:{}", channel, orderId, payNumber, fee, payTime.toString());
        ResponseModel<Void> checkRes = checkPayCallbackArg(channel, orderId, payNumber, fee, payTime);
        if (checkRes != null) {
            return checkRes;
        }
        Integer code = CodeEnum.SUCCESS.getCode();
        RLock lock = redissonClient.getLock("lock_" + orderId);
        try {
            if (!lock.tryLock(1000, TimeUnit.MILLISECONDS)) {
                return new ResponseModel<>(CodeEnum.ResourceBusy);
            }

            Order order = orderRepository.getOrder(orderId);
            if (order == null) {
                log.error("OnPayCallback order null, fee:{}, orderId:{}, payNumber:{}", fee, orderId, payNumber);
                code = CodeEnum.SUCCESS.getCode();
            } else {
                OrderStatus anEnum = CommonEnum.getEnum(order.getOrderStatus(), OrderStatus.class);
                switch (anEnum) {
                    case Created:
                        code = orderPayed(order, channel, orderId, payNumber, fee, payTime);
                        break;
                    case Init:
                    case Expire:
                    case GroupExpire:
                    case UserCanceled:
                        log.info("异常支付成功, orderId:{}, orderStatus:{}, payNumber:{}, payTime:{}, channel:{}, fee:{}", order.getId(), order.getOrderStatus(), payNumber, payTime, channel, fee);
                        ResponseModel<RefundOrder> refundRes = orderRefundService.applySystemRefundOrder(order, "异常支付，订单状态为" + anEnum.getDesc(), channel);
                        code = refundRes.getCode();
                        break;
                    case Payed:
                        boolean isAllPayed = false;
                        if (order.getUsedScore() > 0) {
                            if (order.getScoreStatus() == OrderResourceStatus.Consumed.getCode()) {
                                isAllPayed = true;
                            }
                        } else {
                            isAllPayed = true;
                        }
                        if (isAllPayed) {
                            if (order.getTuanType() == TuanType.Group.getCode() && order.getGroupId() > 0) {
                                addOfferedGroupSucceedTask(order);
                            } else {
                                boolean addTaskSuccess = addDeliveryCouponTask(order);
                                try {
                                    addAutoMatetask(order);
                                } catch (Exception ex) {
                                    log.info("新增新天地自动化营销任务异常:{}", ex.getMessage());
                                }
                                if (!addTaskSuccess) {
                                    code = CodeEnum.AddTaskFailed.getCode();
                                }
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
            log.debug("OnPayCallback result, channel:{}, orderId:{}, payNumber:{}, fee:{}, payTime:{}, code:{}", channel, orderId, payNumber, fee, payTime, code);
            return new ResponseModel<>(code);
        } catch (Exception ex) {
            log.error("OnPayCallback exception, channel:{}, orderId:{}, payNumber:{}, fee:{}, payTime:{} {}", channel, orderId, payNumber, fee, payTime, ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    private Integer orderPayed(Order order, int channel, String orderId, String payNumber, BigDecimal fee, LocalDateTime payTime) {
        if (order.getPayCash().compareTo(fee) != 0) {
            log.error("OrderPayedAsync fee invalid, order.PayCash:{}, fee:{}, orderId:{}, payNumber:{}", order.getPayCash(), fee, orderId, payNumber);
            return CodeEnum.SUCCESS.getCode();
        }
        List<OrderItem> items = orderItemRepository.getOrderItemsByOrderId(order.getId());
        if (items == null || items.isEmpty()) {
            log.error("OrderPayedAsync order items not found, orderId:{}, payNumber:{}", orderId, payNumber);
            return CodeEnum.SUCCESS.getCode();
        }
        boolean writeDbSuccess = false;
        boolean isGroupOrder = false;
        if (order.getTuanType() == TuanType.Group.getCode() && order.getGroupId() > 0) {
            isGroupOrder = true;
        }
        OrderItemLog orderLog = new OrderItemLog();
        boolean isMixedPay = false;
        if (order.getUsedScore() > 0) {
            isMixedPay = true;
            orderLog.setOldOrderStatus(order.getOrderStatus());
            orderLog.setNewOrderStatus(OrderStatus.Paying.getCode());
            order.setOrderStatus(OrderStatus.Paying.getCode());
        } else {
            orderLog.setOldOrderStatus(order.getOrderStatus());
            orderLog.setNewOrderStatus(OrderStatus.Payed.getCode());
            order.setOrderStatus(OrderStatus.Payed.getCode());
            order.setSendCouponStatus(SendCouponStatus.Delivering.getCode());
        }
        String payInfo = String.format("OrderPayed,channel:%s,number:%s,fee:%s,time:%s", channel, payNumber, fee, payTime);

        orderLog.setOrderId(order.getId());
        orderLog.setOldCashPayStatus(order.getCashPayStatus());
        orderLog.setNewCashPayStatus(MoneyPayStatus.Payed.getCode());
        orderLog.setOldPayNumber(order.getPayNumber());
        orderLog.setNewPayNumber(payNumber);
        orderLog.setVersion(order.getVersion() + 1);
        orderLog.setContent(payInfo);
        order.setCashPayStatus(MoneyPayStatus.Payed.getCode());
        order.setPayNumber(payNumber);
        order.setPayTime(payTime);
        order.setPayChannel(channel);

        List<OrderItemLog> logs = new ArrayList<>(items.size() + 1);
        logs.add(orderLog);
        for (OrderItem item : items) {
            OrderItemLog itemLog = new OrderItemLog();
            if (isMixedPay) {
                itemLog.setOldOrderStatus(item.getOrderStatus());
                itemLog.setNewOrderStatus(OrderStatus.Paying.getCode());
                item.setOrderStatus(OrderStatus.Paying.getCode());
            } else {
                itemLog.setOldOrderStatus(item.getOrderStatus());
                itemLog.setNewOrderStatus(OrderStatus.Payed.getCode());
                item.setOrderStatus(OrderStatus.Payed.getCode());
            }
            itemLog.setOrderId(order.getId());
            itemLog.setOrderItemId(item.getId());
            itemLog.setOldCashPayStatus(item.getCashPayStatus());
            itemLog.setNewCashPayStatus(MoneyPayStatus.Payed.getCode());
            itemLog.setOldPayNumber(item.getOrderPayNumber());
            itemLog.setNewPayNumber(payNumber);
            itemLog.setVersion(item.getVersion() + 1);
            itemLog.setContent(payInfo);
            logs.add(itemLog);
            item.setCashPayStatus(MoneyPayStatus.Payed.getCode());
            item.setScoreStatus(item.getItemScore().compareTo(BigDecimal.ZERO) > 0 ? OrderResourceStatus.WaitConsume.getCode() : OrderResourceStatus.None.getCode());
            item.setOrderPayNumber(payNumber);
            item.setPayTime(payTime);
            item.setPayChannel(channel);
        }
        writeDbSuccess = orderTransService.updateOrder(order, items, logs);
        if (!writeDbSuccess) {
            return CodeEnum.FAIL.getCode();
        }
        if (isMixedPay) {
            TaskInfo taskInfo = new TaskInfo();
            taskInfo.setKey(TaskConstant.DeductScoreTaskKey);
            taskInfo.setId(order.getId());
            taskCenter.createTask(taskInfo);
        }
        boolean success = false;
        if (!isMixedPay) {
            tuanService.increTuanSaled(order.getTuanId(), order.getBuyCount());

            if (isGroupOrder) {
                success = addOfferedGroupSucceedTask(order);
                if (!success) {
                    return CodeEnum.AddOfferedGroupTaskFailed.getCode();
                }
            } else {
                success = addDeliveryCouponTask(order);
                try {
                    addAutoMatetask(order);
                } catch (Exception ex) {
                    log.info("新增新天地自动化营销任务异常:{}", ex.getMessage());
                }
            }
        }
        int code = CodeEnum.SUCCESS.getCode();
        if (!success) {
            code = CodeEnum.AddDeliveryCouponTaskFailed.getCode();
        }
        return code;
    }

    private ResponseModel<Void> checkPayCallbackArg(int channel, String orderId, String payNumber, BigDecimal fee, LocalDateTime payTime) {
        if (payTime == null) {
            return new ResponseModel<>(CodeEnum.PayTimeEmpty);
        }
        if (channel == PayType.NoSelect.getCode()) {
            return new ResponseModel<>(CodeEnum.ChannelEmpty);
        }
        if (StringUtils.isEmpty(orderId)) {
            return new ResponseModel<>(CodeEnum.OrderIdEmpty);
        }
        if (StringUtils.isEmpty(payNumber)) {
            return new ResponseModel<>(CodeEnum.PayNumberEmpty);
        }
        if (fee.compareTo(BigDecimal.ZERO) <= 0) {
            return new ResponseModel<>(CodeEnum.FeeInvalid);
        }
        return null;
    }

    /**
     * 添加拼团订单业务处理逻辑
     *
     * @param order 订单信息
     * @return 是否添加成功
     */
    private boolean addOfferedGroupSucceedTask(Order order) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.OfferedGroupSucceedTaskKey);
        taskInfo.setId(order.getId());
        return taskCenter.createTask(taskInfo);
    }

    private boolean addDeliveryCouponTask(Order order) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.DeliveryCouponTaskKey);
        taskInfo.setId(order.getId());
        return taskCenter.createTask(taskInfo);
    }

    /**
     * 添加自动化营销任务
     *
     * @param order 订单信息
     * @return 是否添加成功
     */
    boolean addAutoMatetask(Order order) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.AutomatemarketTaskKey);
        taskInfo.setId(order.getId());
        return taskCenter.createTask(taskInfo);
    }

    public boolean addGroupResultMessageTask(long mallId, long tuanId, long groupId) {
        try {
            Map<String, Object> context = new HashMap<>();
            context.put("MallID", mallId);
            context.put("TuanId", tuanId);
            context.put("GroupId", groupId);

            TaskInfo taskInfo = new TaskInfo();
            taskInfo.setKey(TaskConstant.GroupResultMessageTaskKey);
            taskInfo.setId(String.valueOf(groupId));
            taskInfo.setContext(context);
            taskInfo.setIsNeedGuid(true);

            return taskCenter.createTask(taskInfo);
        } catch (Exception ex) {
            log.error("", ex);
            return false;
        }
    }

    /**
     * 关闭订单任务
     */
    public boolean addCloseOrderAtOnceTask(String orderId, String reason, Integer orderStatus) {
        Map<String, Object> context = new HashMap<>();
        context.put("ColsedReason", reason);
        context.put("ClosedStatus", orderStatus);

        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.ClosedOrderAtOnceTaskKey);
        taskInfo.setId(orderId);
        taskInfo.setContext(context);

        return taskCenter.createTask(taskInfo);
    }

    /**
     * 根据券使用状态获取团购券的状态
     * @param useCouponState 券使用状态
     * @return 团购券使用状态
     */
    private Integer getTuanCouponUseStatus(Integer useCouponState) {
        TuanCouponUseStatus tuanCouponUseStatus = switch (CommonEnum.getEnum(useCouponState, TuanCouponUseStatus.class)) {
            case Expire -> TuanCouponUseStatus.Expire;
            case Used -> TuanCouponUseStatus.Used;
            case Abandoned -> TuanCouponUseStatus.Abandoned;
            case GroupbuyCancel -> TuanCouponUseStatus.GroupbuyCancel;
            default -> TuanCouponUseStatus.Normal;
        };

        return tuanCouponUseStatus.getCode();
    }
}
