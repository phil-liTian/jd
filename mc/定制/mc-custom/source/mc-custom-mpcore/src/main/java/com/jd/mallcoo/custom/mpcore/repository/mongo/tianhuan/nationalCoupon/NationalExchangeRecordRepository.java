package com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.huaxi.HuaXiOwner;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalCategoryBanner;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalExchangeRecord;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025/8/29
 */
@Repository
public class NationalExchangeRecordRepository extends BaseIDRepository<NationalExchangeRecord> {

    public NationalExchangeRecord getRecord(long mallId, String couponNo){
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("CouponNo").is(couponNo);
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(criteria), NationalExchangeRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "判断是否存在失败");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }
}
