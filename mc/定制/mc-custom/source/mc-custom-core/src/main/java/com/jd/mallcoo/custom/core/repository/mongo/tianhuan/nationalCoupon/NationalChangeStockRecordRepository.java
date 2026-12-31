package com.jd.mallcoo.custom.core.repository.mongo.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalChangeStockRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalStockRule;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;

/**
 * @author liuxiaoqing45
 * @date 2025/10/29
 */
@Repository
public class NationalChangeStockRecordRepository extends BaseIDRepository<NationalChangeStockRecord> {

    /**
     * 扣减库存
     * @param mallId 商场id
     * @param Id 主键id
     * @return 返回值
     */
    public boolean existsById(long mallId, long Id){
        var startTime=LocalDateTime.of(LocalDate.now(), LocalTime.of(0,0));
        var endTime=startTime.plusDays(1);
        Criteria criteria=Criteria.where(DBConsts.ID).is(Id)
                .and(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).is(false)
                .and("IsSuccess").is(true)
                .and(DBConsts.CREATE_TIME).gte(startTime).lt(endTime);
        return mongoTemplate.exists(new Query(criteria),NationalChangeStockRecord.class);
    }
}
