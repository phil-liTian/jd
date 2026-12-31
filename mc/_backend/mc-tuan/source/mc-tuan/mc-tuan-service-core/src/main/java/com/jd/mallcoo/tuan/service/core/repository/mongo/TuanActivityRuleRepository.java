package com.jd.mallcoo.tuan.service.core.repository.mongo;

import com.jd.mallcoo.tuan.service.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.pojo.mongo.TuanActivityRule;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class TuanActivityRuleRepository extends TuanBaseRepository<TuanActivityRule, Long> {

    /**
     * 根据活动Ids获取营销规则列表
     *
     * @param mallId      商城ID
     * @param activityIds 活动ID列表
     * @return 营销规则列表
     */
    public List<TuanActivityRule> getActivityRuleByActivityIds(Long mallId, List<Long> activityIds) {
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("Status").is(BizStatusEnum.NORMAL.getCode());
        criteria = criteria.and("ActivityId").in(activityIds);
        Query query = new Query(criteria);
        return getList(query);
    }
}
