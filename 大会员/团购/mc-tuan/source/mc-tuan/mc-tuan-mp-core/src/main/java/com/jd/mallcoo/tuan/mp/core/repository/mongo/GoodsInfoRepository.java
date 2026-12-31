package com.jd.mallcoo.tuan.mp.core.repository.mongo;

import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.GoodsInfo;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class GoodsInfoRepository extends TuanBaseRepository<GoodsInfo, Long> {

    public List<GoodsInfo> getListByTuanId(long tuanId) {
        return super.getList(new Query(Criteria.where("TuanId").is(tuanId)));
    }
}
