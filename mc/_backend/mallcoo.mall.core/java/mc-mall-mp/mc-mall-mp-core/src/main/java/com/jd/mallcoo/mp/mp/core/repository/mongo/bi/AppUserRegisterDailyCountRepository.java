package com.jd.mallcoo.mp.mp.core.repository.mongo.bi;

import com.jd.mallcoo.mp.pojo.entity.bi.AppUserRegisterDailyCount;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BIBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * AppUserRegisterDailyCount仓储
 *
 * @author mallcoo
 */
@Repository
public class AppUserRegisterDailyCountRepository extends BIBaseRepository<AppUserRegisterDailyCount, String> {

    /**
     * GetListByDate
     *
     * @param mallID    商场ID
     * @param startDate 开始日期
     * @param endDate   结束日期
     * @return AppUserRegisterDailyCount列表
     */
    public List<AppUserRegisterDailyCount> getListByDate(Long mallID, LocalDateTime startDate, LocalDateTime endDate) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("Type").is(2)
                .and("FollowCount").ne(null);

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

    /**
     * GetByDate
     *
     * @param mallID   商场ID
     * @param lastDate 日期
     * @return AppUserRegisterDailyCount
     */
    public AppUserRegisterDailyCount getByDate(Long mallID, LocalDateTime lastDate) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("Date").is(lastDate)
                .and("Type").is(2);

        Query query = Query.query(criteria);
        return get(query);
    }
}
