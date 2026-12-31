package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityArticle;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityLabel;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityRecommendArticle;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.List;

/**
 * @author liuxiaoqing
 * @date 2022-12-26
 * @description
 */
@Repository
public class CommunityRecommendArticleRepository extends BaseRepository<CommunityRecommendArticle>
{
    /**
     * 获取推荐和某个频道下的帖子
     * @return
     */
    public List<CommunityRecommendArticle> getRecommendArticle(long mallId,Long channelId)
    {
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId);
        if(channelId!=null&&channelId>0){
            where=where.and("ChannelId").is(channelId).and("RecommendedType").is(2);
        }else{
            where=where.and("RecommendedType").is(1);
        }
        Query query=new Query(where);
        query.with(Sort.by(Sort.Direction.DESC, "Rank"));
        return mongoTemplate.find(new Query(where),CommunityRecommendArticle.class);
    }
}
