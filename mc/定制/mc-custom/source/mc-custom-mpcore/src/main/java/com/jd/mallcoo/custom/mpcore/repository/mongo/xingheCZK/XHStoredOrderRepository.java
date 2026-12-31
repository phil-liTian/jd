package com.jd.mallcoo.custom.mpcore.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.xingheCZK.GetShoppingCardOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.UserEnergyResponse;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.ShoppingCardOrderResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

@Repository
public class XHStoredOrderRepository extends BaseIDRepository<XHStoredOrder> {


    public XHStoredOrder getStoredCardOrderByID(long id) {
        /**
         * 根据id查询配置信息
         */
        XHStoredOrder entity = XHStoredOrder.CreateEntity(XHStoredOrder.class);
        entity.setId(id);
        return queryById(entity);

    }

    public XHStoredOrder getStoredCardOrderByOrderNo(long mid,String orderNo) {
        var where= Criteria.where(DBConsts.MAll_ID).is(mid).and(DBConsts.IS_DEL)
                .ne(true).and("OrderNo").is(orderNo);
        var query=new Query(where);
        return mongoTemplate.findOne(query, XHStoredOrder.class);
    }


    public Pager<ShoppingCardOrderResponse> qryStoredCardOrderListPage(GetShoppingCardOrderListRequest req, boolean isAllCount) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }
        if (StringUtils.isNotEmpty(req.getOrderNo())) {
            criteria.and("OrderNo").is(req.getOrderNo());
        }

        if (req.getOrderStatus() != null && req.getOrderStatus() > 0) {
            /**
             * 订单状态  【支付状态  0,待支付 ； 1,超时取消 ； 2,缴费失败 ； 3,缴费成功 ；4,制卡失败已退款;5，退款成功能; 6,退款失败】
             * 0：全部
             * 1：已完成
             * 2：待支付
             * 3：已取消
             * 4：制卡中
             */
            switch (req.getOrderStatus()){
                case 1:
                    criteria.and("OrderStatus").is(3);
                    break;
                case 2:
                    criteria.and("OrderStatus").is(0);
                    break;
                case 3:
                    criteria.and("OrderStatus").in(new ArrayList<>() {{
                        add(1);
                        add(2);
//                        add(4);
                        add(5);
                        add(6);
                    }});
                    break;
                case 4:
                    criteria.and("OrderStatus").is(4);
                    break;
            }
        }

//        区分 购卡订单、充值订单
        if (req.getCardType() != null) {
            criteria.and("CardType").is(req.getCardType());
        }
        if(req.getCardActivityID() != null){
            criteria.and("CardActivityID").is(req.getCardActivityID());
        }

        Criteria endTime = new Criteria();
        if (req.getTimeStart() != null) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("CreateTime").gte(req.getTimeStart());
        }
        Criteria startTime = new Criteria();
        if (req.getTimeEnd() != null) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("CreateTime").lte(req.getTimeEnd());
        }
        criteria.andOperator(endTime, startTime);

        if (isAllCount){
            long totalCount = count(criteria);
            List<ShoppingCardOrderResponse> dto = new ArrayList<>();
            return new Pager<>(0, 0, totalCount, dto);
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, ShoppingCardOrderResponse.class);
    }



    public XHStoredOrder changeOrderStatus(long id, Integer status, ConciseOperateLog log)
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
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,XHStoredOrder.class);
    }



}
