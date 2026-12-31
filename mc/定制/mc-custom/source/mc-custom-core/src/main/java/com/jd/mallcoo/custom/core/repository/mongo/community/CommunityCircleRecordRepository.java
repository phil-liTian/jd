package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.dto.community.CommunityCircleDto;
import com.jd.mallcoo.custom.contract.request.community.JoinCirclePageRequest;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityCircleRecord;
import com.mongodb.ReadPreference;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.aggregation.*;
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
public class CommunityCircleRecordRepository extends BaseIDRepository<CommunityCircleRecord> {
    /**
     * 获取当前订阅的兴趣标签
     * @return
     */
    public List<Long> getJoinCircleByUserId(long mallId, long userId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId).and(DBConsts.IS_DEL).ne(true).and("Type").is(1);
        var query=new Query(where);
        query.fields().include("CircleId");
        return mongoTemplate.find(query, CommunityCircleRecord.class).stream().map(CommunityCircleRecord::getCircleId).collect(Collectors.toList());
    }

    /**
     * 判断是否订阅过
     * @param mallId
     * @param userId
     * @param circleId
     * @return
     */
    public boolean hasJoinCircle(long mallId, long userId,long circleId){
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                    .and("UserId").is(userId).and(DBConsts.IS_DEL).ne(true).and("Type").is(1)
                    .and("CircleId").is(circleId);
            return mongoTemplate.exists(new Query(where),CommunityCircleRecord.class);
        }catch (Exception ex)
        {
           throw new BizException(0,"操作失败");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 取消订阅塘
     * @param mallId
     * @param userId
     * @param circleId
     * @return
     */
    public CommunityCircleRecord deleteCircleRecord(long mallId, long userId,long circleId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId).and(DBConsts.IS_DEL).ne(true).and("Type").is(1)
                .and("CircleId").is(circleId);
        Update update = new Update();
        update.set("IsDel", true);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options,CommunityCircleRecord.class);
    }
    /**
     * 根据userId获取订阅记录
     * @return
     */
    public List<CommunityCircleRecord> getCircleIdByUserId(long mallId, long userId, List<Long> circleIds, Integer type)
    {
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and(DBConsts.IS_DEL).ne(true);
        if(!CollectionUtils.isEmpty(circleIds)){
            where=where.and("CircleId").in(circleIds);
        }
        if(type!=null){
            where=where.and("Type").is(type);
        }
        var query=new Query(where);
        query.fields().include("CircleId");
        query.fields().include("Type");
        var result=mongoTemplate.find(new Query(where),CommunityCircleRecord.class);
        if(!CollectionUtils.isEmpty(result)){
            result=new ArrayList<>();
        }
        return result;
    }

    /**
     * 获取加入的塘
     * @param request
     * @return
     */
    public List<CommunityCircleDto> getJoinCircle(JoinCirclePageRequest request){
        List<AggregationOperation> aggregationOperation = new ArrayList<>();
        //主表筛选条件
        var where= Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("UserId").is(request.getUserId())
                .and(DBConsts.IS_DEL).ne(true);
        aggregationOperation.add(Aggregation.match(where));
        //连表
        LookupOperation lookup =Aggregation.lookup("CommunityCircle", "CircleId",DBConsts.ID,  "CommunityCircle");
        aggregationOperation.add(lookup);
        //打散子表
        aggregationOperation.add( Aggregation.unwind("CommunityCircle",true));
        ////子表查询条件
        //MatchOperation aggregationMatch =Aggregation.match(Criteria.where("CommunityCircle.IsDel").ne(true).and("CommunityCircle.Status").is(1));
        //aggregationOperation.add(aggregationMatch);
        //需要的字段
        ProjectionOperation project = Aggregation.project(DBConsts.CREATE_TIME)
                .and("CommunityCircle._id").as("circleId")
                .and("CommunityCircle.Name").as("name")
                .and("CommunityCircle.UserId").as("userId")
                .and("CommunityCircle.NickName").as("nickName")
                .and("CommunityCircle.Avatar").as("avatar")
                .and("CommunityCircle.Background").as("background")
                .and("CommunityCircle.BriefIntro").as("briefIntro")
                .and("CommunityCircle.ShopInfo").as("shopInfo")
                .and("CommunityCircle.Type").as("type")
                .and("CommunityCircle.IsDel").as("CommunityCircleIsDel")
                .and("CommunityCircle.Status").as("CommunityCircleStatus")
                .and("CommunityCircle.CommentCount").as("commentCount")
                .and("CommunityCircle.LikeCount").as("likeCount")
                .and("CommunityCircle.SubscriptionCount").as("subscriptionCount")
                .and("CommunityCircle.ViewsCount").as("viewsCount")
                .and("CommunityCircle.CollectionCount").as("collectionCount");

        aggregationOperation.add(project);
        //子表查询条件
        MatchOperation aggregationMatch =Aggregation.match(
                Criteria.where("CommunityCircleIsDel").ne(true)
                        //.and("CommunityCircleStatus").is(1)
        );
        aggregationOperation.add(aggregationMatch);
        //排序
        aggregationOperation.add(Aggregation.sort(Sort.Direction.DESC,DBConsts.CREATE_TIME));
        AggregationOperation operationNumber = Aggregation.skip((request.getPageIndex()-1) * request.getPageSize());
        aggregationOperation.add(operationNumber);
        AggregationOperation operationSize = Aggregation.limit(request.getPageSize());
        aggregationOperation.add(operationSize);
        Aggregation aggregation = Aggregation.newAggregation(aggregationOperation);
        AggregationResults<CommunityCircleDto> results = mongoTemplate.aggregate(aggregation, "CommunityCircleRecord",CommunityCircleDto.class);
        return results.getMappedResults();
    }

    /**
     * 根据CircleId获取订阅记录
     * @return
     */
    public long getCountByCircleId(long circleId)
    {
        var where= Criteria.where
                (DBConsts.IS_DEL).ne(true).and("CircleId").is(circleId).and("Type").is(1);
        var query=new Query(where);
        return mongoTemplate.count(query, CommunityCircleRecord.class);
    }
}
