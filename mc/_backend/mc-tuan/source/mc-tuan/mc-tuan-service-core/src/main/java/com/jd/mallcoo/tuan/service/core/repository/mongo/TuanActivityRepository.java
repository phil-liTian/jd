package com.jd.mallcoo.tuan.service.core.repository.mongo;

import com.jd.mallcoo.tuan.service.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.pojo.mongo.TuanActivity;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class TuanActivityRepository extends TuanBaseRepository<TuanActivity, Long> {

    /**
     * 根据Ids获取营销活动列表
     * @param activityIds 活动ID列表
     * @param mallId 商城ID
     * @return 营销活动列表
     */
    public List<TuanActivity> doGetActivityListByIDs(List<Long> activityIds, Long mallId) {
        Criteria criteria = Criteria.where(MallId).is(mallId)
                .and(Status).is(BizStatusEnum.NORMAL.getCode());
        criteria = criteria.and(ID).in(activityIds);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return getList(query);
    }
}
