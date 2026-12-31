package com.jd.mallcoo.tuan.task.core.repository.mongo;


import com.jd.mallcoo.tuan.pojo.mongo.GlobalConfig;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class GlobalConfigRepository extends TuanBaseRepository<GlobalConfig, Long> {

    public GlobalConfig getGlobalConfig(long mallId) {
        Criteria criteria = Criteria.where("MallID").is(mallId);
        Query query = new Query(criteria);
        return get(query);
    }
}
