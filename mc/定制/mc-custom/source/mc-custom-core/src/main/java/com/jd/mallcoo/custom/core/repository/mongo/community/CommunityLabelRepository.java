package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityLabel;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing
 * @date 2022-12-25
 * @description
 */
@Repository
public class CommunityLabelRepository extends BaseRepository<CommunityLabel> {
    /**
     * 根据ID获取塘详情
     * @return
     */
    public CommunityLabel getCommunityLabelById(long mallId, long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and(DBConsts.ID).is(id);
        return  mongoTemplate.findOne(new Query(where),CommunityLabel.class);
    }
}
