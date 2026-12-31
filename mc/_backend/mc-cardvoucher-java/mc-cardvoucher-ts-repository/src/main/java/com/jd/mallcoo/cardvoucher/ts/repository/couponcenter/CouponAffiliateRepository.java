package com.jd.mallcoo.cardvoucher.ts.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券附属模板表仓储
 * 对应 C#: CouponAffiliateRepositoryAsync
 */
@Repository
public class CouponAffiliateRepository extends ExtCardVoucherBaseRepository<CouponAffiliate, String> {

    /**
     * 根据券ID获取其对应的附属信息 - 【券节点变更通知专用】
     *
     * @param couponId 券ID
     * @return 券附属信息
     */
    public CouponAffiliate getForUseStateNotify(Long couponId) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.eq("CouponID", couponId);
        qw.select("CouponID", "SingleCosts", "Subsidy", "ShowType");
        return get(qw);
    }

    /**
     * 根据券ID集合获取其对应的附属信息 - 【券即将过期时间记录专用】
     *
     * @param couponIds 券ID集合
     * @return 券附属信息列表
     */
    public List<CouponAffiliate> getListForBeToExpireRecord(List<Long> couponIds) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.in("CouponID", couponIds);
        qw.select("CouponID", "ExpireMsgTime");
        return getList(qw);
    }

    public List<CouponAffiliate> getListByCouponIds(List<Long> couponIDs) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.in("CouponID", couponIDs);
        qw.select("CouponID", "CouponCenterRuleNo", "SingleCosts", "Subsidy",
                "ShowType", "Remark1", "Remark2", "Remark3", "Remark4");
        return getList(qw);
    }
}
