package com.jd.mallcoo.custom.core.repository.mongo.tgl.vic;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicUserFreeReservationQuota;
import org.springframework.data.mongodb.core.query.Criteria;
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
}