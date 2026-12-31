package com.jd.mallcoo.tuan.service.core.repository.mongo;


import com.jd.mallcoo.tuan.service.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.TuanDetail;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class TuanDetailRepository extends TuanBaseRepository<TuanDetail, Long> {

    public List<TuanDetail> getTuanDetailByIds(List<Long> ids) {
        Criteria criteria = Criteria.where("id").in(ids);
        return getList(Query.query(criteria));
    }
}
