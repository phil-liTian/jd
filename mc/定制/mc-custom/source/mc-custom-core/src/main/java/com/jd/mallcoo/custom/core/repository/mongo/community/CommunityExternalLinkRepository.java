package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityExternalLink;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Repository
public class CommunityExternalLinkRepository extends BaseRepository<CommunityExternalLink> {

    /**
     * 根据ids查询链接信息
     * @return
     */
    public List<CommunityExternalLink> getExternalLinkByIds(long mallId, List<Long> linkIds){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                //.and(DBConsts.IS_DEL).ne(true).and("Status").is(1)
                .and(DBConsts.ID).in(linkIds);
        var query=new Query(where);
       return mongoTemplate.find(query, CommunityExternalLink.class);
    }

}
