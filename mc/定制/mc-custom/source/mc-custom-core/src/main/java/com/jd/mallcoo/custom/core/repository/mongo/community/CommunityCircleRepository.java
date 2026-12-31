package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.dto.community.CommunityCircleDto;
import com.jd.mallcoo.custom.contract.dto.community.RecommendCircleDto;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityCircle;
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
public class CommunityCircleRepository extends BaseRepository<CommunityCircle> {
    /**
     * 判断当前用户名下是否有商家塘
     * @return
     */
    public  boolean getExistsShopCircleByUserId(long mallId,long userId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId).and("Type").is(2).and("Status").is(1)
                .and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.exists(new Query(where), CommunityCircle.class);
    }
    /**
     * 根据标签获取推荐塘
     * 用于注册流程
     * @return
     */
    public List<RecommendCircleDto> getCommunityCircle(long mallId, List<Long> tagIds){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and("Status").is(1);
        if(!CollectionUtils.isEmpty(tagIds)){
            where=where.and("TagInfo.Id").in(tagIds);
        }
        var query=new Query(where);
        query.with(Sort.by(Sort.Direction.DESC, "ThermalValue"));
        query.skip(0);
        query.limit(3);
        var list=mongoTemplate.find(query,CommunityCircle.class);
        if(CollectionUtils.isEmpty(list)){

            list=mongoTemplate.find(new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                    .and(DBConsts.IS_DEL).ne(true).and("Status").is(1))
                    .with(Sort.by(Sort.Direction.DESC, "ThermalValue")).skip(0).limit(3),CommunityCircle.class);
        }
        return ModelConverterUtil.toVos(list,RecommendCircleDto.class);
    }

    /**
     * 根据ID获取塘详情
     * @return
     */
    public CommunityCircle  getCommunityCircleById(long mallId,long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and(DBConsts.ID).is(id);
        return  mongoTemplate.findOne(new Query(where),CommunityCircle.class);
    }

    /**
     * 根据塘id获取塘
     * 用于注册流程
     * @return
     */
    public List<CommunityCircleDto> getCommunityCircleByCircleIds(long mallId, List<Long> circleIds){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and("Status").is(1).and(DBConsts.ID).in(circleIds);
        var query=new Query(where);
        query.with(Sort.by(Sort.Direction.DESC, "ThermalValue"));
        var list=mongoTemplate.find(query,CommunityCircle.class);
        if(CollectionUtils.isEmpty(list)){
            return new ArrayList<>();
        }
        sort2(list,circleIds);
        return ModelConverterUtil.toVos(list,CommunityCircleDto.class);
    }

    /**
     * 排序
     * @param circleList
     * @param circleIds
     */
    private void sort2(List<CommunityCircle> circleList, List<Long> circleIds) {
        circleList.sort(((o1, o2) -> {
            int io1 = circleIds.indexOf(o1.getId());
            int io2 = circleIds.indexOf(o2.getId());
            return io1 - io2;
        }));
    }
    /**
     *更新帖子点赞量，收藏量，分享量，阅读量，
     * @param id
     * @param count
     * @return
     */
    public CommunityCircle updateCount(long id, long count,String field){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc(field,count);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        return  mongoTemplate.findAndModify(new Query(where),update,options, CommunityCircle.class);
    }

    /**
     * 重算帖子点赞量，收藏量，分享量，阅读量，
     * @param id
     * @param count
     * @param field
     * @return
     */
    public CommunityCircle rerunCount(long id, long count,String field){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(field,count);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        return  mongoTemplate.findAndModify(new Query(where),update,options, CommunityCircle.class);
    }
    /**
     * 塘订阅量
     * @return
     */
    public CommunityCircle updateSubscriptionCount(long id, long count){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc("SubscriptionCount",count);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, CommunityCircle.class);
    }

    /**
     * 根据ID获取塘详情
     * @return
     */
    public List<CommunityCircle> getCircleIdsByUserId(long mallId, long userId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and("UserId").is(userId).and("Status").is(1);
        var query=new Query(where);
        query.fields().include(DBConsts.ID);
        query.fields().include("SubscriptionCount");
        query.fields().include("CommentCount");
        query.fields().include("LikeCount");
        query.fields().include("ShareCount");
        query.fields().include("ReadCount");
        query.fields().include("CollectionCount");
        return   mongoTemplate.find(query, CommunityCircle.class);
    }

    /**
     * 分页获取哟防护信息
     * @param pageIndex
     * @param pageSize
     * @return
     */
    public List<Long> getCommunityCircleList(int pageIndex, int pageSize){
        var where=Criteria.where(DBConsts.IS_DEL).ne(true).and("Status").is(1);
        var query=new Query(where);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        query.fields().include(DBConsts.ID);
        return mongoTemplate.find(query, CommunityCircle.class).stream().map(CommunityCircle::getId).collect(Collectors.toList());
    }

    /**
     * 分页获取哟防护信息
     * @param pageIndex
     * @param pageSize
     * @return
     */
    public List<Long> getCommunityCircleList(long mallId,int pageIndex, int pageSize){
        var where=Criteria.where(DBConsts.IS_DEL).ne(true).and("Status").is(1).and(DBConsts.MAll_ID).is(mallId);
        var query=new Query(where);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        query.fields().include(DBConsts.ID);
        return mongoTemplate.find(query, CommunityCircle.class).stream().map(CommunityCircle::getId).collect(Collectors.toList());
    }
    /**
     * 更新塘数据数据
     * @return
     */
    public CommunityCircle updateCommunityCircleData(long id,
                                                 long articleCount,
                                                 long subscriptionCount,
                                                 long likeCount,
                                                 long collectionCount,
                                                 long shareCount,
                                                     long readCount,
                                                     long commentCount){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("ArticleCount",articleCount);
        update.set("SubscriptionCount",subscriptionCount);
        update.set("LikeCount",likeCount);
        update.set("CollectionCount",collectionCount);
        update.set("ShareCount",shareCount);
        update.set("ReadCount",readCount);
        update.set("CommentCount",commentCount);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        var user= mongoTemplate.findAndModify(new Query(where),update,options,
                CommunityCircle.class);
        return  user;
    }

    /**
     * 更新塘用户信息
     */
    public void updateCircleUserData(CommunityCircle circle)
    {
        var where = Criteria.where(DBConsts.ID).is(circle.getId());
        Update update = new Update();
        update.set("NickName",circle.getNickName());
        update.set("Avatar",circle.getAvatar());
        update.set("UpdateUserInfoTime", LocalDateTime.now());
        mongoTemplate.findAndModify(new Query(where),update,CommunityCircle.class);
    }

    /**
     * 更新塘信息
     * @param circle
     */
    public CommunityCircle updateCommunityCircle(CommunityCircle circle){
        var where = Criteria.where(DBConsts.ID).is(circle.getId());
        Update update = new Update();
        update.set("Name",circle.getName());
        update.set("BriefIntro",circle.getBriefIntro());
        update.set("Background",circle.getBackground());
        update.set(DBConsts.UPDATE_TIME,LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        return mongoTemplate.findAndModify(new Query(where),update,options,CommunityCircle.class);
    }
    //region 刷数据

    /**
     * 刷新评论管理字段
     * @param type
     * @param hasManageComment
     */
    public long  BrushManageCommentField(int type,boolean hasManageComment){
        var where = Criteria.where("Type").is(type);
        Update update = new Update();
        update.set("HasManageComment",hasManageComment);
        return mongoTemplate.updateMulti(new Query(where),update,CommunityCircle.class).getModifiedCount();
    }

    /**
     * 获取
     * @return
     */
    public List<Long> getCircleIds()
    {
        var query=new Query();
        query.fields().include(DBConsts.ID);
        return mongoTemplate.find(query, CommunityCircle.class).stream().map(x->x.getId()).collect(Collectors.toList());
    }
    /**
     * 更新热力值
     * @return
     */
    public CommunityCircle updateThermalValue(long mallId, long id, long thermalValue,
                                               long yearThermalValue, long monthlyThermalValue,long sevenDaysThermalValue,
                                               long threeDaysThermalValue, long twoDaysThermalValue, long oneDayThermalValue){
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
        return mongoTemplate.findAndModify(new Query(where),update,options, CommunityCircle.class);
    }
    //endregion

    /**
     * 根据塘id获取塘
     * 用于注册流程
     * @return
     */
    public CommunityCircle getCommunityCircleByCircleIdsOrderThermalValue(long mallId, List<Long> circleIds){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and("Status").is(1).and(DBConsts.ID).in(circleIds);
        var query=new Query(where);
        query.with(Sort.by(Sort.Direction.DESC, "ThermalValue"));
        return mongoTemplate.findOne(query,CommunityCircle.class);
    }
}
