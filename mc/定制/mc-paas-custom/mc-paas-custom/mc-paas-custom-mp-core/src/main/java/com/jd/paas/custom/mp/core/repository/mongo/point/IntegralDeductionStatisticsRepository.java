package com.jd.paas.custom.mp.core.repository.mongo.point;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.point.IntegralDeductionStatistics;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class IntegralDeductionStatisticsRepository extends GrandJoyBaseRepository<IntegralDeductionStatistics, Long> {

    /**
     * 退还用户年度抵扣次数
     */
    public void incrementUserYearlyStatistics(Long mallID, Long userID, int year) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallID)
                .and("Type").is("USER")
                .and("TargetId").is(userID)
                .and("StatYear").is(year);

        Update update = new Update()
                .inc("DeductionTimes", -1)
                .setOnInsert(DBConst.MAll_ID, mallID)
                .setOnInsert("Type", "USER")
                .setOnInsert("TargetId", userID)
                .setOnInsert("StatYear", year);

        findOneAndUpdate(new Query(criteria), update, true);
    }

    /**
     * 退还店铺月度抵扣金额
     */
    public void incrementShopMonthlyStatistics(Long mallID, Long shopID, int year, int month, long amountInCents) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallID)
                .and("Type").is("SHOP")
                .and("TargetId").is(shopID)
                .and("StatYear").is(year)
                .and("StatMonth").is(month);

        Update update = new Update()
                .inc("DeductionAmount", -amountInCents)
                .setOnInsert(DBConst.MAll_ID, mallID)
                .setOnInsert("Type", "SHOP")
                .setOnInsert("TargetId", shopID)
                .setOnInsert("StatYear", year)
                .setOnInsert("StatMonth", month);

        findOneAndUpdate(new Query(criteria), update, true);
    }
}
