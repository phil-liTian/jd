package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenMemberQuest;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2022-09-05
 */
@Repository
public class GreenMemberQuestRepository extends BaseRepository<GreenMemberQuest> {
    /**
     * 获取商户型规则
     * @return
     */
    public GreenMemberQuest getMemberQuest(long mallId, long planId)
    {
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and("PlanId").is(planId).and("Status").is(1);
        return mongoTemplate.findOne(new Query(where), GreenMemberQuest.class);
    }
}
