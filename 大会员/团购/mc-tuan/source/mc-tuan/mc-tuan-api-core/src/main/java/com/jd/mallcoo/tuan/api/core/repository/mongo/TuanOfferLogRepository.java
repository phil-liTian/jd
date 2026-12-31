package com.jd.mallcoo.tuan.api.core.repository.mongo;


import com.jd.mallcoo.tuan.api.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOfferLog;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class TuanOfferLogRepository extends TuanBaseRepository<TuanOfferLog, Long> {
    public List<TuanOfferLog> getByIdAndVersion(long tuanId, int tuanVersion) {
        Query query = new Query();
        query.addCriteria(Criteria.where("TuanID").is(tuanId).and("Version").lte(tuanVersion));
        query.with(Sort.by(Sort.Direction.ASC, "Version"));
        return getList(query);
    }
}
