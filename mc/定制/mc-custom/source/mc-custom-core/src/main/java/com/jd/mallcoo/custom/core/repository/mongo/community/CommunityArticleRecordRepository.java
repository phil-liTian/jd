package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityArticleRecord;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Repository
public class CommunityArticleRecordRepository extends BaseIDRepository<CommunityArticleRecord> {
    /**
     * 判断是否订阅过
     * @param mallId
     * @param userId
     * @param articleId
     * @return
     */
    public boolean hasArticleRecord(long mallId, long userId,long articleId,int type){
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                    .and("UserId").is(userId)
                    .and(DBConsts.IS_DEL).ne(true)
                    .and("Type").is(type)
                    .and("ArticleId").is(articleId);
            return mongoTemplate.exists(new Query(where), CommunityArticleRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0,"操作失败");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 删除记录
     * @param record
     * @return
     */
    public CommunityArticleRecord deleteArticleRecord(CommunityArticleRecord record){
        var where= Criteria.where(DBConsts.MAll_ID).is(record.getMallid())
                .and("UserId").is(record.getUserId())
                .and(DBConsts.IS_DEL).ne(true)
                .and("Type").is(record.getType())
                .and("ArticleId").is(record.getArticleId());
        Update update = new Update();
        update.set(DBConsts.IS_DEL, true);
        update.set("CircleId", record.getCircleId());
        update.set("ArticleUserId", record.getArticleUserId());
        update.set("ChannelId", record.getChannelId());
        update.set("TopicIds", record.getTopicIds());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options,CommunityArticleRecord.class);
    }

    /**
     * 根据userId获取点赞收藏记录
     * @return
     */
    public List<CommunityArticleRecord> getArticleIdByUserId(long mallId,long userId,List<Long> articleIds,Integer type)
    {
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and(DBConsts.IS_DEL).ne(true);
        if(!CollectionUtils.isEmpty(articleIds)){
            where=where.and("ArticleId").in(articleIds);
        }
        if(type!=null){
            where=where.and("Type").is(type);
        }
        var query=new Query(where);
        query.fields().include("ArticleId");
        query.fields().include("Type");
        return mongoTemplate.find(query,CommunityArticleRecord.class);
    }
    /**
     *根据文章id列表和类型获取数量
     * @return
     */
    public long getCountByArticleIds(List<Long> articleIds,Integer type)
    {
        var where= Criteria.where
                (DBConsts.IS_DEL).ne(true).and("ArticleId").in(articleIds)
                .and("Type").is(type);
        var query=new Query(where);
        return mongoTemplate.count(query,CommunityArticleRecord.class);
    }

    /**
     * 根据文章id和类型以及时间获取数据
     * @return
     */
    public long getCountByArticleId(long articleId, Integer type,LocalDateTime startTime,LocalDateTime endTime)
    {
        var where= Criteria.where
                (DBConsts.IS_DEL).ne(true).and("ArticleId").is(articleId)
                .and("Type").is(type).and(DBConsts.CREATE_TIME).gte(startTime).lt(endTime);
        var query=new Query(where);
        return mongoTemplate.count(query,CommunityArticleRecord.class);
    }
}
