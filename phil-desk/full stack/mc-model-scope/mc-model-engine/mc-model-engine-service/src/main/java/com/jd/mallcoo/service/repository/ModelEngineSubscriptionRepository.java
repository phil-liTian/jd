package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.common.enums.model.SubscriptionStatusEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineSubscription;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 订阅仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEngineSubscriptionRepository extends BaseRepository<ModelEngineSubscription, Long> {

    /** 按 mallId 查询生效订阅 */
    public ModelEngineSubscription getEffectiveByMallId(Long mallId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("mall_id").is(mallId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        return super.get(query);
    }
}
