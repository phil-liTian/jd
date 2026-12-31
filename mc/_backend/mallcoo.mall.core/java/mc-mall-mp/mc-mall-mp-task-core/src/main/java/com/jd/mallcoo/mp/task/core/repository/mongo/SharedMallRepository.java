package com.jd.mallcoo.mp.task.core.repository.mongo;

import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.task.core.repository.mongo.base.MallSPBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class SharedMallRepository extends MallSPBaseRepository<Mall, Long> {

    public Mall get(Long mallId) {
        return get(new Query(Criteria.where("_id").is(mallId)));
    }
}
