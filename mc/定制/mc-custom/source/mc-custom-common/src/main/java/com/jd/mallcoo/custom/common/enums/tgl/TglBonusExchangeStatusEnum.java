package com.jd.mallcoo.custom.common.enums.tgl;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:16
 * @Desc
 */
public enum TglBonusExchangeStatusEnum implements CommonEnum {
    /**
     * 兑换失败
     */
    FAILED(-1,"兑换失败"),

    /**
     * 兑换成功
     */
    SUCCESS(1, "兑换成功"),

    /**
     * 已退单
     */
    REFUND(2,"兑换退还");
    private final int code;
    private final String desc;

    TglBonusExchangeStatusEnum(int code, String desc) {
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
}
