package com.jd.mallcoo.cardvoucher.mp.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券中心 - 券附属模板表 仓储
 * 对应 C#: CouponAffiliateRepositoryAsync (Mc.CardVoucher.MP.Repository.CouponCenter)
 */
@Repository
@Deprecated
public class CouponAffiliateRepository extends ExtCardVoucherBaseRepository<CouponAffiliate, String> {

    /**
     * 获取基础列的券附属模板信息列表
     *
     * @param couponIdList 券ID集合
     * @return 券附属信息列表
     */
    public List<CouponAffiliate> getPageList(List<Long> couponIdList) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.in("CouponID", couponIdList)
                .select("_id", "CouponCenterRuleID", "CouponCenterRuleNo", "CouponID",
                        "SingleCosts", "Subsidy", "Subtitle",
                        "DiscountAmount", "InsteadMoney", "InsteadTime", "Deductible", "ReduceMoney",
                        "ExchangeInfo", "YouHuiInfo", "Desc", "Type",
                        "PartTimeList", "DPTList", "IsAllApplyBusiness", "ApplyChannelList", "UseDesc",
                        "GroupRuleNo", "ShopRuleNo", "DonationCount");
        return getList(qw);
    }

    /**
     * 获取基础列的券附属模板信息列表【导出使用】
     *
     * @param couponIdList 券ID集合
     * @return 券附属信息列表
     */
    public List<CouponAffiliate> getExportList(List<Long> couponIdList) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.in("CouponID", couponIdList)
                .select("_id", "CouponCenterRuleID", "CouponCenterRuleNo",
                        "GroupRuleNo", "CouponID", "SingleCosts", "Subsidy", "Subtitle",
                        "DiscountAmount", "InsteadMoney", "InsteadTime", "Deductible",
                        "ReduceMoney", "ExchangeInfo", "YouHuiInfo", "Desc",
                        "PartTimeList", "DPTList", "IsAllApplyBusiness", "ApplyChannelList");
        return getList(qw);
    }

    /**
     * 获取券对应的模板编号列表
     *
     * @param couponIds 券ID集合
     * @return 券附属信息列表
     */
    public List<CouponAffiliate> getRuleNoList(List<Long> couponIds) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.in("CouponID", couponIds)
                .select("CouponID", "PlatformRuleNo", "CouponCenterRuleNo", "GroupRuleNo");
        return getList(qw);
    }

    /**
     * 根据券ID获取其对应的附属信息明细
     *
     * @param couponId 券ID
     * @return 券附属信息
     */
    public CouponAffiliate getDetailByCouponId(Long couponId) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.eq("CouponID", couponId);
        return get(qw);
    }
}
