package com.jd.mallcoo.custom.core.repository.mongo.sanlitun;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.OneIdUserRelation;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class OneIdUserRelationRepository extends BaseRepository<OneIdUserRelation> {
    public OneIdUserRelation getOneIdUserRelationByProject(Long mallID, Long userID) {
        return queryOne(
                Criteria.where("projectMallId").is(mallID)
                        .and("projectUId").is(userID)
                        .and("status").is(1));
    }

    public OneIdUserRelation findUserRelation(Long projectMallId, Long groupUserId, String mobile) {
        return queryOne(
                Criteria.where("projectMallId").is(projectMallId)
                        .and("groupUserId").is(groupUserId)
                        .and("status").is(1)
                        .and("mobile").is(mobile));
    }
}
