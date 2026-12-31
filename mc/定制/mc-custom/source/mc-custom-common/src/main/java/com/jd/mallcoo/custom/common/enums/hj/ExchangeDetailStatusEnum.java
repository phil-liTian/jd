package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 兑换状态
 */
public enum ExchangeDetailStatusEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    SUCCESS(1,"发放成功"),
    FAIL(2,"发放失败"),
    ;

    private final int code;
    private final String desc;

    ExchangeDetailStatusEnum(int code, String desc) {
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
        ExchangeDetailStatusEnum[] prints = ExchangeDetailStatusEnum.values();
        for (ExchangeDetailStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static ExchangeDetailStatusEnum getEnum(int code) {
        ExchangeDetailStatusEnum[] o = ExchangeDetailStatusEnum.values();
        for (ExchangeDetailStatusEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
