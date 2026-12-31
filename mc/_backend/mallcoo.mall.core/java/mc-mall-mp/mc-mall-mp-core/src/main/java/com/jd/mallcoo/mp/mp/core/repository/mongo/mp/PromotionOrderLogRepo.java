package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionOrderLog;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 活动订单日志 Repository
 * 对应 .NET: PromotionOrderLogRepo
 */
@Repository
public class PromotionOrderLogRepo extends SPMallBaseRepository<PromotionOrderLog, String> {

    public List<PromotionOrderLog> getList(String orderNo) {
        Criteria criteria = Criteria.where("OrderNo").is(orderNo);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.asc("ID")));
        return getMongoTemplate().find(query, getEntityClass());
    }
}
