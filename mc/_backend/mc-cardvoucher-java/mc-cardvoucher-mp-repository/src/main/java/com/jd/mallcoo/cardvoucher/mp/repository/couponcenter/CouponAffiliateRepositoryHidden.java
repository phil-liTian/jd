package com.jd.mallcoo.cardvoucher.mp.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.repository.mongohidden.ExtCardVoucherHiddenBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券中心 - 券附属模板表 仓储 - 隐藏节点
 * 对应 C#: CouponAffiliateRepositoryAsync_Hidden
 */
@Repository
public class CouponAffiliateRepositoryHidden extends ExtCardVoucherHiddenBaseRepository<CouponAffiliate, String> {

    /**
     * 获取基础列的券附属模板信息列表【导出使用】
     *
     * @param couponIDList 券ID集合
     * @return 券附属模板信息列表
     */
    public List<CouponAffiliate> getExportList(List<Long> couponIDList) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.in("CouponID", couponIDList)
                .select("_id", "CouponCenterRuleID", "CouponCenterRuleNo",
                        "GroupRuleNo", "CouponID", "SingleCosts", "Subsidy", "Subtitle",
                        "DiscountAmount", "InsteadMoney", "InsteadTime", "Deductible",
                        "ReduceMoney", "ExchangeInfo", "YouHuiInfo", "Desc",
                        "PartTimeList", "DPTList", "IsAllApplyBusiness", "ApplyChannelList");
        return getList(qw);
    }
}
