package com.jd.mallcoo.custom.common.enums.wy;


import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 定制组件类型
 */
public enum WuYueComponentTypeEnum implements CommonEnum {

    /**
     * 最新活动
     */
     LATEST_EVENT(1, "最新活动"),

    /**
     * 潮圈
     */
    FASHION(2, "潮圈"),

    /**
     * 潮品尖货
     */
    BAST_SALE(3, "潮品尖货"),

    /**
     * 潮物交易
     */
    BEST_TRADING(4, "潮物交易"),

    /**
     * 推荐
     */
    RECOMMEND(5, "推荐");
    private final int code;
    private final String desc;

    WuYueComponentTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static String getDesc(int code) {
        WuYueComponentTypeEnum[] prints = WuYueComponentTypeEnum.values();
        for (WuYueComponentTypeEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }

    public static WuYueComponentTypeEnum getEnum(int code) {
        WuYueComponentTypeEnum[] o = WuYueComponentTypeEnum.values();
        for (WuYueComponentTypeEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
    
    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
