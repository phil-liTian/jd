package com.jd.mallcoo.mp.mp.core.repository.mongo.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRCode;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * PQR二维码 Repository
 */
@Repository
public class PqrCodeRepository extends SPMallBaseRepository<PQRCode, String> {

    /**
     * 根据商场ID和位置ID列表查询
     * 对齐老版 @Field 注解字段名（MallID/LocationID）
     */
    public List<PQRCode> getListByMallIdAndLocationIds(Long mallId, List<Long> locationIds) {
        Criteria criteria = Criteria.where("MallID").is(mallId).and("LocationID").in(locationIds);
        return getList(new Query(criteria));
    }

    /**
     * 根据商场ID和位置ID列表查询
     * 对齐老版 @Field 注解字段名（MallID/LocationID）
     */
    public List<PQRCode> getListByMallId(Long mallId, List<Long> locationIds) {
        return getListByMallIdAndLocationIds(mallId, locationIds);
    }

    /**
     * 更新记录
     */
    public void update(String id, PQRCode code) {
        getMongoTemplate().findAndReplace(new Query(Criteria.where("_id").is(id)), code);
    }

    /**
     * 插入单条记录
     */
    public void insert(PQRCode code) {
        getMongoTemplate().insert(code);
    }
}
