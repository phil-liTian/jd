package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.FocusPhotos;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class FocusPhotosRepo extends BaseETRepo<FocusPhotos, Long> {

    public List<FocusPhotos> getList(Long mallID, Integer platForm) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("PlatForm").is(platForm)
                .and("Status").is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }
}
