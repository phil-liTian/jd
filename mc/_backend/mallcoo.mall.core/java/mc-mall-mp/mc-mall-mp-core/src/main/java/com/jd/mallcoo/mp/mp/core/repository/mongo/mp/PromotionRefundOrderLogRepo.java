package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionOrder;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionRefundOrder;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionRefundOrderLog;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionBonusStatus;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionPayState;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionPayType;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionRefundOrderStatus;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 退款单日志 Repository
 * 对应 .NET: PromotionRefundOrderLogRepo
 */
@Repository
public class PromotionRefundOrderLogRepo extends SPMallBaseRepository<PromotionRefundOrderLog, String> {

    public List<PromotionRefundOrderLog> getList(String refundOrderNo) {
        Criteria criteria = Criteria.where("RefundOrderNo").is(refundOrderNo);
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 增加退单日志
     */
    public void insertRefundLog(Promotion promotion, PromotionOrder order, PromotionRefundOrder refundOrder) {
        PromotionRefundOrderLog refundOrderLog = new PromotionRefundOrderLog();
        refundOrderLog.setRefundOrderID(refundOrder.getId());
        refundOrderLog.setMallID(promotion.getMallID());
        refundOrderLog.setRefundOrderNo(refundOrder.getRefundOrderNo());
        refundOrderLog.setPromotionID(promotion.getId());
        refundOrderLog.setPromotionName(promotion.getName());
        refundOrderLog.setSessionID(order.getSessionID());
        refundOrderLog.setUserID(order.getUserID());
        refundOrderLog.setRefundOrderStatusOld(PromotionRefundOrderStatus.Refunding.getValue());
        if (order.getPayType() == PromotionPayType.AllBonus.getValue() || order.getPayType() == PromotionPayType.Mixed.getValue()) {
            refundOrderLog.setBonusStatusNew(PromotionBonusStatus.None.getValue());
        }
        if (order.getPayType() == PromotionPayType.AllMoney.getValue() || order.getPayType() == PromotionPayType.Mixed.getValue()) {
            refundOrderLog.setRefundStatusNew(PromotionPayState.Refunding.getValue());
        }
        insert(refundOrderLog);
    }
}
