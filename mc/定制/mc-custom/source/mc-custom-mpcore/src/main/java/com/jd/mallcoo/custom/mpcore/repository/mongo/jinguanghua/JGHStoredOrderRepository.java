package com.jd.mallcoo.custom.mpcore.repository.mongo.jinguanghua;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.GetStoredCardListRequest;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.GetStoredCardOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.StoredCardOrderResponse;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.StoredCardResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityCircle;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJServiceReceiveOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredRefundOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;

@Repository
public class JGHStoredOrderRepository extends BaseIDRepository<JGHStoredOrder> {
    @Autowired
    private MongoTemplate mongoTemplate;


    public JGHStoredOrder getStoredCardOrderByID(long id) {
        /**
         * 根据id查询配置信息
         */
        JGHStoredOrder entity = JGHStoredOrder.CreateEntity(JGHStoredOrder.class);
        entity.setId(id);
        return queryById(entity);

    }

    public JGHStoredOrder getStoredCardOrderByOrderNo(long mid,String orderNo) {
        var where= Criteria.where(DBConsts.MAll_ID).is(mid).and(DBConsts.IS_DEL)
                .ne(true).and("OrderNo").is(orderNo);
        var query=new Query(where);
        return mongoTemplate.findOne(query, JGHStoredOrder.class);
    }


    public Pager<StoredCardOrderResponse> qryStoredCardOrderListPage(GetStoredCardOrderListRequest req) {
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

        if (req.getCardType() != null) {
            if(req.getCardType() == 0){
                criteria.and("CardType").ne(1);
            }else{
                criteria.and("CardType").is(req.getCardType());
            }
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

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, StoredCardOrderResponse.class);
    }

    /**
     * 审核通过
     * @param order
     * @return
     */
    public JGHStoredOrder refundAuditPass(JGHStoredOrder order) {
        Update update = new Update();
        update.set("Logs", order.getLogs());
        update.set("cardInfoList", order.getCardInfoList());

        Query query = new Query(Criteria.where(DBConsts.ID).is(order.getId())
                .and(DBConsts.IS_DEL).ne(true));
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, JGHStoredOrder.class);
    }
}
