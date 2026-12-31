package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityAppendix;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityCircle;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityCircleRelationship;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityUser;
import com.mongodb.ReadPreference;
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
 * @date 2022-09-16
 */
@Repository
public class CommunityCircleRelationshipRepository extends BaseIDRepository<CommunityCircleRelationship> {

    /**
     * 获取关系
     * @param circleId
     * @param type
     * @param externalId
     * @return
     */
    public CommunityCircleRelationship getRelationship(long mallId,long circleId,int type,long externalId){
        var where = Criteria.where("CircleId").is(circleId).and(DBConsts.MAll_ID).is(mallId).and("Type").is(type).and("ExternalId").is(externalId);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where), CommunityCircleRelationship.class);
        }catch (Exception ex)
        {
            return null;
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 根据塘id删除关系
     * @return
     */
    public void deleteRelationshipByCircleId(long mallId,long circleId){
        var where= Criteria.where("CircleId").is(circleId).and(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set(DBConsts.IS_DEL,true);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.findAndModify(new Query(where),update, CommunityCircleRelationship.class);
    }

    /**
     * 根据ChannelId获取CircleIds
     */
    public List<Long> getCircleIdsByChannelId(long mallId, long channelId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("Type")
                .is(1).and("ExternalId").is(channelId);
        var query=new Query(where);
        query.fields().include("CircleId");
        return mongoTemplate.find(query, CommunityCircleRelationship.class).stream().map(x->x.getCircleId()).collect(Collectors.toList());
    }
    /**
     * 根据ChannelIds获取CircleIds
     */
    public List<Long> getCircleIdsByChannelId(long mallId, List<Long> channelIds){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("Type")
                .is(1).and("ExternalId").in(channelIds);
        var query=new Query(where);
        query.fields().include("CircleId");
        return mongoTemplate.find(query, CommunityCircleRelationship.class).stream().map(x->x.getCircleId()).distinct().collect(Collectors.toList());
    }
}
