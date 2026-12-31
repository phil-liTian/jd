package com.jd.mallcoo.custom.core.repository.mongo.xtd.styleinvitenew;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewActivity;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2022-11-17
 */
@Repository
public class InviteNewActivityRepository extends BaseRepository<InviteNewActivity> {
    /**
     * 获取项目详情
     * @param id
     * @param mallId
     * @return
     */
    public InviteNewActivity getActivity(long id, long mallId)
    {
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), InviteNewActivity.class);
    }
}
