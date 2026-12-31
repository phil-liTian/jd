package com.jd.mallcoo.cardvoucher.mp.website.config;

import lombok.Getter;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Configuration;

/**
 * 配置信息管理
 * 管理系统所有配置项
 */
@Slf4j
@Getter
@Configuration
public class WebConfig {

    // ==================== 固定配置 ====================

    /**
     * 系统ID
     */
    public static final String SYSTEM_ID = "Coupon_MPAPI";

    /**
     * 系统名称
     */
    public static final String SYSTEM_NAME = "卡券系统后台接口";

    // ==================== 动态配置（从配置文件读取）====================

    @Value("${service.load.url:}")
    private String loadUrl;

    @Value("${site.domain:}")
    private String siteDomain;

    @Value("${service.mp.auth:}")
    private String serviceMpAuth;

    @Value("${site.passport:}")
    private String sitePassport;

    @Value("${site.pmsn:}")
    private String sitePmsn;

    @Value("${service.op.service:}")
    private String serviceOpService;

    @Value("${service.eyes:}")
    private String serviceEyes;

    @Value("${site.js.base.path:}")
    private String siteJsBasePath;

    @Value("${site.js.base.path2:}")
    private String siteJsBasePath2;

    @Value("${site.upload:}")
    private String siteUpload;

    @Value("${site.upload.web:}")
    private String siteUploadWeb;

    @Value("${upload.base.key:}")
    private String uploadBaseKey;

    @Value("${site.i1:}")
    private String siteI1;

    @Value("${site.config:}")
    private String siteConfig;

    @Value("${api.home10:}")
    private String apiHome10;

    @Value("${service.user:}")
    private String serviceUser;

    @Value("${site.mp.home:}")
    private String siteMpHome;

    @Value("${site.domain.res:}")
    private String siteDomainRes;

    @Value("${site.domain.mp.res:}")
    private String siteDomainMpRes;

    @Value("${site.mp:}")
    private String siteMp;

    // ==================== 其他站点URL ====================

    @Value("${site.mp.lottery:}")
    private String siteMpLottery;

    @Value("${site.mp.tuan:}")
    private String siteMpTuan;

    @Value("${site.mp.user:}")
    private String siteMpUser;

    @Value("${site.mp.gift:}")
    private String siteMpGift;

    @Value("${site.mp.content:}")
    private String siteMpContent;

    @Value("${site.mp.incentive:}")
    private String siteMpIncentive;

    @Value("${site.mp.coupon:}")
    private String siteMpCoupon;

    @Value("${site.gift.card:}")
    private String siteGiftCard;

    @Value("${site.mp.mallcoo.coupon:}")
    private String siteMpMallcooCoupon;

    @Value("${site.mp.wx.coupon:}")
    private String siteMpWxCoupon;

    @Value("${site.weixin.coupon.add:}")
    private String siteWeixinCouponAdd;

    @Value("${site.mp.coupon.wushang:}")
    private String siteMpCouponWuShang;

    @Value("${site.mp.coupon.enjoyit:}")
    private String siteMpCouponEnjoyit;

    @Value("${site.mp.coupon.kechuan:}")
    private String siteMpCouponKeChuan;

    @Value("${site.mp.coupon.yunshanfu:}")
    private String siteMpCouponYunShanFu;

    @Value("${site.mp.coupon.ikea:}")
    private String siteMpCouponIKEA;

    @Value("${site.mp.coupon.code.export:}")
    private String siteMpCouponCodeExport;

    @Value("${site.mp.cat.coupon:}")
    private String siteMpCatCoupon;

    @Value("${site.mp.shopping:}")
    private String siteMpShopping;

    @Value("${service.coupon.code.export:}")
    private String serviceCouponCodeExport;

    @Value("${service.mall:}")
    private String serviceMall;

    @Value("${site.mp.liteapp:}")
    private String siteMpLiteapp;

    // ==================== API接口数据 ====================

    @Value("${site.lottery:}")
    private String siteLottery;

    @Value("${service.coupon2:}")
    private String serviceCoupon2;

    // ==================== 其他配置 ====================

    @Value("${img.folder:}")
    private String imgFolder;

    @Value("${default.src:}")
    private String defaultSrc;

    @Value("${search_minute:}")
    private String searchMinute;

    @Value("${excel.support.type:xlsx,xls}")
    private String excelSupportType;

    @Value("${es.one.get.max:10000}")
    private String esOneGetMax;

    @Value("${es.cardvoucherinfo.timing.count:5000}")
    private String esCardVoucherInfoTimingCount;

    @Value("${max.grouprule.edit.joinmall.sendcoupon.count:1000}")
    private String maxGroupRuleEditJoinMallSendCouponCount;

    public int getEsCardVoucherInfoTimingCountInt() {
        return Integer.valueOf(esCardVoucherInfoTimingCount);
    }

    public int getEsOneGetMaxInt() {
        return Integer.valueOf(esOneGetMax);
    }

    public int getSearchMinuteInt() {
        return Integer.parseInt(searchMinute);
    }


}
