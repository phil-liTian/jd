package com.jd.mallcoo.tuan.mp.core.repository.mongo;

import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOfferLog;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class TuanOfferLogRepository extends TuanBaseRepository<TuanOfferLog, Long> {

    public List<TuanOfferLog> getList(long tuanID) {
        Criteria criteria = Criteria.where("TuanID").is(tuanID);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return getList(query);
    }
}
