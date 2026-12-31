package com.jd.mallcoo.tuan.task.core.repository.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.GoodsInfo;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class GoodsInfoRepository extends TuanBaseRepository<GoodsInfo, Long> {

    public List<GoodsInfo> getGoodsInfo(long tuanId) {
        if (tuanId < 0) {
            return null;
        }
        Criteria criteria = Criteria.where("TuanId").is(tuanId);
        Query query = new Query(criteria);
        return getList(query);
    }
}
