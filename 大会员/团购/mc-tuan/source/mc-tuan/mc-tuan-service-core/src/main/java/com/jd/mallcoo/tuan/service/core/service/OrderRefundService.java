package com.jd.mallcoo.tuan.service.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.utils.*;
import com.jd.mallcoo.tuan.service.contract.response.AuditingOrderCountModel;
import com.jd.mallcoo.tuan.service.core.client.MallApiClient;
import com.jd.mallcoo.tuan.service.core.client.PayCenterApiClient;
import com.jd.mallcoo.tuan.service.core.client.request.GetMallInfoRequest;
import com.jd.mallcoo.tuan.service.core.client.request.RefundRequest;
import com.jd.mallcoo.tuan.service.core.client.response.MallInfoModel;
import com.jd.mallcoo.tuan.service.core.client.response.RefundResponse;
import com.jd.mallcoo.tuan.service.core.repository.mongo.CouponExpiredRepository;
import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.service.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.service.core.repository.mysql.RefundOrderItemRepository;
import com.jd.mallcoo.tuan.service.core.repository.mysql.RefundOrderRepository;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.pojo.mongo.CouponExpired;
import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Service
public class OrderRefundService {

    private static final Logger log = LoggerFactory.getLogger(OrderRefundService.class);

    @Value("${url.config.RefundOrderListUrl.LinkUrl}")
    private String RefundOrderListUrl;
    @Autowired
    private RefundOrderRepository refundOrderRepository;
    @Autowired
    private RefundOrderItemRepository refundOrderItemRepository;
    @Autowired
    private OrderItemRepository orderItemRepository;
    @Autowired
    private PayCenterApiClient payCenterApiClient;
    @Autowired
    private OrderTransService orderTransService;
    @Autowired
    private TaskCenter taskCenter;
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private OrderCommonService orderCommonService;
    @Autowired
    private MallApiClient mallApiClient;
    @Autowired
    private CouponExpiredRepository couponExpiredRep;

    public AuditingOrderCountModel getAdudingOrderCount(Long mallID) {
        AuditingOrderCountModel auditingOrderCountModel = new AuditingOrderCountModel();
        auditingOrderCountModel.setAuditingOrderCount(refundOrderRepository.getAudingCount(mallID));
        auditingOrderCountModel.setRefundOrderListUrl("http:" + String.format(RefundOrderListUrl, mallID));
        return auditingOrderCountModel;
    }

    public RefundOrder getRefundOrder(String id) {
        return refundOrderRepository.getRefundOrder(id);
    }

    public List<RefundOrderItem> getRefundOrderItemListByRefundOrderId(String id) {
        return refundOrderItemRepository.getRefundOrderItemListByRefundOrderId(id);
    }

    /**
     * 申请内部系统退款订单
     *
     * @param order        订单信息
     * @param refundReason 退款原因
     * @param payChannel   支付渠道
     * @return 退款订单结果
     */
    public ResponseModel<RefundOrder> applySystemRefundOrder(Order order, String refundReason, Integer payChannel) {
        // 参数校验
        if (StringUtils.isEmpty(refundReason))
            return new ResponseModel<>(CodeEnum.RefundReasonEmpty);
        if (refundReason.length() > 256)
            return new ResponseModel<>(CodeEnum.RefundReasonTooLong);

        // 订单校验
        if (order == null)
            return new ResponseModel<>(CodeEnum.OrderNotFound);
        if ((order.getSystemRefundStatus() == OrderRefundStatus.Auditing.getCode() || order.getSystemRefundStatus() == OrderRefundStatus.Refunded.getCode() || order.getSystemRefundStatus() == OrderRefundStatus.WaitRefund.getCode() || order.getSystemRefundStatus() == OrderRefundStatus.AuditSuccess.getCode()) && !StringUtils.isEmpty(order.getSystemRefundOrderId())) {
            RefundOrder data = getRefundOrder(order.getSystemRefundOrderId());
            if (data.getRefundFlow() == OrderRefundFlow.PayCenter.getCode())
                return createPayCenterRefundOrder(data);
            else
                return new ResponseModel<>(data);
        }
        if (order.getRefundAvailableTime().isAfter(TimeUtil.MinValue) && order.getRefundAvailableTime().isBefore(LocalDateTime.now()))
            return new ResponseModel<>(CodeEnum.RefundAvailableTimeExpire);

        // 订单详情校验
        List<OrderItem> orderItems = orderItemRepository.getOrderItemsByOrderId(order.getId());
        if (orderItems == null || orderItems.isEmpty())
            return new ResponseModel<>(CodeEnum.OrderItemNotFound);

        // 创建退款单
        if (payChannel != null && order.getPayChannel() == PayType.NoSelect.getCode())
            order.setPayChannel(payChannel);

        RefundOrder refundOrder = new RefundOrder();
        refundOrder.setRefundType(OrderRefundType.System.getCode());
        refundOrder.setApplyTime(LocalDateTime.now());
        refundOrder.setCash(order.getPayCash());
        refundOrder.populateOrderInfo(order);

        // 判断退款流程
        if (refundOrder.getCash().compareTo(BigDecimal.ZERO) > 0) {
            refundOrder.setRefundFlow(order.isPayOrderCreated() ? OrderRefundFlow.PayCenter.getCode() : OrderRefundFlow.TuanManual.getCode());
        } else {
            refundOrder.setRefundFlow(OrderRefundFlow.FullScore.getCode());
        }

        OrderRefundStatus refundStatus = OrderRefundStatus.Auditing;

        if (refundOrder.getRefundFlow() == OrderRefundFlow.PayCenter.getCode()) {
            refundStatus = OrderRefundStatus.AuditSuccess;
        } else if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
            refundStatus = OrderRefundStatus.Refunded;
        }

        refundOrder.setRefundTarget(OrderRefundTarget.PayChannel.getCode());
        refundOrder.setRefundStatus(refundStatus.getCode());
        refundOrder.setRefundReason(refundReason);
        if (refundStatus == OrderRefundStatus.AuditSuccess) {
            refundOrder.setAuditTime(LocalDateTime.now());
        }

        // 计算退积分
        if (order.getUsedScore() > 0 && order.getScoreStatus() == OrderResourceStatus.Consumed.getCode()) {
            refundOrder.setScore(BigDecimal.valueOf(order.getUsedScore()));
            // 退积分状态
            refundOrder.setScoreRefundStatus(OrderResourceStatus.Returning.getCode());
        } else {
            refundOrder.setScore(BigDecimal.ZERO);
            // 退积分状态
            refundOrder.setScoreRefundStatus(OrderResourceStatus.None.getCode());
        }

        String refundOrderId = IdBuilderUtil.createRefundOrderId(refundOrder.getId(), refundOrder.getUserId());
        refundOrder.setId(refundOrderId);
        List<RefundOrderItem> refundItemList = new ArrayList<>();
        List<OrderItemLog> logs = new ArrayList<>();

        for (OrderItem orderItem : orderItems) {
            RefundOrderItem refundOrderItem = new RefundOrderItem();
            refundOrderItem.setOrderItemId(orderItem.getId());
            refundOrderItem.setRefundOrderId(refundOrderId);
            refundOrderItem.setMallId(order.getMallId());
            refundItemList.add(refundOrderItem);

            OrderItemLog orderItemLog = new OrderItemLog(orderItem);
            orderItemLog.setOldRefundOrderId(orderItem.getRefundOrderId());
            orderItemLog.setNewRefundOrderId(refundOrderId);
            orderItemLog.setOldRefundStatus(orderItem.getRefundStatus());
            orderItemLog.setNewRefundStatus(refundStatus.getCode());
            logs.add(orderItemLog);

            orderItem.setRefundOrderId(refundOrderId);
            orderItem.setRefundStatus(refundStatus.getCode());
        }

        OrderItemLog orderLog = new OrderItemLog(order);
        orderLog.setOldRefundStatus(order.getSystemRefundStatus());
        orderLog.setNewRefundStatus(refundStatus.getCode());
        orderLog.setOldRefundOrderId(order.getSystemRefundOrderId());
        orderLog.setNewRefundOrderId(refundOrderId);
        if (order.getCashPayStatus() != MoneyPayStatus.Payed.getCode()) {
            orderLog.setOldCashPayStatus(order.getCashPayStatus());
            orderLog.setNewCashPayStatus(MoneyPayStatus.Payed.getCode());
        }
        logs.add(orderLog);

        order.setSystemRefundStatus(refundStatus.getCode());
        order.setSystemRefundOrderId(refundOrderId);
        order.setCashPayStatus(MoneyPayStatus.Payed.getCode());
        if (order.getTuanType() == TuanType.Group.getCode() && order.getGroupId() > 0 && order.getOrderStatus() == OrderStatus.Payed.getCode()) {
            order.setGroupStatus(GroupStatus.SpellFailed.getCode());
        }

        // 写入数据库
        boolean insertSuccess = orderTransService.insertSystemRefundOrder(refundOrder, order, refundItemList, orderItems, logs);
        if (insertSuccess) {
            if (refundOrder.getRefundFlow() == OrderRefundFlow.PayCenter.getCode()) {
                // 退积分任务
                if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0) {
                    addReturnScoreTask(refundOrderId);
                }
                return createPayCenterRefundOrder(refundOrder);
            } else if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                // 退积分任务
                if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0) {
                    addReturnScoreTask(refundOrderId);
                }
                return new ResponseModel<>(refundOrder);
            } else {
                return new ResponseModel<>(refundOrder);
            }
        }
        return new ResponseModel<>(CodeEnum.FAIL);
    }

    public ResultVO<Void> couponExpiredNotify(String bussinessId, Long couponId, LocalDateTime expiredTime) {
        try {
            // 订单及团购校验
            OrderItem order = orderItemRepository.getById(bussinessId);
            if (order == null)
                return ResultVOUtil.success();
            TuanOffer tuan = tuanRep.getById(order.getTuanId());
            if (tuan == null)
                return ResultVOUtil.success();
            ResultVO<MallInfoModel> resultVO = mallApiClient.getMallInfo(new GetMallInfoRequest(order.getMallId()));
            MallInfoModel malEn = ResponseUtil.getDataOrNull(resultVO);
            if (!(malEn != null && malEn.getMallID().equals(order.getMallId()))) {
                return ResultVOUtil.fail(8888, "查询商场不存在");
            }

            String id = bussinessId + "_" + couponId;

            // 不管团购是否支持过期自动退，只要券过期，都要创建分账过期任务
            // 券过期，分账任务
            try {
                // 需要所有渠道都支持分账，2025-07-14，这里有个问题，如果是只用微信小程序支付，但不支持分账的话，应该把分账功能关闭
                if (tuan.getEnableShareProfit() != null && tuan.getEnableShareProfit() == true) {
                    // 获取订单扩展表
                    OrderExtend orderExtend = orderCommonService.getOrderExtend(order.getOrderId());

                    if (orderExtend != null && orderExtend.getEnableShareProfit()) {
                        LocalDateTime runTime = LocalDateTime.now().plusMinutes(5);
                        int autoShareHours = Math.max(orderExtend.getAutoShareHours(), 0);
                        Map<String, Object> context = new HashMap<>();
                        context.put("bussinessid", bussinessId);
                        context.put("couponid", couponId);
                        context.put("mallId", order.getMallId());
                        context.put("orderid", order.getOrderId());
                        // 先创建任务
                        TaskInfo taskInfo1 = new TaskInfo();
                        taskInfo1.setId(id);
                        taskInfo1.setKey(TaskConstant.OrderShareRefundHandleTaskKey);
                        taskInfo1.setContext(context);
                        taskInfo1.setCustomRunTime(runTime.plusHours(autoShareHours));
                        taskCenter.createTask(taskInfo1);

                        // 创建分账明细券使用状态查询任务
                        TaskInfo taskInfo2 = new TaskInfo();
                        taskInfo2.setId(id);
                        taskInfo2.setKey(TaskConstant.OrderShareDetailCouponStatusTaskKey);
                        taskInfo2.setContext(context);
                        taskInfo2.setCustomRunTime(LocalDateTime.now().plusSeconds(10));
                        taskCenter.createTask(taskInfo2);
                    }
                }
            } catch (Exception ignore) {
            }

            if (!tuan.getExpireAutoRefund())
                return ResultVOUtil.success();

            // 过期记录校验
            if (couponExpiredRep.exists(id))
                return ResultVOUtil.success();

            CouponExpired coupon = new CouponExpired();
            coupon.setOrderItemId(bussinessId);
            coupon.setCouponId(couponId);
            coupon.setExpiredTime(expiredTime);
            coupon.setId(id);

            // 先创建任务
            Map<String, Object> taskContext = new HashMap<>();
            taskContext.put("couponid", couponId);
            TaskInfo taskInfo = new TaskInfo();
            taskInfo.setId(bussinessId);
            taskInfo.setKey(TaskConstant.CouponExpiredRefundTaskKey);
            taskInfo.setContext(taskContext);
            taskInfo.setDelayMills(70);
            taskCenter.createTask(taskInfo);

            try {
                // 写入过期记录，如果失败，任务执行时会查询券接口确认是否过期
                // 只要写入任务成功就可以确认本次请求调用成功
                couponExpiredRep.save(coupon);
            } catch (Exception e) {
                //
            }

            return ResultVOUtil.success();
        } catch (Exception ex) {
            log.error(ex.getMessage(), ex);
            return ResultVOUtil.fail(500, ex.getMessage());
        }
    }

    /**
     * 创建支付中心退款单
     *
     * @param refundOrder 退款订单
     * @return 退款订单结果
     */
    private ResponseModel<RefundOrder> createPayCenterRefundOrder(RefundOrder refundOrder) {
        if (!StringUtils.isEmpty(refundOrder.getRefundNumber()))
            return new ResponseModel<>(refundOrder);
        ResponseModel<RefundResponse> commitRes = commitRefund(refundOrder);
        if (commitRes.getCode() != CodeEnum.SUCCESS.getCode()) {
            return new ResponseModel<>(commitRes.getCode(), commitRes.getMessage(), refundOrder);
        }
        RefundOrderLog log = new RefundOrderLog(refundOrder);
        log.setContent("create paycenter refundorder");
        boolean success = orderTransService.updateRefundOrder(refundOrder, log, null, null, null);
        if (success)
            return new ResponseModel<>(refundOrder);
        else
            return new ResponseModel<>(CodeEnum.FAIL, refundOrder);
    }

    private ResponseModel<RefundResponse> commitRefund(RefundOrder refundOrder) {
        RefundRequest request = new RefundRequest();
        request.setRefundNo(refundOrder.getId());
        request.setOrderNo(refundOrder.getOrderId());
        request.setAmount(refundOrder.getCash());
        request.setRefundDes(refundOrder.getRefundReason());
        request.setOperatorUserId(1L);
        request.setOperatorName("团购系统");
        return payCenterApiClient.refund(request);
    }

    /**
     * 添加退积分task
     *
     * @param refundOrderId 退款订单ID
     * @return 是否添加成功
     */
    private boolean addReturnScoreTask(String refundOrderId) {
        try {
            TaskInfo taskInfo = new TaskInfo();
            taskInfo.setKey(TaskConstant.ReturnScoreTaskKey);
            taskInfo.setId(refundOrderId);
            taskInfo.setIsNeedGuid(true);
            return taskCenter.createTask(taskInfo);
        } catch (Exception ex) {
            log.info("添加退积分任务异常:{}", ex.getMessage());
        }
        return false;
    }
}
