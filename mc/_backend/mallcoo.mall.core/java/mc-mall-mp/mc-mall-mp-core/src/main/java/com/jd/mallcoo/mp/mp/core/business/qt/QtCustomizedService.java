package com.jd.mallcoo.mp.mp.core.business.qt;

import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.pojo.entity.promotion.ActivityCustomizedRefundTask;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionOrder;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionOrderLog;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionSign;
import com.jd.mallcoo.mp.common.enums.promotion.ActionType;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionPayType;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionTaskStatus;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 青塔定制服务
 * 对应C# Mc.Mall.MP.Service.QT_Customized.QtCustomizedService
 */
@Slf4j
@Service
public class QtCustomizedService {

    private final PromotionRepo promotionRepo;
    private final PromotionSessionRepo promotionSessionRepo;
    private final PromotionOrderRepo promotionOrderRepo;
    private final PromotionSignRepo promotionSignRepo;
    private final PromotionOrderLogRepo promotionOrderLogRepo;
    private final ActivityCustomizedRefundTaskRepo refundTaskRepo;

    @Autowired
    public QtCustomizedService(PromotionRepo promotionRepo,
                               PromotionSessionRepo promotionSessionRepo,
                               PromotionOrderRepo promotionOrderRepo,
                               PromotionSignRepo promotionSignRepo,
                               PromotionOrderLogRepo promotionOrderLogRepo,
                               ActivityCustomizedRefundTaskRepo refundTaskRepo) {
        this.promotionRepo = promotionRepo;
        this.promotionSessionRepo = promotionSessionRepo;
        this.promotionOrderRepo = promotionOrderRepo;
        this.promotionSignRepo = promotionSignRepo;
        this.promotionOrderLogRepo = promotionOrderLogRepo;
        this.refundTaskRepo = refundTaskRepo;
    }

    /**
     * 
     *
     * @param mallId      商场ID
     * @param activityId  活动ID
     * @param orderId     订单ID
     * @param orderNo     订单编号
     * @param userId      操作人ID
     * @param userName    操作人账
     * @param taskNoList  款单列表
     * @param orderIdList 订单ID列表
     * @return 款结
     */
    public QtRefundResult refundOrder(Long mallId, Long activityId, Long orderId, String orderNo,
                                       Long userId, String userName, List<String> taskNoList, 
                                       List<Long> orderIdList) {
        // 参数判断
        var activityEn = promotionRepo.findById(activityId);
        if (activityEn == null || activityEn.getId() == null || activityEn.getId() < 1 
                || !activityEn.getMallID().equals(mallId)) {
            return new QtRefundResult(false, "活动相关参数错误");
        }

        if (orderIdList != null && !orderIdList.isEmpty()) {
            // 只要不是都失败就返回成功
            boolean isAllFail = true;
            StringBuilder mess = new StringBuilder();
            for (int index = 0; index < orderIdList.size(); index++) {
                String taskNo = taskNoList.get(index);
                QtRefundResult tupleItem = orderOperate(mallId, activityId, orderIdList.get(index), 
                        "", userId, userName, taskNo);
                if (tupleItem.isSuccess()) {
                    isAllFail = false;
                } else {
                    mess.append(String.format("%d个订单因%s】失败|", index + 1, tupleItem.getMessage()));
                }
            }
            if (isAllFail) {
                return new QtRefundResult(false, mess.toString());
            } else {
                return new QtRefundResult(true, mess.toString());
            }
        } else {
            return orderOperate(mallId, activityId, orderId, orderNo, userId, userName, taskNoList.get(0));
        }
    }

    /**
     * 单个活动订单处理
     */
    private QtRefundResult orderOperate(Long mallId, Long activityId, Long orderId, String orderNo,
                                         Long userId, String userName, String taskNo) {
        PromotionOrder order;
        if (orderId != null && orderId > 0) {
            order = promotionOrderRepo.findById(orderId);
        } else {
            order = promotionOrderRepo.findByOrderNo(orderNo);
        }
        
        if (order == null || order.getId() == null || order.getId() < 1 
                || !order.getMallId().equals(mallId)) {
            return new QtRefundResult(false, "订单相关参数错误");
        }
        
        if (order.getPayType() != null && order.getPayType() == PromotionPayType.Free.getCode()) {
            return new QtRefundResult(false, "免费订单无须");
        }

        PromotionSign signEn = promotionSignRepo.findById(order.getSignId());
        if (signEn == null) {
            return new QtRefundResult(false, "报名信息不存");
        }

        // 判断券是否可以取消（调用优惠券服务）
        CouponStatusResult couponStatus = checkCouponStatus(mallId, signEn.getCouponId());
        if (couponStatus != null) {
            if (!couponStatus.isSuccess()) {
                return new QtRefundResult(false, "查询券状态：" + couponStatus.getMessage());
            }
            if (!couponStatus.isCancellable()) {
                return new QtRefundResult(false, "查询券状态：当前券为非未使用状,无法更改场次");
            }
        }

        // 冻结券（调用优惠券服务）
        FreezeResult freezeResult = freezeCoupon(mallId, userId, userName, signEn.getCouponId(), order.getUserId());
        if (freezeResult != null && !freezeResult.isSuccess()) {
            return new QtRefundResult(false, "冻结券失--" + freezeResult.getMessage());
        }

        // 把订单款状态改为款中
        PromotionOrder orderRefundStatusEn = promotionOrderRepo.modifyRefundStatus(order.getId(), taskNo);
        if (orderRefundStatusEn == null || orderRefundStatusEn.getId() == null 
                || orderRefundStatusEn.getId() < 1) {
            return new QtRefundResult(false, "款正在进行中，无法再次申请");
        }

        String reason = String.format("订单%s】申请款冻结券成功!%s", order.getOrderNo(), 
                LocalDateTime.now().toString());
        addLog(order, userName, userId, reason);

        // 增加款任
        ActivityCustomizedRefundTask refundTask = new ActivityCustomizedRefundTask();
        refundTask.setTaskNo(taskNo);
        refundTask.setOrderId(order.getId());
        refundTask.setActivityId(activityId);
        refundTask.setSignId(order.getSignId());
        refundTask.setUserId(order.getUserId());
        refundTask.setOperater(userName);
        refundTask.setOperaterId(userId);
        refundTask.setVCode(signEn.getCouponId() != null ? signEn.getCouponId().toString() : null);
        refundTask.setTryCount(5);
        refundTask.setRetryOverCount(5);
        refundTask.setRefundTaskNo(order.getOrderNo());
        refundTask.setStatus(PromotionTaskStatus.Queue.getCode());
        refundTask.setCreateTime(LocalDateTime.now());

        // 设置款动作类
        setRefundActionType(refundTask, order);
        
        refundTaskRepo.save(refundTask);

        return new QtRefundResult(true, "");
    }

    /**
     * 设置款动作类
     */
    private void setRefundActionType(ActivityCustomizedRefundTask refundTask, PromotionOrder order) {
        Integer payType = order.getPayType();
        if (payType != null && payType == PromotionPayType.AllBonus.getCode()) {
            refundTask.setActionType(ActionType.RefundCoupon.getCode() | ActionType.RefundBonus.getCode()
                    | ActionType.RefundStock.getCode());
            refundTask.setActionTypeDesc("券|积分");
        } else if (payType != null && payType == PromotionPayType.AllMoney.getCode()) {
            if (order.getActualPayAmount() != null && order.getActualPayAmount().compareTo(BigDecimal.ZERO) > 0) {
                refundTask.setActionType(ActionType.RefundCoupon.getCode() | ActionType.RefundAmount.getCode()
                        | ActionType.RefundStock.getCode());
                refundTask.setActionTypeDesc("券|");
            } else {
                refundTask.setActionType(ActionType.RefundCoupon.getCode() | ActionType.RefundStock.getCode());
                refundTask.setActionTypeDesc("");
            }
        } else if (payType != null && payType == PromotionPayType.Mixed.getCode()) {
            if (order.getActualPayAmount() != null && order.getActualPayAmount().compareTo(BigDecimal.ZERO) > 0) {
                refundTask.setActionType(ActionType.RefundCoupon.getCode() | ActionType.RefundAmount.getCode()
                        | ActionType.RefundBonus.getCode() | ActionType.RefundStock.getCode());
                refundTask.setActionTypeDesc("券|钱|积分");
            } else {
                refundTask.setActionType(ActionType.RefundCoupon.getCode() | ActionType.RefundBonus.getCode()
                        | ActionType.RefundStock.getCode());
                refundTask.setActionTypeDesc("券|积分");
            }
        }
    }

    /**
     * 增加订单日志
     */
    private void addLog(PromotionOrder orderEn, String userName, Long userId, String reason) {
        PromotionOrderLog orderLog = new PromotionOrderLog();
        orderLog.setOrderNo(orderEn.getOrderNo());
        orderLog.setPayCenterOrderId(orderEn.getPayCenterOrderId());
        orderLog.setPromotionId(orderEn.getPromotionId());
        orderLog.setPromotionName(orderEn.getPromotionName());
        orderLog.setSessionId(orderEn.getSessionId());
        orderLog.setUserId(orderEn.getUserId());
        orderLog.setOperateDesc(String.format("用户[%d-%s]操作-->%s", userId, userName, reason));
        promotionOrderLogRepo.save(orderLog);
    }

    // ==================== 优惠券服务调 ====================

    /**
     * 查券状
     * 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync
     */
    private CouponStatusResult checkCouponStatus(Long mallId, Long couponId) {
        if (couponId == null) {
            return null;
        }
        try {
            // 调用优惠券服务查询券状
            // 实际实现要根据项目中的RPC客户端配
            // 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync
            log.debug("查询券状: mallId={}, couponId={}", mallId, couponId);
            
            // 这里应该调用外部API，暂时返回null表示跳过
            // 实际项目中需要接入优惠券中心服务
            return null;
        } catch (Exception e) {
            log.error("查询券状态异", e);
            return new CouponStatusResult(false, e.getMessage(), false);
        }
    }

    /**
     * 冻结
     * 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw
     */
    private FreezeResult freezeCoupon(Long mallId, Long userId, String userName, Long couponId, Long orderUserId) {
        if (couponId == null) {
            return new FreezeResult(true, "");
        }
        try {
            // 调用优惠券服务冻结券
            // 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw
            log.debug("冻结: mallId={}, couponId={}, userId={}", mallId, couponId, userId);
            
            // 这里应该调用外部API，暂时返回成
            // 实际项目中需要接入优惠券中心服务
            return new FreezeResult(true, "");
        } catch (Exception e) {
            log.error("冻结券异", e);
            return new FreezeResult(false, e.getMessage());
        }
    }

    // ==================== 内部结果 ====================

    /**
     * 款结果类
     */
    public static class QtRefundResult {
        private final boolean success;
        private final String message;

        public QtRefundResult(boolean success, String message) {
            this.success = success;
            this.message = message;
        }

        public boolean isSuccess() {
            return success;
        }

        public String getMessage() {
            return message;
        }
    }

    /**
     * 券状态查询结
     */
    private static class CouponStatusResult {
        private final boolean success;
        private final String message;
        private final boolean cancellable;

        public CouponStatusResult(boolean success, String message, boolean cancellable) {
            this.success = success;
            this.message = message;
            this.cancellable = cancellable;
        }

        public boolean isSuccess() { return success; }
        public String getMessage() { return message; }
        public boolean isCancellable() { return cancellable; }
    }

    /**
     * 冻结券结
     */
    private static class FreezeResult {
        private final boolean success;
        private final String message;

        public FreezeResult(boolean success, String message) {
            this.success = success;
            this.message = message;
        }

        public boolean isSuccess() { return success; }
        public String getMessage() { return message; }
    }
}
