package com.jd.mallcoo.service.core.repository.record;

import com.jd.mallcoo.pojo.info.UserEDGetCouponRecord;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 每人每日领取记录仓储
 */
@Repository
public class UserEDGetCouponRecordRepository extends CouponExtBaseRepository<UserEDGetCouponRecord, String> {

    /**
     * 查询指定用户在指定天的领取记录
     *
     * @param mallID 商场ID
     * @param picmIDs 投放ID集合
     * @param userID 用户ID
     * @param getTimeCount 指定天数
     * @return
     */
    public List<UserEDGetCouponRecord> getList(long mallID, List<Long> picmIDs, long userID, long getTimeCount) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID)
                .and("PICMID").in(picmIDs)
                .and("UID").is(userID)
                .and("GetTimeCount").is(getTimeCount));
        return getList(query);
    }
}
