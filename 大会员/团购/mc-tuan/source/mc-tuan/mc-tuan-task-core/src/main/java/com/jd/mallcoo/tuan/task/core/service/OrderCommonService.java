package com.jd.mallcoo.tuan.task.core.service;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.task.TaskRunInfo;
import com.jd.mallcoo.tuan.common.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.common.utils.TypeConvert;
import com.jd.mallcoo.tuan.common.utils.VersionUtil;
import com.jd.mallcoo.tuan.pojo.mongo.*;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderGoodsInfo;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItemLog;
import com.jd.mallcoo.tuan.service.contract.dto.ActivityBusinessInfo;
import com.jd.mallcoo.tuan.service.contract.dto.DeliveryCouponInfo;
import com.jd.mallcoo.tuan.service.contract.dto.DeliveryErrorRecordDto;
import com.jd.mallcoo.tuan.service.contract.response.DeliveryCouponResultDto;
import com.jd.mallcoo.tuan.task.core.client.Coupon2ApiClient;
import com.jd.mallcoo.tuan.task.core.client.dto.GetCouponListByBusinessIDsOut;
import com.jd.mallcoo.tuan.task.core.client.response.SendCouponModel;
import com.jd.mallcoo.tuan.task.core.client.dto.SendCouponUserInfo;
import com.jd.mallcoo.tuan.task.core.client.request.SendCouponParam;
import com.jd.mallcoo.tuan.task.core.objmapping.DeliveryErrorRecordMapping;
import com.jd.mallcoo.tuan.task.core.repository.mongo.*;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderGoodsInfoRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderRepository;
import org.apache.commons.lang3.StringUtils;
import org.apache.commons.lang3.math.NumberUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

@Service
public class OrderCommonService {

    private final static Logger logger = LoggerFactory.getLogger(OrderCommonService.class);

    private final static int SingleDeliveryCouponMaxLimit = 20;
    private final static String MarketRouteKey = "tuan_automatemarket";
    @Autowired
    private OrderItemRepository orderItemRepository;
    @Autowired
    private OrderExtendRepository orderExtendRepository;
    @Autowired
    private OrderGoodsInfoRepository orderGoodsInfoRepository;
    @Autowired
    private GlobalConfigRepository globalConfigRepository;
    @Autowired
    private RedissonClient redissonClient;
    @Autowired
    private TaskCenter taskCenter;
    @Autowired
    private Coupon2Service coupon2Service;
    @Autowired
    private Coupon2ApiClient coupon2ApiClient;
    @Autowired
    private TuanService tuanService;
    @Autowired
    private OrderRepository orderRepository;
    @Autowired
    private GroupFoundRepository groupFoundRepository;
    @Autowired
    private OrderTransService orderTransService;
    @Autowired
    private GroupItemRepository groupItemRepository;
    @Autowired
    private TuanRepository tuanRepository;
    @Autowired
    private BatchDeliveryCouponRecordRepository batchDeliveryCouponRecordRep;
    @Autowired
    private TuanShareDetailRepository tuanShareDetailRepository;
    @Autowired
    private GoodsInfoRepository goodsInfoRepository;

    public boolean onDeliveryCouponTask(TaskRunInfo message) {
        int code;
        if (message.getRetryCount() >= 1) {
            code = CodeEnum.SUCCESS.getCode();
        } else {
            code = deliveryCoupon(message.getInfoId());
            //ts.Stop();
            //_log.Info($"发券成功用时:{ts.ElapsedMilliseconds}ms");
        }
        return code == CodeEnum.SUCCESS.getCode();
    }

    public boolean onDeleteCouponTask(TaskRunInfo message) {
        if (message.isExpire())
            return true;
        String orderItemId = message.getInfoId();
        OrderItem orderItem = orderItemRepository.getOrderItem(orderItemId);
        if (orderItem == null || orderItem.getOrderStatus() != OrderStatus.DeliveryFailed.getCode())
            return true;
        String resourceId = "delcoupon_" + orderItemId;
        int expire = 500;
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(expire, TimeUnit.MILLISECONDS)) {
                return false;
            }
            try {
                return coupon2Service.freezeCouponV2(true, orderItem.getMallId(), orderItem.getUserId(), orderItemId, 1, "system", true);
            } catch (Exception e) {
                return false;
            }
        } catch (Exception e) {
            logger.error("", e);
            return false;
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    public boolean onRollbackStockTask(TaskRunInfo message) {
        if (message.isExpire())
            return true;
        String orderId = message.getInfoId();
        Object expStausItem = message.getContext().get("expStatus");
        if (expStausItem != null) {
            int status = Integer.parseInt(expStausItem.toString());
            Order order = getOrder(orderId);
            if (status == OrderStatus.Init.getCode()) {
                if (order != null)//订单创建成功，无需回滚
                    return true;
            } else {
                if (order == null || order.getOrderStatus() != status)//订单状态错误，无需回滚
                    return true;
            }
        }
        int stock = Integer.parseInt(message.getContext().get("stock").toString());
        long tuanId = Long.parseLong(message.getContext().get("tuanId").toString());
        ResponseModel<Integer> res = tuanService.rollbackStock(tuanId, stock, orderId);
        return res.getCode() == CodeEnum.SUCCESS.getCode();
    }

    public boolean onRollbackUserBuyCountTask(TaskRunInfo message) {
        if (message.isExpire())
            return true;
        String orderId = message.getInfoId();
        Object expStausItem = message.getContext().get("expStatus");
        if (expStausItem != null) {
            int status = Integer.parseInt(expStausItem.toString());
            Order order = getOrder(orderId);
            if (status == OrderStatus.Init.getCode()) {
                if (order != null)//订单创建成功，无需回滚
                    return true;
            } else {
                if (order == null || order.getOrderStatus() != status)//订单状态错误，无需回滚
                    return true;
            }
        }
        int count = Integer.parseInt(message.getContext().get("count").toString());
        long tuanId = Long.parseLong(message.getContext().get("tuanId").toString());
        long userId = Long.parseLong(message.getContext().get("userId").toString());
        ResponseModel<Integer> res = tuanService.rollbackUserBuyLimit(tuanId, userId, count, orderId);
        return res.getCode() == CodeEnum.SUCCESS.getCode();
    }

    public boolean onExpireOrderTask(TaskRunInfo message) {
        Order order = orderRepository.getOrder(message.getInfoId());
        if (order == null || order.getOrderStatus() != OrderStatus.Created.getCode())
            return true;
        int result = expireOrder(order, "支付超时", OrderStatus.Expire);
        return result == CodeEnum.SUCCESS.getCode();
    }

    /**
     * 添加自动化营销到消息队列
     * @param message 任务运行信息
     * @return 处理结果
     */
    public boolean onAutomatemarketTask(TaskRunInfo message) {
        if (message.isExpire()) {
            return true;
        }
        String orderId = message.getInfoId();
        Order order = getOrder(orderId);
        if (order == null)
            return true;

        Hashtable<String, Object> context = new Hashtable<>();
        context.put("MallID", order.getMallId());
        context.put("UserId", order.getUserId());
        context.put("TuanType", getTuanTypeString(order.getTuanType()));
        context.put("TuanName", order.getTuanName());
        context.put("PayTime", order.getPayTime());
        context.put("BuyCount", order.getBuyCount());
        context.put("TotalPrice", order.getTotalPrice().toString());
        context.put("PayCash", order.getPayCash().toString());
        context.put("ScorePrice", order.getScorePrice().toString());
        context.put("UsedScore", order.getUsedScore());
        context.put("TuanId", order.getTuanId());
        context.put("ActivityId", order.getActivityId());
        context.put("OrderNo", order.getId());

        // 支付渠道
        int channel;
        try {
            channel = order.getPayChannel();
        } catch (Exception e) {
            channel = 0;
        }
        context.put("Channel", channel);

        // 白得业务去掉，默认取值
        List<ActivityBusinessInfo> businessInfoList = new ArrayList<>();
        context.put("BusinessOrderList", JsonUtil.obj2String(businessInfoList));
        int type = 0;
        context.put("Type", type);

        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setContext(context);
        taskInfo.setId(message.getInfoId());
        taskInfo.setKey(message.getKey());
        taskInfo.setIsUseExchange(true);
        taskInfo.setRouteKey(MarketRouteKey);

        // 插入队列
        taskCenter.sendAutomateMarketTaskToQueue(taskInfo);
        return true;
    }

    public boolean onOfferedGroupTask(TaskRunInfo message) {
        int code = doOfferedGroup(message.getInfoId());
        return code == CodeEnum.SUCCESS.getCode();
    }

    /**
     * 回滚参团人数
     * @param message 任务运行信息
     * @return 处理结果
     */
    public boolean onRollbackOfferedNumberTask(TaskRunInfo message) {
        if (message.isExpire())
            return true;
        String orderId = message.getInfoId();
        Object expStausItem = message.getContext().get("expStatus");
        if (expStausItem != null) {
            int status = Integer.parseInt(expStausItem.toString());
            if (status == OrderStatus.Init.getCode()) {
                return true;
            }
        }
        Long groupId = Long.parseLong(message.getContext().get("groupId").toString());
        ResponseModel<Void> res = tuanService.rollbackOfferedNumber(groupId, orderId);
        return res.getCode() == CodeEnum.SUCCESS.getCode();
    }

    /**
     * 关闭任务(拼团有效期已过，抵扣积分失败，支付失败，其余情况走正常过期关闭任务)
     * @param message 任务运行信息
     * @return 处理结果
     */
    public boolean onClosedOrderAtOnceTask(TaskRunInfo message) {
        String reason = message.getContext().get("ColsedReason").toString();
        Object orderClosedStaus = message.getContext().get("ClosedStatus");

        int status = Integer.parseInt(orderClosedStaus.toString());
        Order order = orderRepository.getOrder(message.getInfoId());

        if (order == null)
            return true;
        List<Integer> allowOrderStatus = Arrays.asList(OrderStatus.Created.getCode(), OrderStatus.Paying.getCode());
        if (status == OrderStatus.GroupExpire.getCode() && !allowOrderStatus.contains(order.getOrderStatus())) {
            return true;
        }
        if ((status == OrderStatus.ScoreDeductFailed.getCode()) && order.getOrderStatus() != OrderStatus.Paying.getCode()) {
            return true;
        }
        int result = expireOrder(order, reason, CommonEnum.getEnum(status, OrderStatus.class));
        return result == CodeEnum.SUCCESS.getCode();
    }

    /**
     * 参团失败任务
     * @param message 任务运行信息
     * @return 处理结果
     */
    public boolean onOfferedGroupFailTask(TaskRunInfo message) {
        if (message.isExpire())
            return true;
        String orderId = message.getInfoId();
        Long groupId = Long.parseLong(message.getContext().get("groupId").toString());
        Long tuanId = Long.parseLong(message.getContext().get("tuanId").toString());
        Long mallId = Long.parseLong(message.getContext().get("mallId").toString());
        LocalDateTime offeredFailedTime = LocalDateTime.parse(message.getContext().get("offeredFailedTime").toString());

        GroupItem groupItemInfo = groupItemRepository.getGroupItem(mallId, tuanId, groupId, orderId);
        if (groupItemInfo == null || groupItemInfo.getOfferedStatus() == OfferedGroupStatus.OfferedFailed.getCode() || groupItemInfo.getOfferedStatus() == OfferedGroupStatus.OfferedSuccess.getCode()) {
            return true;
        }

        GroupItem updateGroupItem = new GroupItem();
        updateGroupItem.setId(groupItemInfo.getId());
        updateGroupItem.setGroupId(groupItemInfo.getGroupId());
        updateGroupItem.setOfferedStatus(OfferedGroupStatus.OfferedFailed.getCode());
        updateGroupItem.setOfferedFailedTime(offeredFailedTime);
        updateGroupItem.setMallId(groupItemInfo.getMallId());
        updateGroupItem.setTuanId(groupItemInfo.getTuanId());

        ResponseModel<Void> res = tuanService.disposeOfferedGroupFailedResult(updateGroupItem);
        return res.getCode() == CodeEnum.SUCCESS.getCode();
    }

    /**
     * 回滚营销活动用户购买数
     * @param message 任务运行信息
     * @return 处理结果
     */
    public boolean onRollbackActivityBuyCountTask(TaskRunInfo message) {
        if (message.isExpire())
            return true;
        String orderId = message.getInfoId();
        Object expStausItem = message.getContext().get("expStatus");
        if (expStausItem != null) {
            int status = Integer.parseInt(expStausItem.toString());
            Order order = getOrder(orderId);
            if (status == OrderStatus.Init.getCode()) {
                if (order != null) // 订单创建成功，无需回滚
                    return true;
            } else {
                if (order == null || !Objects.equals(order.getOrderStatus(), status)) // 订单状态错误，无需回滚
                    return true;
            }
        }
        Integer count = Integer.parseInt(message.getContext().get("count").toString());
        Long tuanId = Long.parseLong(message.getContext().get("tuanId").toString());
        Long userId = Long.parseLong(message.getContext().get("userId").toString());
        Long activityId = Long.parseLong(message.getContext().get("ActivityId").toString());
        ResponseModel<Void> res = tuanService.rollbackActivityUserBuyCount(tuanId, userId, count, orderId, activityId);
        return res.getCode() == CodeEnum.SUCCESS.getCode();
    }

    /**
     * 批次发放卡券任务
     * @param message 任务运行信息
     * @return 处理结果
     */
    public boolean onBatchDeliveryCouponTask(TaskRunInfo message) {
        int code;

        if (message.isExpire()) {
            code = batchDeliveryCouponFailed(message.getInfoId());
        } else {
            code = batchDeliveryCoupon(message);
        }
        return code == CodeEnum.SUCCESS.getCode();
    }

    /**
     * 订单项卡券发放状态查询任务
     * @param message 任务运行信息
     * @return 处理结果
     */
    public boolean onCouponDeliveryStatusTask(TaskRunInfo message) {
        // 查询订单项
        OrderItem orderItem = orderItemRepository.getOrderItem(message.getInfoId());
        if (orderItem == null) {
            return false;
        }
        if (orderItem.getOrderStatus() == OrderStatus.Deliveried.getCode() || orderItem.getOrderStatus() == OrderStatus.DeliveryFailed.getCode()) {
            return true;
        }
        List<String> itemIds = new ArrayList<>();
        itemIds.add(orderItem.getId());
        List<OrderGoodsInfo> goodsInfoList = orderGoodsInfoRepository.getGoodsInfosByOrderItemIds(itemIds);

        List<BatchDeliveryCouponRecord> batchSendResult = batchDeliveryCouponRecordRep.getListByOrderItemId(orderItem.getId());

        List<BatchDeliveryCouponRecord> deliveringSendRecords = batchSendResult.stream()
                .filter(p -> p.getStatus() == DeliveryCouponResultStatus.Delivering.getCode())
                .toList();
        // 存在发券中的批次，直接返回false
        if (!deliveringSendRecords.isEmpty()) {
            return false;
        }

        // 处理分账相关业务
        try {
            OrderExtend orderExtend = orderExtendRepository.getByIdPrimary(orderItem.getOrderId());
            // 订单支付分账
            if (orderExtend != null && orderExtend.getEnableShareProfit()) {
                // 获取团购订单
                Order tuanOrder = orderRepository.getOrder(orderItem.getOrderId());
                // 合单支付，团购暂时只接有商圈收付通，一种分账的支付渠道
                // 需要所有渠道都支持分账，2025-07-14，这里有个问题，如果是只用微信小程序支付，但不支持分账的话，应该把分账功能关闭
                if (tuanOrder != null) {
                    // 获取团购商品信息
                    List<GoodsInfo> tuanGoodsInfoList = goodsInfoRepository.getGoodsInfo(tuanOrder.getTuanId());
                    // 获取券信息
                    List<GetCouponListByBusinessIDsOut> resCoupon = coupon2Service.getCouponList(tuanOrder.getMallId(), tuanOrder.getUserId(), orderItem.getId());
                    // 支付中心抽佣支付账号Id
                    long mallCommissionMchId = 0L;

                    // 获取团购全局配置
                    GlobalConfig globalConfig = globalConfigRepository.getGlobalConfig(tuanOrder.getMallId());
                    if (globalConfig != null && globalConfig.getSharingConfig() != null) {
                        // 设置抽佣账号
                        mallCommissionMchId = globalConfig.getSharingConfig().getMallCommissionMchId();
                    }
                    TuanShareDetail shareDetail = null;
                    for (OrderGoodsInfo orderGoodsInfo : goodsInfoList) {
                        if (orderGoodsInfo.getCouponPutId() <= 0) {
                            continue;
                        }
                        var tuanGoodsInfo = tuanGoodsInfoList.stream()
                                .filter(p -> p.getCouponPutId() == (orderGoodsInfo.getCouponPutId()))
                                .findFirst()
                                .orElse(new GoodsInfo());

                        shareDetail = new TuanShareDetail();
                        shareDetail.setId(orderItem.getId() + orderGoodsInfo.getId());
                        shareDetail.setMallId(tuanOrder.getMallId());
                        shareDetail.setTuanId(tuanOrder.getTuanId());
                        shareDetail.setTuanOrderId(orderItem.getOrderId());
                        shareDetail.setTuanOrderItemId(orderItem.getId());
                        shareDetail.setPayOrderId(orderExtend.getPayOrderId() != null ? orderExtend.getPayOrderId() : "");
                        shareDetail.setOrderName(tuanOrder.getTuanName());
                        shareDetail.setCouponPutId(tuanGoodsInfo.getCouponPutId());
                        shareDetail.setCouponId(orderGoodsInfo.getCouponId());
                        shareDetail.setCouponName(tuanGoodsInfo.getName());
                        shareDetail.setTransactionId(tuanOrder.getPayNumber() != null ? tuanOrder.getPayNumber() : "");
                        shareDetail.setCvrId(tuanGoodsInfo.getCvrId());
                        shareDetail.setGoodInfoId(tuanGoodsInfo.getId());
                        shareDetail.setChannel(tuanOrder.getPayChannel());
                        shareDetail.setOrderGoodInfoId(orderGoodsInfo.getId());
                        shareDetail.setCouponAmount(tuanGoodsInfo.getCouponAmount());
                        shareDetail.setMallCommissionRate(tuanGoodsInfo.getMallCommissionRate());
                        shareDetail.setMallCommissionMchId(mallCommissionMchId);
                        shareDetail.setShareStatus(TuanShareStatus.Waiting.getCode());
                        shareDetail.setUpdateTime(LocalDateTime.now());
                        shareDetail.setCreateTime(LocalDateTime.now());
                        shareDetail.setPayTime(tuanOrder.getPayTime());
                        shareDetail.setOrderTime(tuanOrder.getCreateTime());
                        shareDetail.setUserId(tuanOrder.getUserId());
                        shareDetail.setNickName(tuanOrder.getNickName() != null ? tuanOrder.getNickName() : tuanOrder.getUserName());
                        shareDetail.setUserMobile(tuanOrder.getUserMobile());
                        shareDetail.setMallCommissionAmount(0L);
                        shareDetail.setShareAmount(0L);
                        shareDetail.setCouponStatus(TuanCouponUseStatus.Normal.getCode());

                        if (resCoupon != null) {
                            var coupon = resCoupon.stream()
                                    .filter(x -> x.getCouponId() == (orderGoodsInfo.getCouponId()))
                                    .findFirst()
                                    .orElse(null);
                            shareDetail.setCouponRuleNo(coupon != null ? coupon.getCouponRuleNo() : null);
                        }

                        if (tuanGoodsInfo.getMallCommissionRate().compareTo(BigDecimal.ZERO) > 0) {
                            // 计算抽佣金额，以分为单位
                            double mallCommissionCent = Math.floor((tuanGoodsInfo.getCouponAmount() * tuanGoodsInfo.getMallCommissionRate().doubleValue()) / 100);
                            shareDetail.setMallCommissionAmount((long) mallCommissionCent);
                        }
                        // 计算分账金额
                        shareDetail.setShareAmount(tuanGoodsInfo.getCouponAmount() - shareDetail.getMallCommissionAmount());

                        // 插入记录
                        tuanShareDetailRepository.insert(shareDetail);
                    }
                }
            }
        } catch (Exception ex) {
            logger.error("订单号{}券生成券分账明细执行异常:{}", orderItem.getId(), ex);
        }

        List<OrderGoodsInfo> toDeliveryGoodsList = goodsInfoList.stream()
                .filter(g -> g.getOrderItemId().equals(orderItem.getId()) && g.getCouponId() == 0)
                .toList();
        // 发券失败
        if (!toDeliveryGoodsList.isEmpty()) {
            if (goodsInfoList.size() == toDeliveryGoodsList.size()) {
                // 记录发券结果
                List<BatchDeliveryCouponRecord> deliveryFailedResult = batchSendResult.stream()
                        .filter(p -> p.getStatus() == DeliveryCouponResultStatus.Fail.getCode())
                        .toList();
                if (deliveryFailedResult.size() == batchSendResult.size()) {
                    orderItem.setOrderStatus(OrderStatus.DeliveryFailed.getCode());
                    // 发券失败
                    try {
                        VersionUtil.updateVersion(orderItem);
                        return orderItemRepository.updateById(orderItem);
                    } catch (Exception ex) {
                        logger.error("订单号{}券发放状态任务执行异常:{}", orderItem.getId(), ex);
                        return false;
                    }
                }
            } else {
                // 记录发券结果
                List<BatchDeliveryCouponRecord> deliveryFailedResult = batchSendResult.stream()
                        .filter(p -> p.getStatus() == DeliveryCouponResultStatus.Partial.getCode())
                        .toList();
                if (!deliveryFailedResult.isEmpty()) {
                    // 部分发券
                    orderItem.setOrderStatus(OrderStatus.Partial.getCode());
                    try {
                        VersionUtil.updateVersion(orderItem);
                        return orderItemRepository.updateById(orderItem);
                    } catch (Exception ex) {
                        logger.error("订单号{}券发放状态任务执行异常:{}", orderItem.getId(), ex);
                        return false;
                    }
                }
            }
        } else {
            // 发券成功
            try {
                orderItem.setOrderStatus(OrderStatus.Deliveried.getCode());
                VersionUtil.updateVersion(orderItem);
                return orderItemRepository.updateById(orderItem);
            } catch (Exception ex) {
                logger.error("订单号{}券发放状态任务执行异常:{}", orderItem.getId(), ex);
                return false;
            }
        }
        return false;
    }

    public boolean onRollbackCyclicUserBuyCountTask(TaskRunInfo message) {
        if (message.isExpire()) {
            return true;
        }
        String orderId = message.getInfoId();

        var order = getOrder(orderId);

        var expStausItem = message.getContext().get("expStatus");
        if (expStausItem != null) {
            int status = Integer.parseInt(expStausItem.toString());
            if (status == OrderStatus.Init.getCode()) {
                if (order != null) { // 订单创建成功，无需回滚
                    return true;
                }
            } else {
                if (order == null || order.getOrderStatus() != status) { // 订单状态错误，无需回滚
                    return true;
                }
            }
        }

        LocalDateTime createTime = order.getCreateTime();
        int count = Integer.parseInt(message.getContext().get("count").toString());
        long tuanId = Long.parseLong(message.getContext().get("tuanId").toString());
        long userId = Long.parseLong(message.getContext().get("userId").toString());

        var buyLimitTypeStr = message.getContext().get("buyLimitType");
        BuyLimitType buyLimitType = BuyLimitType.valueOf(buyLimitTypeStr.toString());
        var res = tuanService.rollbackTuanCyclicUserBuyLimit(tuanId, userId, count, orderId, buyLimitType, createTime);
        return res.getCode() == CodeEnum.SUCCESS.getCode();
    }











    /**
     * 发券过期
     * @param orderItemId 订单项ID
     * @return API响应码
     */
    public int batchDeliveryCouponFailed(String orderItemId) {
        String resourceId = getDeliveryResourceId(orderItemId);
        int expire = 100;
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(expire, TimeUnit.MILLISECONDS)) {
                return CodeEnum.ResourceBusy.getCode();
            }
            List<OrderItem> deliverFailedItems = new ArrayList<>();
            // 查询订单项
            OrderItem orderItem = orderItemRepository.getOrderItem(orderItemId);
            if (orderItem == null) {
                return CodeEnum.OrderItemNotFound.getCode();
            }
            if (orderItem.getOrderStatus() != OrderStatus.Payed.getCode()) {
                return CodeEnum.SUCCESS.getCode();
            }
            orderItem.setOrderStatus(OrderStatus.DeliveryFailed.getCode());
            deliverFailedItems.add(orderItem);
            boolean updateSuccess = false;
            try {
                VersionUtil.updateVersion(deliverFailedItems);
                updateSuccess = orderItemRepository.updateBatchById(deliverFailedItems);
            } catch (Exception ex) {
                logger.error("团购批量发券失败异常, orderItemId:{}, {}", orderItemId, ex);
                return CodeEnum.FAIL.getCode();
            }
            if (!updateSuccess)
                return CodeEnum.FAIL.getCode();
            return CodeEnum.SUCCESS.getCode();
        } catch (Exception e) {
            logger.error("", e);
            return CodeEnum.FAIL.getCode();
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 为订单发券
     * @param message 任务运行信息
     * @return API响应码
     */
    public int batchDeliveryCoupon(TaskRunInfo message) {
        // 查询订单项
        OrderItem orderItem = orderItemRepository.getOrderItem(message.getInfoId());
        if (orderItem == null) {
            return CodeEnum.OrderItemNotFound.getCode();
        }
        // 获取订单商品
        String orderGoodsListStr = message.getContext().get("OrderGoodsList").toString();
        String couponBatchIdStr = message.getContext().get("CouponBatchId").toString();
        // 批次Id
        Integer couponBatchId;
        if (StringUtils.isEmpty(orderGoodsListStr) || !NumberUtils.isCreatable(couponBatchIdStr)) {
            return CodeEnum.SUCCESS.getCode();
        }
        couponBatchId = Integer.parseInt(couponBatchIdStr);
        List<Long> orderGoodsIds = JsonUtil.string2Obj(orderGoodsListStr, new TypeReference<>() {
        });
        if (orderGoodsIds == null || orderGoodsIds.isEmpty()) {
            return CodeEnum.NoGoodsInfos.getCode();
        }
        // 获取订单项下该批次订单商品信息
        List<OrderGoodsInfo> goodsInfoList = orderGoodsInfoRepository.getGoodsInfosByIds(orderGoodsIds);
        if (goodsInfoList == null || goodsInfoList.isEmpty()) {
            return CodeEnum.NoGoodsInfos.getCode();
        }
        // 获取该批次待发券商品列表
        List<OrderGoodsInfo> toDeliveryGoodsList = goodsInfoList.stream()
                .filter(g -> g.getOrderItemId().equals(orderItem.getId()))
                .collect(Collectors.toList());
        // 券已全部发放完毕，直接返回true
        if (toDeliveryGoodsList.isEmpty()) {
            return CodeEnum.SUCCESS.getCode();
        }
        // 获取锁
        String resourceId = getDeliveryResourceId(message.getInfoId());
        int expire = goodsInfoList.size() * 100; // 锁过期时间
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(expire, TimeUnit.MILLISECONDS)) {
                return CodeEnum.ResourceBusy.getCode();
            }

            boolean success = batchDeliveryAndUpdate(orderItem, toDeliveryGoodsList, couponBatchId, null);
            if (success) {
                // 添加订单项卡券状态查询任务
                TaskInfo couponDeliveryTask = new TaskInfo();
                couponDeliveryTask.setKey(TaskConstant.CouponDeliveryStatusTaskKey);
                couponDeliveryTask.setId(orderItem.getId());
                couponDeliveryTask.setIsNeedGuid(true);
                taskCenter.createTask(couponDeliveryTask);

                // 添加订单发券状态查询任务
                TaskInfo orderSendCouponTask = new TaskInfo();
                orderSendCouponTask.setKey(TaskConstant.OrderSendCouponStatusTaskKey);
                orderSendCouponTask.setId(orderItem.getOrderId());
                orderSendCouponTask.setIsNeedGuid(true);
                taskCenter.createTask(orderSendCouponTask);

                return CodeEnum.SUCCESS.getCode();
            }
            return CodeEnum.FAIL.getCode();
        } catch (Exception e) {
            logger.error("", e);
            return CodeEnum.FAIL.getCode();
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 批次发券
     * @param orderItem 订单项
     * @param goodsInfoList 商品信息列表
     * @param batchId 批次ID
     * @param couponInfos 券信息列表
     * @return 是否成功
     */
    boolean batchDeliveryAndUpdate(OrderItem orderItem, List<OrderGoodsInfo> goodsInfoList, Integer batchId, List<SendCouponModel> couponInfos) {
        // 是否需要重试发券
        boolean isNeedReDelivery = false;

        boolean updateSuccess = false;

        boolean isDeliverySuccess = false;

        boolean goodsNotNull = false;
        List<OrderGoodsInfo> deliveried = null;

        // 券批次发放记录
        BatchDeliveryCouponRecord deliveryCouponRecord = new BatchDeliveryCouponRecord();
        deliveryCouponRecord.setId(orderItem.getId() + "_" + batchId);
        deliveryCouponRecord.setBatchId(batchId);
        deliveryCouponRecord.setOrderID(orderItem.getOrderId());
        deliveryCouponRecord.setOrderItemID(orderItem.getId());
        deliveryCouponRecord.setCreateTime(LocalDateTime.now());
        deliveryCouponRecord.setMallId(orderItem.getMallId());
        deliveryCouponRecord.setErrorRecords(new ArrayList<>());

        if (goodsInfoList == null || goodsInfoList.isEmpty()) {
            isDeliverySuccess = true;
        } else {
            DeliveryCouponResultDto res = doBatchDeliveryV2(orderItem, goodsInfoList, batchId, couponInfos);

            // 是否需要重试发券------------------有发券中的状态
            isNeedReDelivery = res.getIsNeedReDelivery();

            if (res.getDeliveryedCoupons() != null && !res.getDeliveryedCoupons().isEmpty()) {
                for (var couponInfo : res.getDeliveryedCoupons()) {
                    // 更新卡券Id
                    for (OrderGoodsInfo deliveriedGoodsInfo : goodsInfoList.stream()
                            .filter(g -> g.getCouponPutId() == (couponInfo.getCouponPutId()))
                            .toList()) {
                        deliveriedGoodsInfo.setCouponId(couponInfo.getCouponId());
                        if (deliveried == null)
                            deliveried = new ArrayList<>();
                        deliveried.add(deliveriedGoodsInfo);
                    }
                }

                goodsNotNull = deliveried != null && !deliveried.isEmpty();
                // 没有报错，并且不需要,并且发券成功数量和商品数一致，代表发券成功
                if (res.getHasFailed() == false && goodsNotNull && deliveried.size() == goodsInfoList.size() && !isNeedReDelivery) {
                    isDeliverySuccess = true;
                }
            }
            // 错误
            if (res.getErrorRecords() != null && !res.getErrorRecords().isEmpty()) {
                deliveryCouponRecord.getErrorRecords().addAll(DeliveryErrorRecordMapping.INSTANCE.toPojo(res.getErrorRecords()));
            }
        }
        // 包含发券成功
        if (goodsNotNull) {
            // 中间状态
            // 需要重试：发券中-----------部分发券成功，部分发券失败，以及部分发券中
            if (isNeedReDelivery) {
                orderItem.setOrderStatus(OrderStatus.Delivering.getCode());
                updateSuccess = orderTransService.updateOrderDelivery(orderItem, null, deliveried);

                deliveryCouponRecord.setStatus(DeliveryCouponResultStatus.Delivering.getCode());

                // 更新
                batchDeliveryCouponRecordRep.saveOrUpdate(deliveryCouponRecord);

                return false;
            } else {
                // 最终状态---发券全成功或者只有成功和发券失败两种最终状态

                updateSuccess = orderTransService.updateOrderDelivery(null, null, deliveried);

                // 最终状态---发券成功
                // 发券成功，更新成功，则直接返回true
                if (isDeliverySuccess) {
                    deliveryCouponRecord.setStatus(DeliveryCouponResultStatus.Success.getCode());
                } else {
                    // 全是最终状态--部分成功以及包含发券失败
                    deliveryCouponRecord.setStatus(DeliveryCouponResultStatus.Partial.getCode());
                }
                // 更新
                batchDeliveryCouponRecordRep.saveOrUpdate(deliveryCouponRecord);
                return updateSuccess;
            }
        }
        // 最终状态---发券失败,直接返回true
        // 有报错并且不需要重试
        if (!isDeliverySuccess && !isNeedReDelivery) {
            deliveryCouponRecord.setStatus(DeliveryCouponResultStatus.Fail.getCode());
            // 更新
            batchDeliveryCouponRecordRep.saveOrUpdate(deliveryCouponRecord);
            return true;
        }

        // 中间状态
        // 发券中 ,返回false
        if (isNeedReDelivery) {
            // 更新
            deliveryCouponRecord.setStatus(DeliveryCouponResultStatus.Delivering.getCode());
            batchDeliveryCouponRecordRep.saveOrUpdate(deliveryCouponRecord);

            // 更新订单项状态
            orderItem.setOrderStatus(OrderStatus.Delivering.getCode());
            VersionUtil.updateVersion(orderItem);
            updateSuccess = orderItemRepository.updateById(orderItem);
            return false;
        }
        return false;
    }

    /**
     * 批次发放券
     * @param orderItem 订单项
     * @param goodsInfoList 商品信息列表
     * @param batchId 批次Id
     * @param couponInfos 券信息列表
     * @return 发券结果
     */
    private DeliveryCouponResultDto doBatchDeliveryV2(OrderItem orderItem, List<OrderGoodsInfo> goodsInfoList, Integer batchId, List<SendCouponModel> couponInfos) {
        //Thread.Sleep(TimeSpan.FromSeconds(10));
        //多张领券

        DeliveryCouponResultDto result = new DeliveryCouponResultDto();
        result.setHasFailed(false);
        result.setIsNeedReDelivery(false);
        result.setDeliveryedCoupons(new ArrayList<>());
        result.setErrorRecords(new ArrayList<>());

        SendCouponParam request = new SendCouponParam();
        request.setIsAllSuccess(false);
        request.setMallID(orderItem.getMallId());
        request.setChangeChannel(CouponChangeChannelV2.Groupbuy.getCode());
        request.setChangePlatform(TypeConvert.toChangePlatformV2(orderItem.getDataSource()).getCode());
        // 默认为已领取，couponInfos！=null表示是重发券，重发时状态设置为未领取
        request.setReceiveState(couponInfos == null ? ReceiveState.Receive.getCode() : ReceiveState.NotReceive.getCode());
        request.setUserList(new ArrayList<>());

        for (OrderGoodsInfo goodsInfo : goodsInfoList) {
            String traceId = orderItem.getId() + goodsInfo.getId();
            if (request.getUserList().stream().noneMatch(a -> a.getTraceID().equals(traceId))) {
                SendCouponUserInfo userInfo = new SendCouponUserInfo();
                userInfo.setBussinessID(orderItem.getId());
                userInfo.setNickName(orderItem.getNickName());
                userInfo.setUserName(orderItem.getUserName());
                userInfo.setMobile(orderItem.getUserMobile());
                userInfo.setUserID(orderItem.getUserId());
                userInfo.setTraceID(traceId);
                userInfo.setPICMID(goodsInfo.getCouponPutId());
                request.getUserList().add(userInfo);
            }
        }

        try {
            ResponseModel<List<SendCouponModel>> response = coupon2ApiClient.sendCoupon(request);
            if (response == null || response.getData() == null || response.getData().isEmpty()) {
                result.setHasFailed(true);
                result.setIsNeedReDelivery(true);
                return result;
            }

            List<SendCouponModel> getResponseList = response.getData();
            if (getResponseList != null && !getResponseList.isEmpty()) {
                for (SendCouponModel getResponse : getResponseList) {
                    if (getResponse != null) {
                        if (getResponse.getSendResult() == SendResultStatus.Sending.getCode()) {
                            result.setIsNeedReDelivery(true);
                            DeliveryErrorRecordDto errorRecord = new DeliveryErrorRecordDto();
                            errorRecord.setBussinessID(getResponse.getBussinessID());
                            errorRecord.setPICMID(getResponse.getPICMID());
                            errorRecord.setErrorMsg(getResponse.getCodeMsg());
                            errorRecord.setErrorCode(getResponse.getCode());
                            errorRecord.setSendResult(DeliveryCouponResultStatus.Delivering.getCode());
                            result.getErrorRecords().add(errorRecord);
                            continue;
                        } else if (getResponse.getSendResult() == SendResultStatus.Failure.getCode()) {
                            result.setHasFailed(true);
                            DeliveryErrorRecordDto errorRecord = new DeliveryErrorRecordDto();
                            errorRecord.setBussinessID(getResponse.getBussinessID());
                            errorRecord.setPICMID(getResponse.getPICMID());
                            errorRecord.setErrorMsg(getResponse.getCodeMsg());
                            errorRecord.setErrorCode(getResponse.getCode());
                            errorRecord.setSendResult(DeliveryCouponResultStatus.Fail.getCode());
                            result.getErrorRecords().add(errorRecord);
                            continue;
                        } else if (getResponse.getSendResult() == SendResultStatus.Success.getCode()) {
                            DeliveryCouponInfo couponInfo = new DeliveryCouponInfo();
                            couponInfo.setCouponPutId(getResponse.getPICMID());
                            couponInfo.setCouponId(getResponse.getCVIID());
                            result.getDeliveryedCoupons().add(couponInfo);
                        }
                        if (couponInfos != null) {
                            couponInfos.add(getResponse);
                        }
                    }
                }
                if (goodsInfoList.size() > getResponseList.size() && result.getIsNeedReDelivery() == false) {
                    result.setIsNeedReDelivery(true);
                }
            }
            return result;
        } catch (Exception ex) {
            logger.error("", ex);
            throw ex;
        }
    }

    /**
     * 成功参团任务
     * @param orderId 订单ID
     * @return API响应码
     */
    public int doOfferedGroup(String orderId) {
        if (StringUtils.isEmpty(orderId))
            return CodeEnum.OrderIdEmpty.getCode();

        Order order = orderRepository.getOrder(orderId);
        if (order == null) {
            return CodeEnum.OrderNotFound.getCode();
        }
        Integer[] paySucceedStatus = { OrderStatus.Payed.getCode(), OrderStatus.WaitDelivery.getCode(), OrderStatus.Deliveried.getCode() };
        if (!Arrays.asList(paySucceedStatus).contains(order.getOrderStatus())) {
            return CodeEnum.OrderNotPayed.getCode();
        }
        GroupFound groupFoundInfo = groupFoundRepository.getGroupFound(order.getMallId(), order.getTuanId(), order.getGroupId());

        // 获取正在参团和参团成功的记录
        List<Integer> statusList = new ArrayList<>();
        statusList.add(OfferedGroupStatus.Offering.getCode());
        statusList.add(OfferedGroupStatus.OfferedSuccess.getCode());

        List<GroupItem> groupItemList = groupItemRepository.getGroupItemList(order.getMallId(), order.getTuanId(), order.getGroupId(), statusList);

        // 获取正在参团记录
        List<GroupItem> offferingGroupItemList = groupItemList.stream()
                .filter(x -> x.getOfferedStatus() == OfferedGroupStatus.Offering.getCode()).toList();
        GroupItem groupItemInfo = offferingGroupItemList.stream()
                .filter(it -> it.getUserId().equals(order.getUserId()))
                .findFirst()
                .orElse(null);
        if (groupFoundInfo == null) {
            return CodeEnum.GroupIsNotExist.getCode();
        }
        if (groupItemInfo == null) {
            return CodeEnum.GroupItemIsNotExist.getCode();
        }

        String resourceId = String.format("offeredGroup_%s", order.getId());
        int lockExpire = 1000;
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                return CodeEnum.ResourceBusy.getCode();
            }
            // 判断是拼主，并且处于待开团
            if (order.getUserId() == groupFoundInfo.getUserId()) {
                if (groupFoundInfo.getGroupStatus() == GroupStatus.WaitOpen.getCode()) {
                    TuanOffer tuan = tuanRepository.getTuan(order.getMallId(), order.getTuanId());

                    if (tuan == null) {
                        return CodeEnum.TuanNotFound.getCode();
                    }
                    // 拼团有效期
                    LocalDateTime expireTime = order.getPayTime().plusMinutes(tuan.getGroupExpire());

                    // 更改拼单开团信息
                    GroupFound updateGroupFound = new GroupFound();
                    updateGroupFound.setId(groupFoundInfo.getId());
                    updateGroupFound.setMallId(groupFoundInfo.getMallId());
                    updateGroupFound.setTuanId(groupFoundInfo.getTuanId());
                    updateGroupFound.setGroupStatus(GroupStatus.Spelling.getCode());
                    updateGroupFound.setOpenGroupTime(order.getPayTime());
                    updateGroupFound.setExpireTime(expireTime);
                    tuanService.updateOpenGroupInfo(updateGroupFound);

                    // 更改拼团记录的参团信息
                    GroupItem updateGroupItem = new GroupItem();
                    updateGroupItem.setId(groupItemInfo.getId());
                    updateGroupItem.setMallId(groupItemInfo.getMallId());
                    updateGroupItem.setTuanId(groupItemInfo.getTuanId());
                    updateGroupItem.setGroupId(groupItemInfo.getGroupId());
                    updateGroupItem.setUserId(groupItemInfo.getUserId());
                    updateGroupItem.setOfferedStatus(OfferedGroupStatus.OfferedSuccess.getCode());
                    updateGroupItem.setOffertdSuccessTime(order.getPayTime());
                    tuanService.updateOfferedGroupInfo(updateGroupItem);

                    if (groupFoundInfo.getGroupPeopleNumber() > groupFoundInfo.getOfferedNumber() && groupFoundInfo.getOfferedNumber() == 1) {
                        boolean addGroupTaskSuccess = addExpireFoundGroupTask(order, expireTime);

                        if (!addGroupTaskSuccess) {
                            return CodeEnum.AddAutoFoundGroupTaskFailed.getCode();
                        }
                    }
                }
            } else {
                if (groupFoundInfo.getGroupStatus() == GroupStatus.Spelling.getCode()) {
                    GroupItem updateGroupItem = new GroupItem();
                    updateGroupItem.setId(groupItemInfo.getId());
                    updateGroupItem.setMallId(groupItemInfo.getMallId());
                    updateGroupItem.setTuanId(groupItemInfo.getTuanId());
                    updateGroupItem.setGroupId(groupItemInfo.getGroupId());
                    updateGroupItem.setUserId(groupItemInfo.getUserId());
                    updateGroupItem.setOfferedStatus(OfferedGroupStatus.OfferedSuccess.getCode());
                    updateGroupItem.setOffertdSuccessTime(order.getPayTime());
                    tuanService.updateOfferedGroupInfo(updateGroupItem);
                }
            }

            // 更改拼团状态           
            List<OrderItemLog> logs = new ArrayList<>();
            OrderItemLog orderLog = new OrderItemLog();
            orderLog.setOrderId(order.getId());
            orderLog.setTime(LocalDateTime.now());
            orderLog.setOldGroupStatus(order.getGroupStatus());
            orderLog.setNewGroupStatus(GroupStatus.Spelling.getCode());
            order.setGroupStatus(GroupStatus.Spelling.getCode());
            orderLog.setVersion(order.getVersion() + 1);
            logs.add(orderLog);
            boolean success = orderTransService.updateOrderInfo(order, logs);

            if (groupFoundInfo.getGroupPeopleNumber() == (groupFoundInfo.getOfferedNumber()) && offferingGroupItemList.size() <= 1) {
                // 人数已够，成团
                addEnoughPeopleGroupTask(order, groupFoundInfo);
            }
        } catch (Exception e) {
            logger.error("", e);
            return CodeEnum.FAIL.getCode();
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
        return CodeEnum.SUCCESS.getCode();
    }

    /**
     * 添加拼团到期任务
     * @param order 订单信息
     * @param expireTime 过期时间
     * @return 是否添加成功
     */
    public boolean addExpireFoundGroupTask(Order order, LocalDateTime expireTime) {
        Hashtable<String, Object> context = new Hashtable<>();
        context.put("MallID", order.getMallId());
        context.put("TuanId", order.getTuanId());
        context.put("GroupId", order.getGroupId());

        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.ExpireFoundGroupTaskKey);
        taskInfo.setId(order.getId());
        taskInfo.setContext(context);
        taskInfo.setCustomRunTime(expireTime);

        return taskCenter.createTask(taskInfo);
    }

    /**
     * 添加人数足够自动成团任务
     * @param order 订单信息
     * @param group 团购信息
     * @return 是否添加成功
     */
    public boolean addEnoughPeopleGroupTask(Order order, GroupFound group) {
        Hashtable<String, Object> context = new Hashtable<>();
        context.put("MallID", order.getMallId());
        context.put("TuanId", order.getTuanId());
        context.put("GroupId", order.getGroupId());

        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.EnoughPeopleToFoundGroupTaskKey);
        taskInfo.setId(order.getId());
        taskInfo.setContext(context);

        return taskCenter.createTask(taskInfo);
    }

    /**
     * 过期订单
     * @param order 订单
     * @param reason 原因
     * @param orderStatus 订单状态，默认为OrderStatus.Expire
     * @return CodeEnum
     */
    public int expireOrder(Order order, String reason, OrderStatus orderStatus) {
        if (orderStatus == null) {
            orderStatus = OrderStatus.Expire;
        }
        String resourceId = String.format("exp_%s", order.getId());
        int lockExpire = 1000;
        int deductStock = order.getBuyCount();
        boolean isGroupOrder = false;
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                return CodeEnum.ResourceBusy.getCode();
            }
            List<OrderItemLog> logs = new ArrayList<>();
            OrderItemLog orderLog = new OrderItemLog();
            orderLog.setOrderId(order.getId());
            orderLog.setTime(LocalDateTime.now());
            orderLog.setOldOrderStatus(order.getOrderStatus());
            orderLog.setNewOrderStatus(orderStatus.getCode());
            orderLog.setContent(reason);
            orderLog.setVersion(order.getVersion() + 1);
            if (orderStatus == OrderStatus.ScoreDeductFailed) {
                orderLog.setOldScoreStatus(order.getScoreStatus());
                orderLog.setNewScoreStatus(OrderResourceStatus.ConsumeFailed.getCode());
                order.setScoreStatus(OrderResourceStatus.ConsumeFailed.getCode());
            } else if (orderStatus == OrderStatus.GroupExpire) {
                orderLog.setOldGroupStatus(order.getGroupStatus());
                orderLog.setNewGroupStatus(GroupStatus.SpellFailed.getCode());
            }

            logs.add(orderLog);
            order.setOrderStatus(orderStatus.getCode());

            boolean isNeedRollBackOfferedNumber = false;

            if (order.getTuanType() == TuanType.Group.getCode() && order.getGroupId() > 0) {
                //获取拼团信息
                GroupFound groupInfo = groupFoundRepository.getGroupFound(order.getMallId(), order.getTuanId(), order.getGroupId());
                if (groupInfo == null) {
                    return CodeEnum.GroupIsNotExist.getCode();
                }
                isGroupOrder = true;
                order.setGroupStatus(GroupStatus.None.getCode());
                //拼团处于拼单中需回滚参团人数
                if (groupInfo.getGroupStatus() == GroupStatus.Spelling.getCode()) {
                    isNeedRollBackOfferedNumber = true;
                }

                if (order.getUserId() == groupInfo.getUserId()) {
                    deductStock = deductStock + groupInfo.getGroupPeopleNumber() - 1;
                } else {
                    deductStock = deductStock - 1;
                }
            }
            List<OrderItem> orderItems = orderItemRepository.getOrderItemsByOrderId(order.getId());
            if (orderItems == null || orderItems.isEmpty())
                return CodeEnum.OrderItemNotFound.getCode();
            for (OrderItem orderItem : orderItems) {
                OrderItemLog itemLog = new OrderItemLog();
                itemLog.setOrderId(orderItem.getOrderId());
                itemLog.setOrderItemId(orderItem.getId());
                itemLog.setTime(LocalDateTime.now());
                itemLog.setOldOrderStatus(orderItem.getOrderStatus());
                itemLog.setNewOrderStatus(orderStatus.getCode());
                itemLog.setContent(reason);
                itemLog.setVersion(orderItem.getVersion() + 1);
                itemLog.setOldScoreStatus(orderItem.getScoreStatus());
                itemLog.setNewScoreStatus(OrderResourceStatus.ConsumeFailed.getCode());
                logs.add(itemLog);
                orderItem.setOrderStatus(orderStatus.getCode());
                orderItem.setScoreStatus(OrderResourceStatus.ConsumeFailed.getCode());
            }
            boolean success = orderTransService.updateOrder(order, orderItems, logs);
            if (success) {
                //获取订单扩展表
                OrderExtend orderExtend = orderExtendRepository.getByIdPrimary(order.getId());
                if (deductStock > 0) {
                    tuanService.createRollbackStockTask(order.getTuanId(), deductStock, order.getId(), orderStatus);
                }
                //团购用户购买数
                if (orderExtend != null && orderExtend.getBuyLimitExtend() != null) {
                    //全局限购
                    if (orderExtend.getBuyLimitExtend().getGeneralDeducted()) {
                        tuanService.createRollbackUserBuyLimitTask(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId(), orderStatus);
                    }
                    //每月限购
                    if (orderExtend.getBuyLimitExtend().getMonthDeducted()) {
                        tuanService.createRollbackCyclicUserBuyLimitTask(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId(), orderStatus, BuyLimitType.Month);
                    } else if (orderExtend.getBuyLimitExtend().getWeekDeducted()) {
                        tuanService.createRollbackCyclicUserBuyLimitTask(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId(), orderStatus, BuyLimitType.Week);
                    } else if (orderExtend.getBuyLimitExtend().getDayDeducted()) {
                        tuanService.createRollbackCyclicUserBuyLimitTask(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId(), orderStatus, BuyLimitType.Day);
                    }
                }

                //拼团订单回滚参团人数(拼团已过期不需回滚参团人数)
                if (isNeedRollBackOfferedNumber) {
                    tuanService.createRollbackOfferedNumberTask(order.getGroupId(), order.getId(), orderStatus);
                }
                //回滚拼团参团人数任务
                if (isGroupOrder) {
                    tuanService.createOfferedGroupFailedTask(order.getGroupId(), order.getTuanId(), order.getId(), order.getMallId());
                }

                //创建营销活动回滚订单任务
                if (orderExtend != null && orderExtend.getActivityRuleIds() != null && !orderExtend.getActivityRuleIds().isEmpty()) {
                    tuanService.createRollbackActivityOrder(order.getTuanId(), order.getUserId(), order.getMallId(), order.getId(), false);
                }

                return CodeEnum.SUCCESS.getCode();
            }
            return CodeEnum.FAIL.getCode();
        } catch (Exception e) {
            logger.error("", e);
            return CodeEnum.FAIL.getCode();
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 为订单发券
     * @param orderId 订单ID
     * @return CodeEnum
     */
    public int deliveryCoupon(String orderId) {
        if (orderId == null || orderId.isEmpty())
            return CodeEnum.OrderIdEmpty.getCode();
        List<OrderItem> orderItems = orderItemRepository.getOrderItemsByOrderId(orderId);
        if (orderItems == null || orderItems.isEmpty())
            return CodeEnum.OrderItemNotFound.getCode();

        //允许发券的状态列表
        Integer[] allowDeliveryStateList = new Integer[]{OrderStatus.Payed.getCode(), OrderStatus.Delivering.getCode()};
        List<OrderItem> toDeliveryItems = orderItems.stream()
                .filter(o -> Arrays.asList(allowDeliveryStateList).contains(o.getOrderStatus()))
                .toList();
        if (toDeliveryItems.isEmpty())
            return CodeEnum.SUCCESS.getCode();
        List<String> itemIds = toDeliveryItems.stream().map(OrderItem::getId).collect(Collectors.toList());
        List<OrderGoodsInfo> goodsInfoList = orderGoodsInfoRepository.getGoodsInfosByOrderItemIds(itemIds);
        if (goodsInfoList == null || goodsInfoList.isEmpty())
            return CodeEnum.NoGoodsInfos.getCode();
        List<OrderItem> deliveriedItems = new ArrayList<>();
        String resourceId = getDeliveryResourceId(orderId);
        int expire = toDeliveryItems.size() * 100;//锁过期时间
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(expire, TimeUnit.MILLISECONDS)) {
                return CodeEnum.ResourceBusy.getCode();
            }
            for (OrderItem toDeliveryItem : toDeliveryItems) {
                List<OrderGoodsInfo> toDeliveryGoodsList = goodsInfoList.stream()
                        .filter(g -> g.getOrderItemId().equals(toDeliveryItem.getId()))
                        .collect(Collectors.toList());

                if (!toDeliveryGoodsList.isEmpty()) {
                    //添加批次放券任务
                    addBatchDeliveryCouponTask(toDeliveryItem, toDeliveryGoodsList);
                }
            }
            return CodeEnum.SUCCESS.getCode();
        } catch (Exception e) {
            logger.error("", e);
            return CodeEnum.FAIL.getCode();
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 添加批次发券任务Task
     * @param toDeliveryItem 待发券订单项
     * @param toDeliveryGoodsList 待发券商品列表
     * @return boolean
     */
    public boolean addBatchDeliveryCouponTask(OrderItem toDeliveryItem, List<OrderGoodsInfo> toDeliveryGoodsList) {
        //创建批次卡券任务
        //商品信息计数器
        int orderGoodsCounter = 0;
        //批次计数器
        int batchCounter = 0;
        List<Long> goodsIdList = new ArrayList<>();
        for (OrderGoodsInfo goodsInfo : toDeliveryGoodsList) {
            orderGoodsCounter += 1;
            goodsIdList.add(goodsInfo.getId());

            if (orderGoodsCounter % SingleDeliveryCouponMaxLimit == 0) {
                batchCounter += 1;
                Map<String, Object> context = new HashMap<>();
                context.put("CouponBatchId", batchCounter);
                context.put("OrderGoodsList", JsonUtil.obj2String(goodsIdList));
                goodsIdList = new ArrayList<>();

                TaskInfo taskInfo = new TaskInfo();
                taskInfo.setKey(TaskConstant.BatchDeliveryCouponTaskKey);
                taskInfo.setId(toDeliveryItem.getId());
                taskInfo.setIsNeedGuid(true);
                taskInfo.setContext(context);
                taskCenter.createTask(taskInfo);
            }
        }
        //订单项中商品数小于20
        if (!goodsIdList.isEmpty() && goodsIdList.size() < SingleDeliveryCouponMaxLimit) {
            batchCounter += 1;
            Map<String, Object> context = new HashMap<>();
            context.put("OrderGoodsList", JsonUtil.obj2String(goodsIdList));
            context.put("CouponBatchId", batchCounter);

            TaskInfo taskInfo = new TaskInfo();
            taskInfo.setKey(TaskConstant.BatchDeliveryCouponTaskKey);
            taskInfo.setId(toDeliveryItem.getId());
            taskInfo.setIsNeedGuid(true);
            taskInfo.setContext(context);
            taskCenter.createTask(taskInfo);
        }
        return true;
    }

    /**
     * 获取订单扩展表
     * @param orderId 订单ID
     * @return 订单扩展信息
     */
    public OrderExtend getOrderExtend(String orderId) {
        if (StringUtils.isEmpty(orderId))
            return null;
        return orderExtendRepository.getById(orderId);
    }

    /**
     * 根据订单号查询订单详情(同步)
     * @param orderId 订单ID
     * @return 订单项列表
     */
    public List<OrderItem> getOrderItemsByOrderId(String orderId) {
        if (StringUtils.isEmpty(orderId)) {
            return null;
        }
        return orderItemRepository.getOrderItemsByOrderId(orderId);
    }

    /**
     * 变更解冻信息字段
     * @param orderExtend 订单扩展信息
     */
    public void updateUnFreezeInfo(OrderExtend orderExtend) {
        orderExtendRepository.updateUnFreezeInfo(orderExtend);
    }

    public List<OrderGoodsInfo> getOrderGoodsInfosByOrderItemIds(List<String> orderItemIds) {
        return orderGoodsInfoRepository.getGoodsInfosByOrderItemIds(orderItemIds);
    }

    public void updateOrderExtendShareStatus(String orderId, int status) {
        orderExtendRepository.updateOrderExtendShareStatus(orderId, status);
    }

    /**
     * 获取团购全局配置
     */
    public GlobalConfig getGlobalConfig(long mallId) {
        if (mallId <= 0)
            return null;
        return globalConfigRepository.getGlobalConfig(mallId);
    }

    public Order getOrder(String orderId) {
        if (orderId == null || orderId.isEmpty())
            return null;
        return orderRepository.getOrder(orderId);
    }

    public String getDeliveryResourceId(String orderId)
    {
        return "delCoupon_" + orderId;
    }

    /**
     * 获取团购类型
     * @param type 团购类型枚举
     * @return 团购类型字符串
     */
    public String getTuanTypeString(int type) {
        return switch (CommonEnum.getEnum(type, TuanType.class)) {
            case Flash -> "秒杀";
            case Group -> "拼团";
            default -> "团购";
        };
    }


}
