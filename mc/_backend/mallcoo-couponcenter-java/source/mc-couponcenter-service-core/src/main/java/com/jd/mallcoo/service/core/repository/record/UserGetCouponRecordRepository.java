package com.jd.mallcoo.service.core.repository.record;

import com.jd.mallcoo.pojo.info.UserGetCouponRecord;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 用户领取券记录仓储
 */
@Repository
public class UserGetCouponRecordRepository extends CouponExtBaseRepository<UserGetCouponRecord, String> {

    /**
     * 查询指定用户在相关投放中的领取数量
     *
     * @param mallID  商场ID
     * @param userID  用户ID
     * @param picmIDs 投放ID集合
     * @return
     */
    public List<UserGetCouponRecord> getList(long mallID, long userID, List<Long> picmIDs) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID)
                .and("UID").is(userID)
                .and("PICMID").in(picmIDs));
        return getList(query);
    }
}
