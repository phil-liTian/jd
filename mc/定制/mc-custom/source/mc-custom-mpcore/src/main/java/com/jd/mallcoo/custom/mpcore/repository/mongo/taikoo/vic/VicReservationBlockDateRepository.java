package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.vic;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicReservationBlockDate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * Vic不可预约日期Repository
 */
@Repository
public class VicReservationBlockDateRepository extends BaseRepository<VicReservationBlockDate> {

    /**
     * 根据年月查询不可预约日期配置
     * @param mallId 商场ID
     * @param yearMonth 年月
     * @return 配置列表
     */
    public VicReservationBlockDate findByYearMonth(Long mallId, Integer yearMonth) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and(DBConsts.MAll_ID).is(mallId)
                .and("yearMonth").is(yearMonth);
        return queryOne(criteria);
    }
}