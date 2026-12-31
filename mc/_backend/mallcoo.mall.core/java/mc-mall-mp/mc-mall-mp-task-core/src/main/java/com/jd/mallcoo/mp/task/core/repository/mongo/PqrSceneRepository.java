package com.jd.mallcoo.mp.task.core.repository.mongo;

import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScene;
import com.jd.mallcoo.mp.task.core.repository.mongo.base.MallSPBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class PqrSceneRepository extends MallSPBaseRepository<PQRScene, String> {

    public PQRScene get(String id) {
        return get(new Query(Criteria.where("_id").is(id)));
    }
}
