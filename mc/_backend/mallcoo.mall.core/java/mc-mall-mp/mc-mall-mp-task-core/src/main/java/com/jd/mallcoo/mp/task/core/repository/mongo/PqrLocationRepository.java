package com.jd.mallcoo.mp.task.core.repository.mongo;

import com.jd.mallcoo.mp.pojo.entity.pqrcode.PQRLocation;
import com.jd.mallcoo.mp.task.core.repository.mongo.base.MallSPBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class PqrLocationRepository extends MallSPBaseRepository<PQRLocation, Long> {

    public List<PQRLocation> getList(Long mallId, String sceneId) {
        Criteria criteria = Criteria.where("MallID").is(mallId).and("SceneID").is(sceneId);
        return getList(new Query(criteria));
    }
}
