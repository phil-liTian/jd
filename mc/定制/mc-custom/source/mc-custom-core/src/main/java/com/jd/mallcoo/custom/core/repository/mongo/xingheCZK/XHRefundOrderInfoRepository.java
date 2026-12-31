package com.jd.mallcoo.custom.core.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.jinguanghua.GetStoredCardOrderListRequest;
import com.jd.mallcoo.custom.contract.response.xingheCZK.GetShoppingCardOrderResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHPaymentOrderInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHRefundOrderInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Repository
public class XHRefundOrderInfoRepository extends BaseIDRepository<XHRefundOrderInfo> {

    /**
     * 查询 最近三小时内失败的订单
     * @return
     */
    public List<XHRefundOrderInfo> getRefundOrderFail(){

        Criteria criteria = Criteria.where("RefundStatus").is(3).and("RetryCount").lte(2);
        var nowTime= LocalDateTime.now();
        var startTime = nowTime.minusHours(3);
        criteria.and("CreateTime").gte(startTime).lte(nowTime);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, XHRefundOrderInfo.class);

    }

    public List<XHRefundOrderInfo> getRefundOrderFailByMallID(BaseMallIDRequest request){

        Criteria criteria = Criteria.where("RefundStatus").is(3).and(DBConsts.MAll_ID).is(request.getMallID());
        Query query = new Query(criteria);
        return mongoTemplate.find(query, XHRefundOrderInfo.class);

    }


    public List<XHRefundOrderInfo> getRefundOrderInfo(long mallID, String payOrderID, String refundOrderID, Long shopID){

        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID);
        if(StringUtils.isNotEmpty(payOrderID)){
            criteria.and("PayOrderID").is(payOrderID);
        }
        if(StringUtils.isNotEmpty(refundOrderID)){
            criteria.and("RefundOrderID").is(refundOrderID);
        }
        if(shopID != null && shopID != 0){
            criteria.and("ShopID").is(shopID);
        }
        Query query = new Query(criteria);
        return mongoTemplate.find(query, XHRefundOrderInfo.class);

    }

    public XHRefundOrderInfo changeRefundStatus(long id, Integer status, ConciseOperateLog log)
    {
        return changeRefundStatus(id, status, null, log);
    }

    public XHRefundOrderInfo changeRefundStatus(long id, Integer status, Integer retryCount, ConciseOperateLog log)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        if(status != null){
            update.set("RefundStatus", status);
        }
        if(retryCount != null){
            update.inc("RetryCount", 1);
        }
        if(log != null){
            update.push("Logs",log);
        }
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,XHRefundOrderInfo.class);
    }



}
