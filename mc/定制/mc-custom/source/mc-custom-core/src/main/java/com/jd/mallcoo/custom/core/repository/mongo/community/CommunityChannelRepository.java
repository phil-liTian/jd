package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityArticle;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityChannel;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityCircle;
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
 * @date 2022-12-01
 */
@Repository
public class CommunityChannelRepository extends BaseRepository<CommunityChannel> {
    /**
     * 根据ID获取塘详情
     * @return
     */
    public CommunityChannel getCommunityChannelById(long mallId, long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and(DBConsts.ID).is(id);
        return  mongoTemplate.findOne(new Query(where),CommunityChannel.class);
    }

    /**
     * 帖子点赞
     * @param id
     * @param count
     * @return
     */
    public CommunityChannel updateCount(long id, long count,String field){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc(field,count);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        return  mongoTemplate.findAndModify(new Query(where),update,options, CommunityChannel.class);
    }

    /**
     * 更新频道数据数据
     * @return
     */
    public CommunityChannel updateCommunityChannelData(long id,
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
        var communityChannel= mongoTemplate.findAndModify(new Query(where),update,options,
                CommunityChannel.class);
        return  communityChannel;
    }

    /**
     * 更新热力值
     * @return
     */
    public CommunityChannel updateThermalValue(long mallId, long id, long thermalValue,
                                               long yearThermalValue, long monthlyThermalValue,long sevenDaysThermalValue,
                                               long threeDaysThermalValue, long twoDaysThermalValue, long oneDayThermalValue){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("ThermalValue", thermalValue);
        update.set("YearThermalValue", yearThermalValue);
        update.set("MonthlyThermalValue", monthlyThermalValue);
        update.set("SevenDaysThermalValue", sevenDaysThermalValue);
        update.set("ThreeDaysThermalValue",threeDaysThermalValue);
        update.set("TwoDaysThermalValue",twoDaysThermalValue);
        update.set("OneDayThermalValue",oneDayThermalValue);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, CommunityChannel.class);
    }

    /**
     * 分页获取哟防护信息
     * @param pageIndex
     * @param pageSize
     * @return
     */
    public List<Long> getCommunityChannelList(long mallId, int pageIndex, int pageSize){
        var where=Criteria.where(DBConsts.IS_DEL).ne(true).and("Status").is(1)
                .and(DBConsts.MAll_ID).is(mallId);
        var query=new Query(where);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        query.fields().include(DBConsts.ID);
        return mongoTemplate.find(query, CommunityChannel.class).stream().map(CommunityChannel::getId).collect(Collectors.toList());
    }

    /**
     * 根据标签Id获取频道
     * @return
     */
    public List<Long> getChannelIdsByLabelIds(long mallId,List<Long> labelIds){
        var where=Criteria.where(DBConsts.IS_DEL).ne(true).and("Status").is(1)
                .and(DBConsts.MAll_ID).is(mallId).and("LabelId").in(labelIds);
        var query=new Query(where);
        query.fields().include(DBConsts.ID);
        return mongoTemplate.find(query, CommunityChannel.class).stream().map(CommunityChannel::getId).collect(Collectors.toList());
    }
}
