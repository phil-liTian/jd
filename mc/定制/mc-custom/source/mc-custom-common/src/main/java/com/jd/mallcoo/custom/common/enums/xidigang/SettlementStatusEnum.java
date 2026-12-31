package com.jd.mallcoo.custom.common.enums.xidigang;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 结算单 类型枚举
 */
public enum SettlementStatusEnum implements CommonEnum {

    /**
     * 草稿
     */
    DRAFT(0,"草稿"),
    /**
     * 已推送
     */
    PUSHED(1,"已推送"),
    /**
     * 已截止
     */
    DEADLINE(2,"已截止"),
    /**
     * 已作废
     */
    INVALID(3,"已作废");
    private final int code;
    private final String desc;

    SettlementStatusEnum(int code, String desc) {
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
        SettlementStatusEnum[] prints = SettlementStatusEnum.values();
        for (SettlementStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }

}
