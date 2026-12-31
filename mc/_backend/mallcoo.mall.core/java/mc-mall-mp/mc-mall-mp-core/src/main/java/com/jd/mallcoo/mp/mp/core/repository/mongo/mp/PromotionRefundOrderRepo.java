package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.PayChannel;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionOrder;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionRefundOrder;
import org.springframework.data.domain.Sort;
import com.jd.mallcoo.mp.common.enums.promotion.*;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.UUID;

/**
 * 退款单 Repository
 * 对应 .NET: PromotionRefundOrderRepo
 */
@Repository
public class PromotionRefundOrderRepo extends SPMallBaseRepository<PromotionRefundOrder, Long> {

    /**
     * 增加退单日志
     */
    public void insertRefundOrder(Promotion promotion, PromotionOrder order) {
        PromotionRefundOrder refundOrder = new PromotionRefundOrder();
        refundOrder.setMallID(promotion.getMallID());
        refundOrder.setOrderID(order.getId());
        refundOrder.setRefundOrderNo(UUID.randomUUID().toString().replace("-", "").substring(0, 32));
        refundOrder.setPromotionID(promotion.getId());
        refundOrder.setPromotionName(promotion.getName());
        refundOrder.setSessionID(order.getSessionID());
        refundOrder.setUserID(order.getUserID());
        refundOrder.setUserName(order.getUserName());
        refundOrder.setMobile(order.getMobile());
        refundOrder.setBonus(order.getBonus());
        refundOrder.setAmount(order.getAmount());
        refundOrder.setPayType(order.getPayType());
        refundOrder.setRefundOrderStatus(PromotionRefundOrderStatus.Refunding.getValue());
        if (order.getPayType() == PromotionPayType.AllBonus.getValue() || order.getPayType() == PromotionPayType.Mixed.getValue()) {
            refundOrder.setBonusStatus(PromotionBonusStatus.None.getValue());
        }
        if (order.getPayType() == PromotionPayType.AllMoney.getValue() || order.getPayType() == PromotionPayType.Mixed.getValue()) {
            refundOrder.setRefundStatus(PromotionPayState.Refunding.getValue());
        }
        insert(refundOrder);
    }

    public List<PromotionRefundOrder> getList(Long mallID, LocalDateTime startTime, LocalDateTime endTime, String refundOrderNo, String mobile,
                                              PayChannel promotionPayChannel, PromotionRefundOrderStatus promotionRefundOrderStatus,
                                              PromotionSignStatus promotionSignStatus, Long promotionID, String promotionName,
                                              String orderNo, String selType, int pageIndex, int pageSize, int organizer, String organizerName) {
        Criteria criteria = getFilter(mallID, startTime, endTime, refundOrderNo, mobile, promotionPayChannel, promotionRefundOrderStatus,
                                     promotionSignStatus, promotionID, promotionName, orderNo, selType, organizer, organizerName);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("CreateTime")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallID, LocalDateTime startTime, LocalDateTime endTime, String refundOrderNo, String mobile,
                        PayChannel promotionPayChannel, PromotionRefundOrderStatus promotionRefundOrderStatus, 
                        PromotionSignStatus promotionSignStatus, Long promotionID, String promotionName,
                        String orderNo, String selType, int organizer, String organizerName) {
        Criteria criteria = getFilter(mallID, startTime, endTime, refundOrderNo, mobile, promotionPayChannel, promotionRefundOrderStatus,
                                     promotionSignStatus, promotionID, promotionName, orderNo, selType, organizer, organizerName);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getFilter(Long mallID, LocalDateTime startTime, LocalDateTime endTime, String refundOrderNo, String mobile,
                              PayChannel promotionPayChannel, PromotionRefundOrderStatus promotionRefundOrderStatus,
                              PromotionSignStatus promotionSignStatus, Long promotionID, String promotionName,
                              String orderNo, String selType, int organizer, String organizerName) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("IsRefundStock").ne(true));
        if (mallID != null) {
            criteriaList.add(Criteria.where("MallID").is(mallID));
        }
        if (promotionID != null) {
            criteriaList.add(Criteria.where("PromotionID").is(promotionID));
        }
        if (refundOrderNo != null && !refundOrderNo.isEmpty()) {
            criteriaList.add(Criteria.where("RefundOrderNo").is(refundOrderNo));
        }
        if (orderNo != null && !orderNo.isEmpty()) {
            criteriaList.add(Criteria.where("OrderNo").is(orderNo));
        }
        if (startTime != null) {
            criteriaList.add(Criteria.where("CreateTime").gte(startTime));
        }
        if (endTime != null) {
            criteriaList.add(Criteria.where("CreateTime").lte(endTime.plusDays(1)));
        }
        if (mobile != null && !mobile.isEmpty()) {
            criteriaList.add(Criteria.where("Mobile").is(mobile));
        }
        if (promotionRefundOrderStatus != null) {
            criteriaList.add(Criteria.where("RefundOrderStatus").is(promotionRefundOrderStatus.getValue()));
        }
        if (promotionName != null && !promotionName.isEmpty()) {
            criteriaList.add(Criteria.where("PromotionName").is(promotionName));
        }
        if (promotionRefundOrderStatus != null && promotionRefundOrderStatus == PromotionRefundOrderStatus.RefundFaile) {
            if ("1".equals(selType)) {
                criteriaList.add(Criteria.where("RefundStatus").is(PromotionPayState.RefundFaile.getValue()));
            } else if ("2".equals(selType)) {
                criteriaList.add(Criteria.where("BonusStatus").is(PromotionBonusStatus.ReturnFaile.getCode()));
            }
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
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    public PromotionRefundOrder getByOrderID(Long mallID, Long orderID) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("OrderID").is(orderID);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("ID")));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 审核通过 -- 待审核改为待退款
     */
    public PromotionRefundOrder auditSuccess(Long refundId, Long mallID) {
        Criteria criteria = Criteria.where("ID").is(refundId)
                .and("MallID").is(mallID)
                .and("RefundOrderStatus").is(PromotionRefundOrderStatus.RefundAudit.getCode());
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("RefundOrderStatus", PromotionRefundOrderStatus.RefundAuditing.getCode());
        update.set("RefundAuditPassTime", LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 审核不通过 -- 待审核改为退款审核驳回
     */
    public PromotionRefundOrder modifyAuditStatus(Long refundId, Long mallID, String reason) {
        Criteria criteria = Criteria.where("ID").is(refundId)
                .and("MallID").is(mallID)
                .and("RefundOrderStatus").is(PromotionRefundOrderStatus.RefundAudit.getValue());
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("RefundOrderStatus", PromotionRefundOrderStatus.RefundAuditReject.getValue());
        update.set("Desc", reason);
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }
}
