package com.jd.mallcoo.mp.task.core.repository.mongo;

import com.jd.mallcoo.mp.pojo.entity.pqr.PQRCode;
import com.jd.mallcoo.mp.task.core.repository.mongo.base.MallSPBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class PqrCodeRepository extends MallSPBaseRepository<PQRCode, String> {

    public List<PQRCode> getListByMallIdAndLocationIds(Long mallId, List<Long> locationIds) {
        Criteria criteria = Criteria.where("MallID").is(mallId).and("LocationID").in(locationIds);
        return getList(new Query(criteria));
    }

    public void update(String id, PQRCode code) {
        getMongoTemplate().findAndReplace(new Query(Criteria.where("_id").is(id)), code);
    }
}
