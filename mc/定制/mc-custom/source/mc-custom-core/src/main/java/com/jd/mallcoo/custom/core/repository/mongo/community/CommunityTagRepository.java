package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.dto.community.CommunityCircleDto;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityTag;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.aggregation.*;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Repository
public class CommunityTagRepository extends BaseRepository<CommunityTag> {
    /**
     * 根据热力值排序的指定方法
     * @return
     */
    public List<Long> getTagIdByThermalValue(long mallId,List<Long> tagIds){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and(DBConsts.ID).in(tagIds);
        var query=new Query(where);
        query.fields().include(DBConsts.ID);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return mongoTemplate.find(query,CommunityTag.class).stream().map(CommunityTag::getId).collect(Collectors.toList());
    }

    /**
     * 根据id获取标签信息
     * @return
     */
    public CommunityTag getCommunityTagById(long mallId,long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and(DBConsts.ID).is(id);
        var query=new Query(where);
        return mongoTemplate.findOne(query,CommunityTag.class);
    }

    /**
     * 获取标签下的第一个塘
     *  @param mallId
     * @param tagIds
     * @return
     */
    public List<CommunityCircleDto> getCommunityCircleByTagIds(long mallId, List<Long> tagIds){
        List<AggregationOperation> aggregationOperation = new ArrayList<>();
        //主表筛选条件
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true);
        if(!CollectionUtils.isEmpty(tagIds)){
            where=where.and(DBConsts.ID).in(tagIds);
        }
        aggregationOperation.add(Aggregation.match(where));
        //连表
        LookupOperation lookup =Aggregation.lookup("CommunityCircle", DBConsts.ID,"TagInfo.Id",  "CommunityCircle");
        aggregationOperation.add(lookup);
        //打散子表
        aggregationOperation.add( Aggregation.unwind("CommunityCircle",true));
        //排序
        aggregationOperation.add(Aggregation.sort(Sort.Direction.DESC,"CommunityCircle.ThermalValue"));
        //需要的字段
        ProjectionOperation project = Aggregation.project(DBConsts.ID)
                .and("CommunityCircle._id").as("CommunityCircleId")
                .and("CommunityCircle.Name").as("CommunityCircleName")
                .and("CommunityCircle.UserId").as("CommunityCircleUserId")
                .and("CommunityCircle.NickName").as("CommunityCircleNickName")
                .and("CommunityCircle.Avatar").as("CommunityCircleAvatar")
                .and("CommunityCircle.Background").as("CommunityCircleBackground")
                .and("CommunityCircle.BriefIntro").as("CommunityCircleBriefIntro")
                .and("CommunityCircle.ShopInfo").as("CommunityCircleShopInfo")
                .and("CommunityCircle.Type").as("CommunityCircleType")
                .and("CommunityCircle.IsDel").as("CommunityCircleIsDel")
                .and("CommunityCircle.Status").as("CommunityCircleStatus");
        aggregationOperation.add(project);
        //子表查询条件
        MatchOperation aggregationMatch =Aggregation.match(
                Criteria.where("CommunityCircleIsDel").ne(true)
                        .and("CommunityCircleStatus").is(1)
        );
        aggregationOperation.add(aggregationMatch);
        //需要的字段
        GroupOperation group = Aggregation.group(DBConsts.ID)
                .first("CommunityCircleId").as("circleId")
                .first("CommunityCircleName").as("name")
                .first("CommunityCircleUserId").as("userId")
                .first("CommunityCircleNickName").as("nickName")
                .first("CommunityCircleAvatar").as("avatar")
                .first("CommunityCircleBackground").as("background")
                .first("CommunityCircleBriefIntro").as("briefIntro")
                .first("CommunityCircleShopInfo").as("shopInfo")
                .first("CommunityCircleType").as("type");
        aggregationOperation.add(group);
        Aggregation aggregation = Aggregation.newAggregation(aggregationOperation);
        AggregationResults<CommunityCircleDto> results = mongoTemplate.aggregate(aggregation, "CommunityTag", CommunityCircleDto.class);
        if(CollectionUtils.isEmpty(results.getMappedResults())){
           var list= mongoTemplate.find(new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                    .and(DBConsts.IS_DEL).ne(true).and("Status").is(1))
                    .with(Sort.by(Sort.Direction.DESC, "ThermalValue")).skip(0).limit(3), CommunityCircleDto.class);
            return ModelConverterUtil.toVos(list, CommunityCircleDto.class);
        }
        return results.getMappedResults();
    }

    /**
     * 根据热力值排序的指定方法
     * @return
     */
    public List<CommunityTag> getTagsByTagIds(long mallId,List<Long> tagIds){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and(DBConsts.ID).in(tagIds);
        var query=new Query(where);
        query.fields().include(DBConsts.ID);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return mongoTemplate.find(query,CommunityTag.class);
    }

    /**
     * 获取标签Id
     * @return
     */
    public List<CommunityTag> getTags(){
        var where= Criteria.where(DBConsts.IS_DEL)
                .ne(true);
        var query=new Query(where);
        return mongoTemplate.find(query,CommunityTag.class);
    }
}
