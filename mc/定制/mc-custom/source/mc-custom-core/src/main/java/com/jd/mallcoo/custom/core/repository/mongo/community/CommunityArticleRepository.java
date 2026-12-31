package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityArticle;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Repository
public class CommunityArticleRepository extends BaseIDRepository<CommunityArticle> {
    /**
     * 根据ID获取塘详情
     * @return
     */
    public CommunityArticle getCommunityArticleById(long mallId, long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and(DBConsts.ID).is(id);
        return  mongoTemplate.findOne(new Query(where),CommunityArticle.class);
    }

    /**
     * 获取草稿帖子
     * @return
     */
    public  CommunityArticle getDraftArticle(long mallId,long UserId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(UserId)
                .and(DBConsts.IS_DEL).ne(true).and("Status").is(-3);
        return  mongoTemplate.findOne(new Query(where),CommunityArticle.class);
    }

    /**
     * 操作
     * @return
     */
    public CommunityArticle updateStatus(long mallId,long id, int status, OperateLog log){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set("Status", status);
        update.push("Logs", log);
        update.set("ManualLog", log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, CommunityArticle.class);
    }

    /**
     * 操作
     * @return
     */
    public long batchCancelTopping(long mallId,long circleId,long id, OperateLog log){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("CircleInfo.Id").is(circleId)
                .and(DBConsts.ID).ne(id)
                .and("Status").is(2)
                .and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set("Status", 1);
        update.push("Logs", log);
        update.set("ManualLog", log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.updateMulti(new Query(where),update,CommunityArticle.class).getModifiedCount();
    }

    /**
     * 更新帖子点赞量，阅读量，分享量，收藏量
     * @param id
     * @param count
     * @return
     */
    public CommunityArticle updateCount(long id, long count,String field){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc(field,count);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        return  mongoTemplate.findAndModify(new Query(where),update,options, CommunityArticle.class);
    }
    /**
     * 根据ID获取塘详情
     * @return
     */
    public List<Long> getArticleIdsByUserId(long mallId, long userId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and("UserId").is(userId);
        var query=new Query(where);
        query.fields().include(DBConsts.ID);
        var list=  mongoTemplate.find(query,CommunityArticle.class);
        if(CollectionUtils.isEmpty(list)){
            return  new ArrayList<>();
        }
        return list.stream().map(CommunityArticle::getId).collect(Collectors.toList());
    }

    /**
     * 根据塘ID获取帖IDs
     * @return
     */
    public List<Long> getArticleIdsByCircleId(long circleId){
        var where= Criteria.where
                (DBConsts.IS_DEL).ne(true).and("CircleInfo.Id").is(circleId)
                .and("Status").in(1,2);
        var query=new Query(where);
        query.fields().include(DBConsts.ID);
        var list=  mongoTemplate.find(query,CommunityArticle.class);
        if(CollectionUtils.isEmpty(list)){
            return  new ArrayList<>();
        }
        return list.stream().map(CommunityArticle::getId).collect(Collectors.toList());
    }

    /**
     * 根据塘ID获取帖IDs
     * @return
     */
    public List<Long> getArticleIdsByChannelId(long channelId){
        var where= Criteria.where
                (DBConsts.IS_DEL).ne(true).and("ChannelId").is(channelId)
                .and("Status").in(1,2);
        var query=new Query(where);
        query.fields().include(DBConsts.ID);
        var list=  mongoTemplate.find(query,CommunityArticle.class);
        if(CollectionUtils.isEmpty(list)){
            return  new ArrayList<>();
        }
        return list.stream().map(CommunityArticle::getId).collect(Collectors.toList());
    }

    /**
     * 根据塘ID获取帖IDs
     * @return
     */
    public List<Long> getArticleIdsByTopicId(long topicId){
        var where= Criteria.where
                (DBConsts.IS_DEL).ne(true).and("Topics").elemMatch(Criteria.where("Id").is(topicId))
                .and("Status").in(1,2);
        var query=new Query(where);
        query.fields().include(DBConsts.ID);
        var list=  mongoTemplate.find(query,CommunityArticle.class);
        if(CollectionUtils.isEmpty(list)){
            return  new ArrayList<>();
        }
        return list.stream().map(CommunityArticle::getId).collect(Collectors.toList());
    }
    /**
     * 更新帖用户信息
     */
    public void updateArticleUserData(CommunityArticle article)
    {
        var where = Criteria.where(DBConsts.ID).is(article.getId());
        Update update = new Update();
        update.set("NickName",article.getNickName());
        update.set("Avatar",article.getAvatar());
        update.set("UpdateUserInfoTime", LocalDateTime.now());
        mongoTemplate.findAndModify(new Query(where),update,CommunityArticle.class);
    }

    /**
     * 删除草稿
     */
    public void deleteDraft(long mallId,long userId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and(DBConsts.STATUS).is(-3);
        Update update = new Update();
        update.inc(DBConsts.STATUS,-4);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateMulti(new Query(where),update, CommunityArticle.class);
    }

    /**
     * 编辑文章内容
     * @return
     */
    public CommunityArticle updateArticle(CommunityArticle article){
        var where = Criteria.where(DBConsts.MAll_ID).is(article.getMallid()).and(DBConsts.ID).is(article.getId());
        Update update = new Update();
        update.set("UpdateArticleTime", LocalDateTime.now());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var  operateLog = new OperateLog(article.getUserId(), article.getNickName(), LocalDateTime.now(), "编辑文章");
        update.push("Logs", operateLog);
        update.set("ManualLog", operateLog);
        update.set("Title",article.getTitle());
        update.set("Content",article.getContent());
        update.set("Pictures",article.getPictures());
        update.set("Topics",article.getTopics());
        update.set("ExternalLinks",article.getExternalLinks());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, CommunityArticle.class);
    }

    //region 刷数据
    public long brushRefreshChannel(long tagId,long channelId,String channelName)
    {
        var where = Criteria.where("TagInfo.Id").is(tagId);
        Update update = new Update();
        update.set("ChannelId",channelId);
        update.set("ChannelName",channelName);
        return mongoTemplate.updateMulti(new Query(where),update, CommunityArticle.class).getModifiedCount();
    }

    /**
     * 根据塘获取频道
     * @return
     */
    public List<CommunityArticle> getChannelsAndTopicsByCircleId(long circleId){
        var where= Criteria.where("CircleInfo.Id").is(circleId)
                .and(DBConsts.IS_DEL).ne(true).and("Status").in(1,2,0,-1,-2);
        var query=new Query(where);
        query.fields().include("ChannelId");
        query.fields().include("ChannelName");
        query.fields().include("Topics");
        query.fields().include(DBConsts.MAll_ID);
        return mongoTemplate.find(query, CommunityArticle.class);
    }

    /**
     * 更新帖子数据
     * @return
     */
    public CommunityArticle updateArticleCountData(long id,
                                                     long likeCount,
                                                     long collectionCount,
                                                     long shareCount,
                                                     long readCount,
                                                     long commentCount){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("LikeCount",likeCount);
        update.set("CollectionCount",collectionCount);
        update.set("ShareCount",shareCount);
        update.set("ReadCount",readCount);
        update.set("CommentCount",commentCount);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        var user= mongoTemplate.findAndModify(new Query(where),update,options,
                CommunityArticle.class);
        return  user;
    }
    //endregion

    //region 定时程序
    /**
     * 分页获取哟防护信息
     * @param pageIndex
     * @param pageSize
     * @return
     */
    public List<CommunityArticle> getCommunityArticleIds(int pageIndex, int pageSize,long mallId){
        var where=Criteria.where(DBConsts.IS_DEL).ne(true).and("Status").in(1,2,0,-1).and(DBConsts.MAll_ID).is(mallId);
        var query=new Query(where);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        query.fields().include(DBConsts.ID);
        query.fields().include(DBConsts.MAll_ID);
        return mongoTemplate.find(query, CommunityArticle.class);
    }

    /**
     *
     * 更新热力值
     * @return
     */
    public CommunityArticle updateThermalValue(long mallId,long id,long thermalValue,
                                               long yearThermalValue,long monthlyThermalValue,long sevenDaysThermalValue,
                                               long threeDaysThermalValue,long twoDaysThermalValue,long oneDayThermalValue){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("ThermalValue", thermalValue);
        update.set("YearThermalValue", yearThermalValue);
        update.set("MonthlyThermalValue", monthlyThermalValue);
        update.set("SevenDaysThermalValue",sevenDaysThermalValue);
        update.set("ThreeDaysThermalValue",threeDaysThermalValue);
        update.set("TwoDaysThermalValue",twoDaysThermalValue);
        update.set("OneDayThermalValue",oneDayThermalValue);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, CommunityArticle.class);
    }

    /**
     * 获取热力值
     * @return
     */
    public List<CommunityArticle> getArticlesThermalValue(long mallId,Long circleId,Long channelId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId);
        if(circleId!=null&&circleId>0){
            where=where.and("CircleInfo.Id").is(circleId);
        }
        if(channelId!=null&&channelId>0){
            where=where.and("ChannelId").is(channelId);
        }
        Query query=new Query(where);
        query.fields().include("ThermalValue","YearThermalValue","MonthlyThermalValue","SevenDaysThermalValue"
                ,"ThreeDaysThermalValue","TwoDaysThermalValue","OneDayThermalValue");
        return mongoTemplate.find(new Query(where),CommunityArticle.class);
    }
    //endregion
    //region 用于推荐

    /**
     * 用户推荐
     * @param mallId
     * @param circleIds
     * @param sortName
     * @return
     */
    public CommunityArticle getRecommendArticle(long mallId,List<Long> circleIds,List<Long> ignoreIds,Long channelId,
                                                List<Long> topicIds,Sort.Direction direction,String sortName){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId) .and("Status").in(1, 2);
        if(!CollectionUtils.isEmpty(circleIds)){
            where=where.and("CircleInfo.Id").in(circleIds);
        }
        if(!CollectionUtils.isEmpty(ignoreIds)){
            where=where.and(DBConsts.ID).nin(ignoreIds);
        }
        if(channelId!=null&&channelId>0){
            where=where.and("ChannelId").is(channelId);
        }
        if(!CollectionUtils.isEmpty(topicIds)){
            where=where.and("Topics").elemMatch(Criteria.where("Id").in(topicIds));
        }
        Query query=new Query(where);
        query.with(Sort.by(direction, sortName));
        return mongoTemplate.findOne(new Query(where),CommunityArticle.class);
    }

    /**
     * 获取所有帖
     * 只包含创建时间和id字段
     * @return
     */
    public List<CommunityArticle> getCommunityArticleList(){
        var where = Criteria.where(DBConsts.IS_DEL).ne(true);
       var query= new Query(where);
        query.fields().include(DBConsts.ID);
        query.fields().include(DBConsts.CREATE_TIME);
        return mongoTemplate.find(new Query(where),CommunityArticle.class);
    }

    /**
     * 更新UpdateArticleTime字段的值
     * @return
     */
    public CommunityArticle updateFieldUpdateArticleTime(long id,LocalDateTime updateArticleTime){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("UpdateArticleTime", updateArticleTime);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, CommunityArticle.class);
    }
    //endregion
}
