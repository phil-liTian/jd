package com.jd.mallcoo.custom.core.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHPaymentOrderInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.AmountExchangeRule;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.math.BigDecimal;
import java.util.List;


@Repository
public class XHPaymentOrderInfoRepository extends BaseIDRepository<XHPaymentOrderInfo> {

    public XHPaymentOrderInfo getPayOrderInfoByOrderNo(long mallID, String orderNo){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID).and("OrderNo").is(orderNo);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, XHPaymentOrderInfo.class);
    }


    public List<XHPaymentOrderInfo> getPayOrderInfo(long mallID, String payOrderID){
        return getPayOrderInfo(mallID, payOrderID, null);
    }

    public List<XHPaymentOrderInfo> getPayOrderInfo(long mallID, String payOrderID, Long shopID){

        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID).and("PayOrderID").is(payOrderID);
        if(shopID != null){
            criteria.and("ShopID").is(shopID);
        }
        Query query = new Query(criteria);
        return mongoTemplate.find(query, XHPaymentOrderInfo.class);

    }

    public XHPaymentOrderInfo changePayStatus(Long mallID, String orderNo, Integer status, ConciseOperateLog log)
    {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID).and("OrderNo").gte(orderNo);
        Query query = new Query(criteria);
        Update update = new Update();
        if(status != null){
            update.set("Status", status);
        }
        if(log != null){
            update.push("Logs", log);
        }
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,XHPaymentOrderInfo.class);
    }


    public XHPaymentOrderInfo changePaymentOrder(long id, Long refundAmount, Boolean hasRefundable, ConciseOperateLog log)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("RefundableAmount").gte(refundAmount);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("RefundableAmount", -refundAmount);
        if(hasRefundable != null){
            update.set("HasRefundable", hasRefundable);
        }
        if(log != null){
            update.push("Logs", log);
        }
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,XHPaymentOrderInfo.class);
    }


}
