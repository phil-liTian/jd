package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRCode;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 二维码 Repository
 * 对应 .NET: PQRCodeRepo
 */
@Repository
public class PQRCodeRepo extends SPMallBaseRepository<PQRCode, String> {

    private static final String MALL_ID = "MallID";
    private static final String LOCATION_ID = "LocationID";

    /**
     * 根据商场ID和投放点ID获取二维码
     */
    public PQRCode getByMallIdAndLocationId(Long mallId, Long locationId) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(LOCATION_ID).is(locationId);
        return get(Query.query(criteria));
    }

    /**
     * 根据商场ID和投放点ID列表获取二维码列表
     */
    public List<PQRCode> getList(Long mallId, List<Long> locationIds) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(LOCATION_ID).in(locationIds);
        return getList(new Query(criteria));
    }

    /**
     * 更新二维码
     */
    public void update(PQRCode code) {
        save(code);
    }

    /**
     * 根据ID更新二维码
     */
    public void update(String id, PQRCode code) {
        getMongoTemplate().findAndReplace(Query.query(Criteria.where("_id").is(id)), code);
    }
}
