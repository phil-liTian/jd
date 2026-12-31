package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 兑换类型
 */
public enum ExchangeTypeEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    SAPLING(1,"兑换树苗"),
    CARBON(2,"兑换碳"),
    BONUS(3,"兑换积分"),
    GIFT(4,"兑换礼品"),
    FUND(5,"兑换公益金"),
    ;

    private final int code;
    private final String desc;

    ExchangeTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }

    public static String getDesc(int code) {
        ExchangeTypeEnum[] prints = ExchangeTypeEnum.values();
        for (ExchangeTypeEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static ExchangeTypeEnum getEnum(int code) {
        ExchangeTypeEnum[] o = ExchangeTypeEnum.values();
        for (ExchangeTypeEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
