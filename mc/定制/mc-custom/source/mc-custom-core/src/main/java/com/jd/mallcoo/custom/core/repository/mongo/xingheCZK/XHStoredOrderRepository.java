package com.jd.mallcoo.custom.core.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.jinguanghua.GetStoredCardOrderListRequest;
import com.jd.mallcoo.custom.contract.response.xingheCZK.GetShoppingCardOrderResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.renheng.CommunityInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHRewardRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrder;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Repository
public class XHStoredOrderRepository extends BaseIDRepository<XHStoredOrder> {


    public Pager<GetShoppingCardOrderResponse> qryStoredCardOrderListPage(GetStoredCardOrderListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("UserID").is(req.getUserId());
        if (req.getOrderStatus() != null && req.getOrderStatus() > 0) {
            /**
             * 订单状态  【支付状态  0,待支付 ； 1,超时取消 ； 2,缴费失败 ； 3,缴费成功 ；4,制卡失败已退款(自动退款已屏蔽);5，退款成功能; 6,退款失败】
             * 0：全部
             * 1：已完成
             * 10：已完成 + 制卡中
             * 2：待支付
             * 3：已取消
             * 30：已取消 - 制卡中
             */
            switch (req.getOrderStatus()){
                case 1:
                    criteria.and("OrderStatus").is(3);
                    break;
                case 10:
                    criteria.and("OrderStatus").in(new ArrayList<>() {{
                        add(3);
                        add(4);//2023.2.7-制卡失败，作为制卡中状态，显示于已完成列表
                    }});
                    break;
                case 2:
                    criteria.and("OrderStatus").is(0);
                    break;
                case 3:
                    criteria.and("OrderStatus").in(new ArrayList<>() {{
                        add(1);
                        add(2);
                        add(4);
                        add(5);
                        add(6);
                    }});
                    break;
                case 30:
                    criteria.and("OrderStatus").in(new ArrayList<>() {{
                        add(1);
                        add(2);
                        add(5);
                        add(6);
                    }});
                    break;
            }
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetShoppingCardOrderResponse.class);
    }


    public XHStoredOrder changeOrderDeductionStatus(long id, Integer status)
    {
        return changeOrderDeductionStatusWithLogs(id, status, null);
    }


    public XHStoredOrder changeOrderDeductionStatusWithLogs(long id, Integer status, List<ConciseOperateLog> logs)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        if(status != null){
            update.set("DeductionStatus", status);
        }
        if(!CollectionUtils.isEmpty(logs)){
            update.push("Logs").each(logs.toArray());
        }
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,XHStoredOrder.class);

    }


    public XHStoredOrder changeStatus(long id, Integer orderStatus, Integer deductionStatus, ConciseOperateLog log)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        if(orderStatus != null){
            update.set("OrderStatus", orderStatus);
        }
        if(deductionStatus != null){
            update.set("DeductionStatus", deductionStatus);
        }
        if(log != null){
            update.push("Logs",log);
        }
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,XHStoredOrder.class);

    }

    public XHStoredOrder changeStatus(long id, Integer orderStatus, Integer deductionStatus, List<ConciseOperateLog> logs)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        if(orderStatus != null){
            update.set("OrderStatus", orderStatus);
        }
        if(deductionStatus != null){
            update.set("DeductionStatus", deductionStatus);
        }
        if(!CollectionUtils.isEmpty(logs)){
            update.push("Logs").each(logs.toArray());
        }
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,XHStoredOrder.class);

    }


    public XHStoredOrder changeOrderLogs(long id, List<ConciseOperateLog> logs)
    {
        return changeOrderStatusOrLog(id, null, null, logs);
    }

    public XHStoredOrder changeOrderStatus(long id, Integer status, ConciseOperateLog log)
    {
        return changeOrderStatusOrLog(id, status, log, null);
    }

    public XHStoredOrder changeOrderStatusOrLog(long id, Integer status, ConciseOperateLog log, List<ConciseOperateLog> logs)
    {

        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        if(status != null){
            update.set("OrderStatus", status);
        }
        if(log != null){
            update.push("Logs",log);
        }
        if(!CollectionUtils.isEmpty(logs)){
            update.push("Logs").each(logs.toArray());
        }
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,XHStoredOrder.class);

    }

    public XHStoredOrder changeRetryOrderStatus(long id, Integer status, ConciseOperateLog log)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        if(status != null){
            update.set("OrderStatus", status);
        }
        if(log != null){
            update.push("Logs",log);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,XHStoredOrder.class);
    }

    public void changeRetryTime(long id){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("RetryNum", 1);
        update.set("RetryTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, XHStoredOrder.class);
    }


    public List<XHStoredOrder> getOrderListByOrderNoList(List<String> orderNos){

        Criteria criteria = Criteria.where("OrderNo").in(orderNos);
        return mongoTemplate.find(new Query(criteria), XHStoredOrder.class);

    }


    public void initRetryNum(long id){
        Query query = new Query(Criteria.where(DBConsts.ID).is(id).orOperator(
                Criteria.where("RetryNum").exists(false),
                Criteria.where("RetryNum").is(null)
        ));
        Update update = new Update();
        update.set("RetryNum", 0);
        update.set("RetryTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, XHStoredOrder.class);
    }

    public boolean changeRewardStatus(long id, Integer rewardStatus){
        Query query = new Query(Criteria.where(DBConsts.ID).is(id));
        Update update = new Update();
        if(rewardStatus != null){
            update.set("RewardStatus", rewardStatus);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var updateResult = mongoTemplate.updateFirst(query, update, XHStoredOrder.class);
        return updateResult.getModifiedCount() > 0;

    }

}
