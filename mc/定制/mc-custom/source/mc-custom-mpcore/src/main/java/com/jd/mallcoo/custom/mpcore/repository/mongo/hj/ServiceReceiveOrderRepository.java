package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.GetReceiveServiceItemInfoRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.GetReceiveServiceItemOrderRequest;
import com.jd.mallcoo.custom.mp.contract.response.huiju.ReceiveServiceItemResponse;
import com.jd.mallcoo.custom.mp.contract.response.huiju.ReceiveServiceOrderResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJServiceReceiveOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class ServiceReceiveOrderRepository extends BaseIDRepository<HJServiceReceiveOrder> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public HJServiceReceiveOrder getServiceReceiveOrderByID(long id) {
        /**
         * 根据id查询配置信息
         */
        HJServiceReceiveOrder entity = HJServiceReceiveOrder.CreateEntity(HJServiceReceiveOrder.class);
        entity.setId(id);
        return queryById(entity);
    }


    public Pager<ReceiveServiceOrderResponse> qryReceiveItemOrderListPage(GetReceiveServiceItemOrderRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if ( req.getType() != null && req.getType() > 0) {
            criteria.and("Type").is(req.getType());
        }
        if (req.getOrderStatus() != null && req.getOrderStatus() > 0) {
            criteria.and("OrderStatus").is(req.getOrderStatus());
        }
        if (StringUtils.isNotEmpty(req.getTitle())) {
            criteria.and("ItemName").regex(".*" + req.getTitle() + ".*");
        }
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }

        Criteria endTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getTimeStart())) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("PayTime").gte(DateTimeUtil.parse(req.getTimeStart()));
        }
        Criteria startTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getTimeEnd())) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("PayTime").lte(DateTimeUtil.parse(req.getTimeEnd()));
        }
        criteria.andOperator(endTime, startTime);

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, ReceiveServiceOrderResponse.class);
    }




}
