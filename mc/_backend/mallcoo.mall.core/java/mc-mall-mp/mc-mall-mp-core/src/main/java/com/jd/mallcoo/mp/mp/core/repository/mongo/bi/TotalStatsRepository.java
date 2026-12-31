package com.jd.mallcoo.mp.mp.core.repository.mongo.bi;

import com.jd.mallcoo.mp.pojo.entity.bi.TotalStats;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BIBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * TotalStats仓储
 *
 * @author mallcoo
 */
@Repository
public class TotalStatsRepository extends BIBaseRepository<TotalStats, String> {

    /**
     * GetByMallID
     *
     * @param mallID 商场ID
     * @return TotalStats
     */
    public TotalStats getByMallID(Long mallID) {
        Query query = Query.query(Criteria.where("MallID").is(mallID));
        return get(query);
    }
}