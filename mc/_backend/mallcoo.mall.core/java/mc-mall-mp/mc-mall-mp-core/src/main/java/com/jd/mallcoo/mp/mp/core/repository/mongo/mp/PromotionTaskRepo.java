package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionOrder;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionTask;
import com.jd.mallcoo.mp.common.enums.promotion.ActionType;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionPayType;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionTaskStatus;
import org.springframework.stereotype.Repository;

import java.util.UUID;

/**
 * 活动任务 Repository
 * 对应 .NET: PromotionTaskRepo
 */
@Repository
public class PromotionTaskRepo extends SPMallBaseRepository<PromotionTask, Long> {

    /**
     * 插入任务（发券）
     */
    public void insertSendCouponTask(Promotion promotion, PromotionOrder order, Long signID, int tryCount) {
        PromotionTask proTask = new PromotionTask();
        proTask.setTaskNo(UUID.randomUUID().toString().replace("-", "").substring(0, 32));
        proTask.setOrderID(order.getId());
        proTask.setPromotionID(promotion.getId());
        proTask.setSessionID(order.getSessionID());
        proTask.setSignID(signID);
        proTask.setUserID(order.getUserID());
        proTask.setTryCount(tryCount);
        proTask.setRetryOverCount(tryCount);
        proTask.setActionType(ActionType.SendCoupon.getValue());
        proTask.setActionTypeDesc("发券");
        proTask.setStatus(PromotionTaskStatus.Queue.getValue());
        proTask.setDesc("报名记录后台审核通过");
        proTask.setIsEmpower(order.getIsEmpower());
        insert(proTask);
    }

    /**
     * 插入任务(退)
     */
    public void insertRefundTask(Promotion promotion, PromotionOrder order, Long signID, String refundOrderNo, int tryCount) {
        PromotionTask proTask = new PromotionTask();
        proTask.setTaskNo(refundOrderNo);
        proTask.setOrderID(order.getId());
        proTask.setPromotionID(promotion.getId());
        proTask.setSessionID(order.getSessionID());
        proTask.setSignID(signID);
        proTask.setUserID(order.getUserID());
        proTask.setTryCount(tryCount);
        proTask.setRetryOverCount(tryCount);
        proTask.setStatus(PromotionTaskStatus.Queue.getValue());
        proTask.setDesc("报名记录后台审核不通过");
        proTask.setIsEmpower(order.getIsEmpower());

        if (order.getPayType() == PromotionPayType.AllBonus.getValue()) {
            proTask.setActionType(ActionType.RefundBonus.getValue() | ActionType.RefundStock.getValue());
            proTask.setActionTypeDesc("退积分+退库存");
        } else if (order.getPayType() == PromotionPayType.AllMoney.getValue()) {
            if (order.getActualPayAmount() != null && order.getActualPayAmount().compareTo(java.math.BigDecimal.ZERO) > 0) {
                proTask.setActionType(ActionType.RefundAmount.getValue() | ActionType.RefundStock.getValue());
                proTask.setActionTypeDesc("退钱+退库存");
            } else {
                proTask.setActionType(ActionType.RefundStock.getValue());
                proTask.setActionTypeDesc("退库存");
            }
        } else if (order.getPayType() == PromotionPayType.Mixed.getValue()) {
            if (order.getActualPayAmount() != null && order.getActualPayAmount().compareTo(java.math.BigDecimal.ZERO) > 0) {
                proTask.setActionType(ActionType.RefundAmount.getValue() | ActionType.RefundBonus.getValue() | ActionType.RefundStock.getValue());
                proTask.setActionTypeDesc("退钱+退积分+退库存");
            } else {
                proTask.setActionType(ActionType.RefundBonus.getValue() | ActionType.RefundStock.getValue());
                proTask.setActionTypeDesc("退积分+退库存");
            }
        } else {
            proTask.setActionType(ActionType.RefundStock.getValue());
            proTask.setActionTypeDesc("退库存");
        }
        insert(proTask);
    }

    /**
     * 补充发券任务
     */
    public void replenishCouponTask(Long promotionID, PromotionOrder order, Long signID, int tryCount) {
        PromotionTask proTask = new PromotionTask();
        proTask.setTaskNo(UUID.randomUUID().toString().replace("-", "").substring(0, 32));
        proTask.setOrderID(order.getId());
        proTask.setPromotionID(promotionID);
        proTask.setSessionID(order.getSessionID());
        proTask.setSignID(signID);
        proTask.setUserID(order.getUserID());
        proTask.setTryCount(tryCount);
        proTask.setRetryOverCount(tryCount);
        proTask.setActionType(ActionType.SendCoupon.getValue());
        proTask.setActionTypeDesc("发券");
        proTask.setStatus(PromotionTaskStatus.Queue.getValue());
        proTask.setDesc("手动补券");
        insert(proTask);
    }

    /**
     * 退款任务
     */
    public void refundTask(Promotion promotion, PromotionOrder order, Long signID, String refundOrderNo, int tryCount) {
        PromotionTask proTask = new PromotionTask();
        proTask.setTaskNo(refundOrderNo);
        proTask.setOrderID(order.getId());
        proTask.setPromotionID(promotion.getId());
        proTask.setSessionID(order.getSessionID());
        proTask.setSignID(signID);
        proTask.setUserID(order.getUserID());
        proTask.setTryCount(tryCount);
        proTask.setRetryOverCount(tryCount);
        proTask.setStatus(PromotionTaskStatus.Queue.getValue());
        proTask.setDesc("手动取消订单");

        if (order.getPayType() == PromotionPayType.AllBonus.getValue()) {
            proTask.setActionType(ActionType.RefundBonus.getValue() | ActionType.RefundStock.getValue());
            proTask.setActionTypeDesc("退积分+退库存");
        } else if (order.getPayType() == PromotionPayType.AllMoney.getValue()) {
            proTask.setActionType(ActionType.RefundAmount.getValue() | ActionType.RefundStock.getValue());
            proTask.setActionTypeDesc("退钱+退库存");
        } else if (order.getPayType() == PromotionPayType.Mixed.getValue()) {
            proTask.setActionType(ActionType.RefundAmount.getValue() | ActionType.RefundBonus.getValue() | ActionType.RefundStock.getValue());
            proTask.setActionTypeDesc("退钱+退积分+退库存");
        } else {
            proTask.setActionType(ActionType.RefundStock.getValue());
            proTask.setActionTypeDesc("退库存");
        }
        insert(proTask);
    }
}
