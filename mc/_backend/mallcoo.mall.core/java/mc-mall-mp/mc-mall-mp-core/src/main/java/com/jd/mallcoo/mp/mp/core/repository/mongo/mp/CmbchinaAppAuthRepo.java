package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.CmbchinaAppAuth;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 招行一网通授权 Repository
 * 对应 .NET: CmbchinaAppAuthRepo
 */
@Repository
public class CmbchinaAppAuthRepo extends SPMallBaseRepository<CmbchinaAppAuth, Long> {

    /**
     * 根据商场ID和状态查询
     */
    public CmbchinaAppAuth findByMallIDAndStatus(Long mallID, Integer status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallID));
        query.addCriteria(Criteria.where("status").is(status));
        return get(query);
    }

    /**
     * 根据商场ID、ID和状态查询
     */
    public CmbchinaAppAuth findByMallIDAndIdAndStatus(Long mallID, Long id, Integer status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallID));
        query.addCriteria(Criteria.where("id").is(id));
        query.addCriteria(Criteria.where("status").is(status));
        return get(query);
    }
}
