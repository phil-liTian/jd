package com.jd.mallcoo.mp.mp.core.repository.mongo.bi;

import com.jd.mallcoo.mp.pojo.entity.bi.ParkingDailyCount;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BIBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * ParkingDailyCount仓储
 *
 * @author mallcoo
 */
@Repository
public class ParkingDailyCountRepository extends BIBaseRepository<ParkingDailyCount, String> {

    /**
     * GetListByDate
     *
     * @param mallID    商场ID
     * @param startDate 始日
     * @param endDate   结束日期
     * @return ParkingDailyCount列表
     */
    public List<ParkingDailyCount> getListByDate(Long mallID, LocalDateTime startDate, LocalDateTime endDate) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("OrderPrice").ne(null)
                .and("AmontTimes").ne(null);

        if (startDate != null && endDate != null) {
            criteria = criteria.and("Date").gte(startDate).lte(endDate);
        } else if (startDate != null) {
            criteria = criteria.and("Date").gte(startDate);
        } else if (endDate != null) {
            criteria = criteria.and("Date").lte(endDate);
        }

        Query query = Query.query(criteria);
        return getList(query);
    }
}