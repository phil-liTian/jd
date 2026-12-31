package com.jd.mallcoo.mp.mp.core.repository.mongo.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScene;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * PQR场景 Repository
 */
@Repository
public class PqrSceneRepository extends SPMallBaseRepository<PQRScene, String> {

    /**
     * 根据ID获取场景
     */
    public PQRScene getById(String id) {
        return get(new Query(Criteria.where("_id").is(id)));
    }
}
