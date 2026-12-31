package com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.RemarkNode;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Collection;
import java.util.List;

/**
 * 券中心 - 券附属模板表仓储
 * 对应 C#: CouponAffiliateRepositoryAsync (Mc.Coupon.API.Repository)
 */
@Repository
public class CouponAffiliateRepository extends ExtCardVoucherBaseRepository<CouponAffiliate, String> {

    /**
     * 获取券对应的附属规则信息【核销接口专用】
     */
    public List<CouponAffiliate> getListForUse(Collection<Long> couponIDs) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.in("CouponID", couponIDs)
          .select("id", "CouponID", "CouponCenterRuleNo", "Name", "IsThirdVCode", "Type",
                  "Verification", "IsPwdForVerify", "PartTimeList", "DPTList",
                  "IsAllApplyBusiness", "ApplyChannelList", "Deductible");
        return getList(qw);
    }

    /**
     * 根据券ID获取券对应的附属信息
     */
    public CouponAffiliate getByCouponID(long couponID) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.eq("CouponID", couponID);
        // 排除字段：MySQL中不支持exclude，改用全量查询（字段不多时可接受）
        return get(qw);
    }

    /**
     * 获取券对应的附属规则信息【CheckVCode接口专用】
     */
    public CouponAffiliate getTopForCheckVCode(long couponID) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.eq("CouponID", couponID)
          .select("id", "CouponID", "Verification", "PartTimeList", "PlatformRuleID",
                  "Type", "Name", "Subtitle", "DPTList", "ConsumerHotline", "UseDesc",
                  "DiscountAmount", "InsteadTime", "ReduceMoney", "Deductible",
                  "ExchangeInfo", "YouHuiInfo", "InsteadMoney", "Subsidy",
                  "IsAllApplyBusiness", "ApplyChannelList", "`Desc`");
        return get(qw);
    }

    /**
     * 批量获取券对应的附属规则信息【CheckVCode接口专用】
     */
    public List<CouponAffiliate> getListForCheckVCode(Collection<Long> couponIDs) {
        QueryWrapper<CouponAffiliate> qw = new QueryWrapper<>();
        qw.in("CouponID", couponIDs)
          .select("id", "CouponID", "Verification", "PartTimeList", "PlatformRuleID",
                  "Type", "Name", "Subtitle", "DPTList", "ConsumerHotline", "UseDesc",
                  "DiscountAmount", "InsteadTime", "ReduceMoney", "Deductible",
                  "ExchangeInfo", "YouHuiInfo", "InsteadMoney", "Subsidy",
                  "IsAllApplyBusiness", "ApplyChannelList", "`Desc`");
        return getList(qw);
    }

    /**
     * 给备注字段赋值
     */
    public void setRemarkNode(long couponID, RemarkNode rn1, RemarkNode rn2, RemarkNode rn3, RemarkNode rn4) {
        UpdateWrapper<CouponAffiliate> uw = new UpdateWrapper<>();
        uw.eq("CouponID", couponID)
          .set("UpdateTime", LocalDateTime.now())
          .set("Remark1", rn1);

        if (rn2 != null) {
            uw.set("Remark2", rn2);
        }
        if (rn3 != null) {
            uw.set("Remark3", rn3);
        }
        if (rn4 != null) {
            uw.set("Remark4", rn4);
        }

        updateOne(uw);
    }

    /**
     * 回滚给备注字段的赋值
     */
    public void cancelSetRemarkNode(Collection<Long> couponIDs) {
        UpdateWrapper<CouponAffiliate> uw = new UpdateWrapper<>();
        uw.in("CouponID", couponIDs)
          .set("UpdateTime", LocalDateTime.now())
          .set("Remark1", null)
          .set("Remark2", null)
          .set("Remark3", null)
          .set("Remark4", null);

        updateOne(uw);
    }
}