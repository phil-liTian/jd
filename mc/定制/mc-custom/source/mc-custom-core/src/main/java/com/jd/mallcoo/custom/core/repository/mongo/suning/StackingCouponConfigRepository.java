package com.jd.mallcoo.custom.core.repository.mongo.suning;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.StackingCouponConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TaikooLiVIPOpenDoorConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author penghaiqing3
 * @date 2026/6/11
 */
@Repository
public class StackingCouponConfigRepository extends BaseRepository<StackingCouponConfig> {

    public StackingCouponConfig getValidConfig(long mallID, String couponRuleNo) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("ruleNo").is(couponRuleNo)
                .and(DBConsts.BIZSTATUS).is(1);
        List<StackingCouponConfig> cnfs = query(criteria);
        StackingCouponConfig stackingCouponConfig = cnfs.stream().filter(e -> e.getPeriodType()).findFirst().orElse(null);
        if (stackingCouponConfig == null) {
            stackingCouponConfig = cnfs.stream().filter(e -> e.getStartTime().isBefore(LocalDateTime.now()) && e.getEndTime().isAfter(LocalDateTime.now())).findFirst().orElse(null);
        }
        return stackingCouponConfig;
    }
}
