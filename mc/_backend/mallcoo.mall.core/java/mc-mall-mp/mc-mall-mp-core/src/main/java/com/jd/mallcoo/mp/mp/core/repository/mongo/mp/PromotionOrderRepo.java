package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionOrder;
import com.jd.mallcoo.mp.common.enums.PayChannel;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionCouponStatus;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionOrderStatus;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionRefundStatus;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionSignStatus;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 活动订单 Repository
 * 对应 .NET: PromotionOrderRepo
 */
@Repository
public class PromotionOrderRepo extends SPMallBaseRepository<PromotionOrder, Long> {

    public List<PromotionOrder> getList(Long mallID, LocalDateTime startTime, LocalDateTime endTime, String orderNo, String mobile,
                                         PayChannel promotionPayChannel, PromotionOrderStatus promotionOrderStatus, PromotionSignStatus promotionSignStatus,
                                         Long promotionID, String promotionName, PromotionCouponStatus promotionCouponStatus,
                                         int pageIndex, int pageSize, PromotionRefundStatus promotionRefundStatus, int organizer, String organizerName) {
        Criteria criteria = getFilter(mallID, startTime, endTime, orderNo, mobile, promotionPayChannel, promotionOrderStatus, 
                                     promotionSignStatus, promotionID, promotionName, promotionCouponStatus, promotionRefundStatus, organizer, organizerName);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("CreateTime")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallID, LocalDateTime startTime, LocalDateTime endTime, String orderNo, String mobile,
                        PayChannel promotionPayChannel, PromotionOrderStatus promotionOrderStatus, PromotionSignStatus promotionSignStatus,
                        Long promotionID, String promotionName, PromotionCouponStatus promotionCouponStatus, PromotionRefundStatus promotionRefundStatus,
                        int organizer, String organizerName) {
        Criteria criteria = getFilter(mallID, startTime, endTime, orderNo, mobile, promotionPayChannel, promotionOrderStatus,
                                     promotionSignStatus, promotionID, promotionName, promotionCouponStatus, promotionRefundStatus, organizer, organizerName);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getFilter(Long mallID, LocalDateTime startTime, LocalDateTime endTime, String orderNo, String mobile,
                              PayChannel promotionPayChannel, PromotionOrderStatus promotionOrderStatus, PromotionSignStatus promotionSignStatus,
                              Long promotionID, String promotionName, PromotionCouponStatus promotionCouponStatus, PromotionRefundStatus promotionRefundStatus,
                              int organizer, String organizerName) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (mallID != null) {
            criteriaList.add(Criteria.where("MallID").is(mallID));
        }
        if (startTime != null) {
            criteriaList.add(Criteria.where("CreateTime").gte(startTime));
        }
        if (endTime != null) {
            criteriaList.add(Criteria.where("CreateTime").lte(endTime.plusDays(1)));
        }
        if (orderNo != null && !orderNo.isEmpty()) {
            criteriaList.add(new Criteria().orOperator(
                    Criteria.where("OrderNo").is(orderNo),
                    Criteria.where("ParentOrderNo").is(orderNo)
            ));
        }
        if (mobile != null && !mobile.isEmpty()) {
            criteriaList.add(Criteria.where("Mobile").is(mobile));
        }
        if (promotionPayChannel != null) {
            criteriaList.add(Criteria.where("PayChannel").is(promotionPayChannel.getValue()));
        }
        if (promotionOrderStatus != null) {
            criteriaList.add(Criteria.where("OrderStatus").is(promotionOrderStatus.getValue()));
        }
        if (promotionSignStatus != null) {
            criteriaList.add(Criteria.where("SignStatus").is(promotionSignStatus.getValue()));
        }
        if (promotionID != null) {
            criteriaList.add(Criteria.where("PromotionID").is(promotionID));
        }
        if (promotionName != null && !promotionName.isEmpty()) {
            criteriaList.add(Criteria.where("PromotionName").is(promotionName));
        }
        if (promotionCouponStatus != null) {
            criteriaList.add(Criteria.where("CouponStatus").is(promotionCouponStatus.getValue()));
        }
        if (promotionRefundStatus != null) {
            criteriaList.add(Criteria.where("RefundStatus").is(promotionRefundStatus.getValue()));
        }
        if (organizer > 0) {
            if (organizer == 1) {
                criteriaList.add(Criteria.where("IsMerchantCreation").ne(true));
            } else if (organizer == 2) {
                criteriaList.add(Criteria.where("IsMerchantCreation").is(true));
            }
        }
        if (organizerName != null && !organizerName.isEmpty()) {
            criteriaList.add(new Criteria().orOperator(
                    Criteria.where("ShopName").regex(organizerName),
                    Criteria.where("MallName").regex(organizerName)
            ));
        }
        criteriaList.add(Criteria.where("IsShow").ne(2));
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    /**
     * 根据父类订单查询已退订的子订单数量
     */
    public long getResetOrderCount(String parentOrderNo) {
        Criteria criteria = Criteria.where("ParentOrderNo").is(parentOrderNo)
                .and("SignStatus").is(PromotionSignStatus.SignFaile.getValue())
                .and("OrderStatus").is(PromotionOrderStatus.AuditFaile.getValue());
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 根据订单号查询数据
     */
    public PromotionOrder getOrderByOrderNo(String orderNo) {
        Criteria criteria = Criteria.where("OrderNo").is(orderNo);
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 把待审核状态改为未退款
     */
    public PromotionOrder modifyAuditRefundStatus(Long orderId, String reason) {
        Criteria criteria = Criteria.where("ID").is(orderId)
                .and("RefundStatus").is(PromotionRefundStatus.RefundAudit.getValue());
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("RefundStatus", PromotionRefundStatus.NotRefund.getValue());
        update.set("IsRefundRejection", true);
        update.set("RefundReason", reason);
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 把待审核状态改为退款中
     */
    public PromotionOrder auditSuccess(Long orderId, String refundTaskNo) {
        Criteria criteria = Criteria.where("ID").is(orderId)
                .and("RefundStatus").is(PromotionRefundStatus.RefundAudit.getValue());
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("RefundStatus", PromotionRefundStatus.Refunding.getValue());
        update.set("RefundTaskNo", refundTaskNo);
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 把待退款状态改为退款中
     */
    public PromotionOrder modifyRefundStatus(Long orderId, String refundTaskNo) {
        Criteria criteria = Criteria.where("ID").is(orderId)
                .and("RefundStatus").is(PromotionRefundStatus.NotRefund.getValue());
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("RefundStatus", PromotionRefundStatus.Refunding.getValue());
        update.set("RefundTaskNo", refundTaskNo);
        update.set("RefundApplyTime", LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 修改订单的手动审核通过时间
     */
    public void modifyOrderAuditTime(Long orderID) {
        Criteria criteria = Criteria.where("ID").is(orderID);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("SignAuditPassTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 修改用户数据
     */
    public void updateUserID(Long oldUserID, Long newUserID) {
        Criteria criteria = Criteria.where("UserID").is(oldUserID);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("UserID", newUserID);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    public PromotionOrder findByOrderNo(String orderNo) {
        Criteria criteria = Criteria.where("OrderNo").is(orderNo);
        return get(Query.query(criteria));
    }
}
