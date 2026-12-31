package com.jd.mallcoo.service.core.repository.record;

import com.jd.mallcoo.pojo.info.EDGetCouponRecord;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 每日领券记录仓储
 */
@Repository
public class EDGetCouponRecordRepository extends CouponExtBaseRepository<EDGetCouponRecord, String> {

    /**
     * 查询指定天的领取记录
     *
     * @param mallID 商场ID
     * @param picmIDList 投放ID集合
     * @param getTimeCount 指定天
     * @return
     */
    public List<EDGetCouponRecord> getList(long mallID, List<Long> picmIDList, long getTimeCount) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID)
                .and("GetTimeCount").is(getTimeCount)
                .and("PICMID").in(picmIDList));
        return this.getList(query);
    }
}
