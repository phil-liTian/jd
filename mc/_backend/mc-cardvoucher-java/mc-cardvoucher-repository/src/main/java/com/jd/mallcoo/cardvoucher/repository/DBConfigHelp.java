package com.jd.mallcoo.cardvoucher.repository;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import javax.annotation.PostConstruct;
import java.util.Map;

/**
 * 数据库链接配置类
 */
@Component
public class DBConfigHelp {

    /**
     * 卡券 ES
     */
    public static String ESDB_MP = "";

    /**
     * 卡券普通数据库[Coupon]
     */
    public static String MongoDB_MP_Coupon = "";

    /**
     * 卡券大数据数据库[Coupon_Ext]
     */
    public static String MongoDB_MP_Coupon_Ext = "";

    /**
     * 标准版猫酷数据库[SP_Mall]
     */
    public static String MongoDB_MP_SP_Mall = "";

    /**
     * 项目版猫酷数据库[Mallcoo]
     */
    public static String MongoDB_PP_Mallcoo = "";

    /**
     * 系统配置[Mallcoo]
     */
    public static String MongoDB_Config_Mallcoo = "";

    /**
     * 券中心数据库【CouponCenter】
     */
    public static String MongoDB_CouponCenter = "";

    @Value("${cardvoucher.esdb-mp:}")
    private String esdbMp;

    @Value("${cardvoucher.mongodb-mp-coupon:}")
    private String mongoDbMpCoupon;

    @Value("${cardvoucher.mongodb-mp-coupon-ext:}")
    private String mongoDbMpCouponExt;

    @Value("${cardvoucher.mongodb-mp-sp-mall:}")
    private String mongoDbMpSpMall;

    @Value("${cardvoucher.mongodb-pp-mallcoo:}")
    private String mongoDbPpMallcoo;

    @Value("${cardvoucher.mongodb-config-mallcoo:}")
    private String mongoDbConfigMallcoo;

    @Value("${cardvoucher.mongodb-coupon-center:}")
    private String mongoDbCouponCenter;

    @PostConstruct
    public void init() {
        ESDB_MP = esdbMp;
        MongoDB_MP_Coupon = mongoDbMpCoupon;
        MongoDB_MP_Coupon_Ext = mongoDbMpCouponExt;
        MongoDB_MP_SP_Mall = mongoDbMpSpMall;
        MongoDB_PP_Mallcoo = mongoDbPpMallcoo;
        MongoDB_Config_Mallcoo = mongoDbConfigMallcoo;
        MongoDB_CouponCenter = mongoDbCouponCenter;
    }

    /**
     * 初始化配置
     *
     * @param dic 配置字典
     */
    public static void init(Map<String, String> dic) {
        if (dic.containsKey("ESDB_MP")) {
            ESDB_MP = dic.get("ESDB_MP");
        }

        if (dic.containsKey("MongoDB_MP_Coupon")) {
            MongoDB_MP_Coupon = dic.get("MongoDB_MP_Coupon");
        }

        if (dic.containsKey("MongoDB_MP_Coupon_Ext")) {
            MongoDB_MP_Coupon_Ext = dic.get("MongoDB_MP_Coupon_Ext");
        }

        if (dic.containsKey("MongoDB_MP_SP_Mall")) {
            MongoDB_MP_SP_Mall = dic.get("MongoDB_MP_SP_Mall");
        }

        if (dic.containsKey("MongoDB_PP_Mallcoo")) {
            MongoDB_PP_Mallcoo = dic.get("MongoDB_PP_Mallcoo");
        }

        if (dic.containsKey("MongoDB_Config_Mallcoo")) {
            MongoDB_Config_Mallcoo = dic.get("MongoDB_Config_Mallcoo");
        }

        if (dic.containsKey("MongoDB_CouponCenter")) {
            MongoDB_CouponCenter = dic.get("MongoDB_CouponCenter");
        }
    }
}
