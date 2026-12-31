package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityCircleRelationship;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author LiuXiaoQing
 * @date 2022-12-23
 */
@Repository
public class CommunityCircleRelationshipRepository extends BaseIDRepository<CommunityCircleRelationship> {

    public List<CommunityCircleRelationship> getRelationship(long circleId){
        var where = Criteria.where("CircleId").is(circleId);
        return mongoTemplate.find(new Query(where), CommunityCircleRelationship.class);
    }
}