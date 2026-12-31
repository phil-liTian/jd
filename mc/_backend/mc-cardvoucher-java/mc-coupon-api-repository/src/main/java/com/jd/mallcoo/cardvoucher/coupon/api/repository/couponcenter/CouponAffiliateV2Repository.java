package com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券附属模板V2仓储（忽略MallID）
 * <p>
 * 对应 V1 {@code CouponAffiliateRepository}，数据源：coupon_ext
 */
@Repository
public class CouponAffiliateV2Repository extends ExtCardVoucherBaseRepository<CouponAffiliateV2, Long> {

    /**
     * 根据券ID获取券对应的附属信息
     *
     * @param couponID 券ID
     * @return 券附属模板V2
     */
    public CouponAffiliateV2 getByCouponID(long couponID) {
        QueryWrapper<CouponAffiliateV2> qw = new QueryWrapper<>();
        qw.eq("CouponID", couponID);
        return get(qw);
    }

    /**
     * 根据券ID集合批量获取券附属信息【核销接口专用】
     *
     * @param couponIDs 券ID集合
     * @return 券附属模板V2集合
     */
    public List<CouponAffiliateV2> getListForUse(List<Long> couponIDs) {
        QueryWrapper<CouponAffiliateV2> qw = new QueryWrapper<>();
        qw.in("CouponID", couponIDs);
        return getList(qw);
    }

    /**
     * 获取券对应的附属规则信息【CheckVCode接口专用】
     * <p>
     * 对齐 V1 {@code CouponAffiliateRepository.getTopForCheckVCode}，V2 无 Verification 字段
     * （核销方类型由 CardVoucherRuleOrg.NodeType 表达）。
     *
     * @param couponID 券ID
     * @return 券附属模板V2，未找到返回 null
     */
    public CouponAffiliateV2 getTopForCheckVCode(long couponID) {
        QueryWrapper<CouponAffiliateV2> qw = new QueryWrapper<>();
        qw.eq("CouponID", couponID)
          .select("id", "CouponID", "CouponCenterRuleNo", "PartTimeList", "PlatformRuleID",
                  "Type", "Name", "Subtitle", "DPTList", "ConsumerHotline", "UseDesc",
                  "DiscountAmount", "InsteadTime", "ReduceMoney", "Deductible",
                  "ExchangeInfo", "YouHuiInfo", "InsteadMoney", "Subsidy",
                  "UseChannelList");
        return get(qw);
    }

    /**
     * 批量获取券对应的附属规则信息【CheckVCode接口专用】
     *
     * @param couponIDs 券ID集合
     * @return 券附属模板V2集合
     */
    public List<CouponAffiliateV2> getListForCheckVCode(List<Long> couponIDs) {
        QueryWrapper<CouponAffiliateV2> qw = new QueryWrapper<>();
        qw.in("CouponID", couponIDs)
          .select("id", "CouponID", "CouponCenterRuleNo", "PartTimeList", "PlatformRuleID",
                  "Type", "Name", "Subtitle", "DPTList", "ConsumerHotline", "UseDesc",
                  "DiscountAmount", "InsteadTime", "ReduceMoney", "Deductible",
                  "ExchangeInfo", "YouHuiInfo", "InsteadMoney", "Subsidy",
                  "UseChannelList");
        return getList(qw);
    }
}
