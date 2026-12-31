package com.jd.mallcoo.mp.mp.core.repository.mongo.bi;

import com.jd.mallcoo.mp.pojo.entity.bi.GrouponDailyCountV2;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BIBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * GrouponDailyCountV2仓储
 *
 * @author mallcoo
 */
@Repository
public class GrouponDailyCountV2Repository extends BIBaseRepository<GrouponDailyCountV2, String> {

    /**
     * GetListByDate
     *
     * @param mallID    商场ID
     * @param startDate 开始日期
     * @param endDate   结束日期
     * @return GrouponDailyCountV2列表
     */
    public List<GrouponDailyCountV2> getListByDate(Long mallID, LocalDateTime startDate, LocalDateTime endDate) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("GrouponID").is(null)
                .and("SaleCount").ne(null)
                .and("SaleAmount").ne(null);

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