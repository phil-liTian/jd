package com.jd.mallcoo.custom.core.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredStatistics;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class XHStoredPresentStatisticsRepository extends BaseStringRepository<XHStoredStatistics> {


    /**
     * 获取用户月度 购卡 统计数据
     */
    public XHStoredStatistics getUserCountStatistics(Long mallID, Long activityID, Long userID, int year, int month) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("Type").is("COUNT")
                .and("ActivityID").is(activityID)
                .and("TargetId").is(userID)
                .and("StatYear").is(year)
                .and("StatMonth").is(month);

        return mongoTemplate.findOne(new Query(criteria), XHStoredStatistics.class);
    }

    /**
     * 获取用户月度 转增 统计数据
     * type 2:转增；
     */
    public XHStoredStatistics getUserAmountStatisticsByID(Long mallID, Long userID, int year, int month) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("Type").is("PRESENT")
                .and("TargetId").is(userID)
                .and("StatYear").is(year)
                .and("StatMonth").is(month);

        return mongoTemplate.findOne(new Query(criteria), XHStoredStatistics.class);
    }

    /**
     * 获取用户月度 转增 统计数据
     * type 3:领取
     */
    public XHStoredStatistics getUserAmountStatisticsByMobile(Long mallID, String userMobile, int year, int month) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("Type").is("RECEIVE")
                .and("TargetStr").is(userMobile)
                .and("StatYear").is(year)
                .and("StatMonth").is(month);

        return mongoTemplate.findOne(new Query(criteria), XHStoredStatistics.class);
    }

    /**
     * 增加用户购卡次数
     */
    public void incrementUserCountStatistics(Long mallID, Long userID, Long activityID, int year, int month, int deductionTimes) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("Type").is("COUNT")
                .and("ActivityID").is(activityID)
                .and("TargetId").is(userID)
                .and("StatYear").is(year)
                .and("StatMonth").is(month);

        Update update = new Update()
                .inc("Times", deductionTimes)
                .setOnInsert(DBConsts.MAll_ID, mallID)
                .setOnInsert("Type", "COUNT")
                .setOnInsert("ActivityID", activityID)
                .setOnInsert("TargetId", userID)
                .setOnInsert("StatYear", year)
                .setOnInsert("StatMonth", month);

        FindAndModifyOptions options = new FindAndModifyOptions();
        options.upsert(true);
        options.returnNew(true);

        mongoTemplate.findAndModify(new Query(criteria), update, options, XHStoredStatistics.class);
    }

    /**
     * 增加用户 转增 金额
     * type 2:转增；
     */
    public void incrementUserAmountStatisticsById(Long mallID, Long userID, int year, int month, long amountInCents) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("Type").is("PRESENT")
                .and("TargetId").is(userID)
                .and("StatYear").is(year)
                .and("StatMonth").is(month);

        Update update = new Update()
                .inc("Amount", amountInCents)
                .setOnInsert(DBConsts.MAll_ID, mallID)
                .setOnInsert("Type", "PRESENT")
                .setOnInsert("TargetId", userID)
                .setOnInsert("StatYear", year)
                .setOnInsert("StatMonth", month);

        FindAndModifyOptions options = new FindAndModifyOptions();
        options.upsert(true);
        options.returnNew(true);

        mongoTemplate.findAndModify(new Query(criteria), update, options, XHStoredStatistics.class);

    }

    /**
     * 增加用户 转增 金额
     * type  3:领取转增
     */
    public void incrementUserAmountStatisticsByMobile(Long mallID, String userMobile, int year, int month, long amountInCents) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("Type").is("RECEIVE")
                .and("TargetStr").is(userMobile)
                .and("StatYear").is(year)
                .and("StatMonth").is(month);

        Update update = new Update()
                .inc("Amount", amountInCents)
                .setOnInsert(DBConsts.MAll_ID, mallID)
                .setOnInsert("Type", "RECEIVE")
                .setOnInsert("TargetStr", userMobile)
                .setOnInsert("StatYear", year)
                .setOnInsert("StatMonth", month);

        FindAndModifyOptions options = new FindAndModifyOptions();
        options.upsert(true);
        options.returnNew(true);

        mongoTemplate.findAndModify(new Query(criteria), update, options, XHStoredStatistics.class);

    }
}
