package com.jd.mallcoo.service.core.repository.coupon;

import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.info.DonationState;
import com.jd.mallcoo.pojo.info.CouponDonationInfo;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券转赠记录信息表 仓储
 */
@Repository
public class CouponDonationInfoRepository extends CouponExtBaseRepository<CouponDonationInfo, String> {

    /**
     * 获取指定券的已转赠次数
     *
     * @param mallID 商场ID
     * @param couponID 券ID
     * @return 已转赠次数
     */
    public long getCountByCouponID(long mallID, long couponID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID)
                .and("CVIID").is(couponID)
                .and("DonationState").is(DonationState.Receive.getCode())
                .and("State").is(State.Normal.getCode()));
        return super.count(query);
    }
}
