package com.jd.mallcoo.custom.core.repository.mongo.sytgl;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.sytgl.SytglParkingAggConfig;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 三亚太古里 车场聚合页配置 Repository（C 端只读）
 */
@Repository
public class SytglParkingAggConfigRepository extends BaseRepository<SytglParkingAggConfig> {

    /**
     * 查询商场下全部有效配置，按 SortWeight asc, _id asc 排序
     */
    public List<SytglParkingAggConfig> listByMallId(long mallId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Order.asc("SortWeight"), Sort.Order.asc(DBConsts.ID)));
        return mongoTemplate.find(query, SytglParkingAggConfig.class);
    }
}
