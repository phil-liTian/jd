package com.jd.mallcoo.tuan.mp.core.repository.mongo;


import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class OrderExtendRepository extends TuanBaseRepository<OrderExtend, String> {

    public List<OrderExtend> getByIds(List<String> oids) {
        Criteria criteria = Criteria.where(ID).in(oids);
        Query query = new Query(criteria);
        return getList(query);
    }
}
