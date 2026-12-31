package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityChannel;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityCircle;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityTopic;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2022-12-03
 */
@Repository
public class CommunityTopicRepository extends BaseRepository<CommunityTopic> {

     public void  deleteTopic(List<Long> ids) {
         var where = Criteria.where(DBConsts.ID).in(ids);
         Update update = new Update();
         update.set("Status", -1);
         update.set("IsDel", false);
         update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
         mongoTemplate.updateMulti(new Query(where), update, CommunityTopic.class);
     }

    /**
     * 帖子点赞
     * @param ids
     * @param count
     * @return
     */
    public void updateCount(List<Long> ids, long count,String field){
        var where = Criteria.where(DBConsts.ID).in(ids);
        Update update = new Update();
        update.inc(field,count);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateMulti(new Query(where),update,CommunityTopic.class);
    }

    /**
     * 根据ID获取话题
     * @return
     */
    public CommunityTopic getCommunityTopicById(long mallId, long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and(DBConsts.ID).is(id);
        return  mongoTemplate.findOne(new Query(where),CommunityTopic.class);
    }

    /**
     * 根据IDs获取话题List
     * @return
     */
    public List<CommunityTopic> getCommunityTopicByIds(long mallId, List<Long> ids){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and(DBConsts.ID).in(ids);
        return  mongoTemplate.find(new Query(where),CommunityTopic.class);
    }

    /**
     * 更新话题数据数据
     * @return
     */
    public CommunityTopic updateCommunityTopicData(long id,
                                                       long articleCount,
                                                       long likeCount,
                                                       long collectionCount,
                                                       long shareCount,
                                                       long readCount,
                                                       long commentCount){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("ArticleCount",articleCount);
        update.set("LikeCount",likeCount);
        update.set("CollectionCount",collectionCount);
        update.set("ShareCount",shareCount);
        update.set("ReadCount",readCount);
        update.set("CommentCount",commentCount);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        var communityTopic= mongoTemplate.findAndModify(new Query(where),update,options,
                CommunityTopic.class);
        return  communityTopic;
    }


    /**
     * 根据标签Id获取频道
     * @return
     */
    public List<Long> getTopicIdsByLabelIds(long mallId,List<Long> labelIds){
        var where=Criteria.where(DBConsts.IS_DEL).ne(true).and("Status").is(1)
                .and(DBConsts.MAll_ID).is(mallId).and("LabelId").in(labelIds);
        var query=new Query(where);
        query.fields().include(DBConsts.ID);
        return mongoTemplate.find(query, CommunityTopic.class).stream().map(CommunityTopic::getId).collect(Collectors.toList());
    }
}

