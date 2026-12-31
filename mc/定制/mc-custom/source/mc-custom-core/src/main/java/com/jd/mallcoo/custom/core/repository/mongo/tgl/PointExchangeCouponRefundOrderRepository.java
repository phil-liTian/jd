package com.jd.mallcoo.custom.core.repository.mongo.tgl;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponRefundOrder;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:43
 * @Desc 太古里积分兑券退单
 */
@Repository
public class PointExchangeCouponRefundOrderRepository extends BaseIDRepository<PointExchangeCouponRefundOrder> {


    public PointExchangeCouponRefundOrder getRefundOrderByBusinessId(long mallID, String businessId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("businessId").is(businessId);
        return queryOne(criteria);
    }
}
