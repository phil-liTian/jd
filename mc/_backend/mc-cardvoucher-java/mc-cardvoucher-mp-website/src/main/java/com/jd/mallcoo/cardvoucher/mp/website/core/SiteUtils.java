package com.jd.mallcoo.cardvoucher.mp.website.core;

import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.mp.website.config.WebConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * 站点工具类
 * 提供后台展示相关的工具方法
 */
@Component
public class SiteUtils {

    @Autowired
    private WebConfig webConfig;

    /**
     * 格式化后台展示的券码（券明细列表）
     *
     * @param vcode     券码
     * @param useState  使用状态
     * @param vcodeShow 是否显示券码
     * @return 格式化后的券码
     */
    public  String formatMPVCode(String vcode, UseCouponState useState, boolean vcodeShow) {
        return CouponBusiness.formatMpVCode(vcode, useState, vcodeShow);
    }

    /**
     * 获取券明细列表中的跳转券模板url
     *
     * @param coupon 券明细实体
     * @return 跳转URL
     */
    public  String getCouponDetailListToRuleUrl(CardVoucherInfo coupon) {
        String toRuleUrl = "";
        switch (coupon.getPlatformType()) {
            case 1: // 猫酷券
                if (coupon.getLevelType() == LevelType.Mall.getCode()) {
                    toRuleUrl = String.format("/CardVoucher/CardVoucherEdit?cvrid=%s&mallID=%s&cvTypeID=%s&groupID=1",
                            coupon.getCardVoucherRuleID(), coupon.getMallID(), coupon.getType());
                } else {
                    toRuleUrl = String.format("/GroupRule/CardVoucherView?cvrid=%s&mgroupID=%s&cvTypeID=%s",
                            coupon.getCardVoucherRuleID(), coupon.getGroupID(), coupon.getType());
                }
                break;
            case 3: // 微信券
                toRuleUrl = String.format("%sCardVoucherRule/List?&mallID=%s", 
                        webConfig.getSiteMpWxCoupon(), coupon.getMallID());
                break;
            case 5: // 武商券
                toRuleUrl = String.format("%srule?mallID=%s", 
                        webConfig.getSiteMpCouponWuShang(), coupon.getMallID());
                break;
            case 6: // 云闪付券
                toRuleUrl = String.format("%sCardVoucher/CardVoucherList?mallID=%s&groupID=1",
                        webConfig.getSiteMpCouponYunShanFu(), coupon.getMallID());
                break;
            case 7: // 昂捷券
                toRuleUrl = String.format("%srule?mallID=%s", 
                        webConfig.getSiteMpCouponEnjoyit(), coupon.getMallID());
                break;
            case 8: // 科传券
                toRuleUrl = String.format("%srule?mallID=%s", 
                        webConfig.getSiteMpCouponKeChuan(), coupon.getMallID());
                break;
            default:
                break;
        }

        return toRuleUrl;
    }
}
