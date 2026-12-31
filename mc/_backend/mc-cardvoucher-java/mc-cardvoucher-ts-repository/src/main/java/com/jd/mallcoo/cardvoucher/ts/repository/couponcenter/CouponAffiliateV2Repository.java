package com.jd.mallcoo.cardvoucher.ts.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券附属模板表V2仓储
 * <p>
 * 对应 V1 {@code CouponAffiliateRepository}，数据源：coupon_ext，忽略 MallID
 */
@Repository
public class CouponAffiliateV2Repository extends ExtCardVoucherBaseRepository<CouponAffiliateV2, Long> {

    /**
     * 根据券ID集合获取其对应的附属信息
     *
     * @param couponIDs 券ID集合
     * @return 券附属信息列表
     */
    public List<CouponAffiliateV2> getListByCouponIds(List<Long> couponIDs) {
        QueryWrapper<CouponAffiliateV2> qw = new QueryWrapper<>();
        qw.in("CouponID", couponIDs);
        qw.select("CouponID", "CouponCenterRuleNo", "SingleCosts", "Subsidy",
                "ShowType", "Remark1", "Remark2", "Remark3", "Remark4");
        return getList(qw);
    }
}
