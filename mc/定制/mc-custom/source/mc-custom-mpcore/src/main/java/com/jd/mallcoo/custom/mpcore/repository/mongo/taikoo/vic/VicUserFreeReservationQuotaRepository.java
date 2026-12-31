package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.vic;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.PurchaseStatistics;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicUserFreeReservationQuota;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2025/11/17
 * @Desc 太古汇用户免费预约次数Repository
 */
@Repository
public class VicUserFreeReservationQuotaRepository extends BaseRepository<VicUserFreeReservationQuota> {

    /**
     * 根据用户ID和月份查询免费预约次数
     * @param mallId 商场ID
     * @param userId 用户ID
     * @param yearMonth 年月(格式: YYYY-MM)
     * @return 免费预约次数记录
     */
    public VicUserFreeReservationQuota findByUserIdAndYearMonth(Long mallId, Long userId, String yearMonth) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("userId").is(userId)
                .and("yearMonth").is(yearMonth);
        return queryOne(criteria);
    }


    public VicUserFreeReservationQuota updateUserFreeReservationCount(long id, Integer advanceReservationFreeCount, Integer temporaryReservationFreeCount, Integer freeAfternoonTeaCount) {
        var criteria = Criteria.where(DBConsts.ID).is(id);

        Update update = new Update();
        update.inc("advanceReservationFreeCount", advanceReservationFreeCount);
        update.inc("temporaryReservationFreeCount", temporaryReservationFreeCount);
        update.inc("freeAfternoonTeaCount", freeAfternoonTeaCount);
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria),
                update, options, VicUserFreeReservationQuota.class);
    }
}