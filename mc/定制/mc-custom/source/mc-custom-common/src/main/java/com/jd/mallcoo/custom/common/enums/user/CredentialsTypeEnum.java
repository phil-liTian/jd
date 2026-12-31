package com.jd.mallcoo.custom.common.enums.user;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2023-03-31
 */
public enum CredentialsTypeEnum implements CommonEnum {
    //     * 证件类型
    //     * 0:身份证
    //     * 1：军官证
    //     * 2：护照
    //     * 3：港澳居民通行证
    //     * 4：台湾居民通行证
    //     * 5：其他
    NIL(0,"未配置"),
    ID_CARD(1,"身份证"),
    OFFICER(2,"军官证"),
    PASSPORT(3,"护照"),
    HANG_KONG_AND_MACAO_RESIDENT_PASS(4,"港澳居民通行证"),
    TAIWAN_RESIDENT_PASS(5,"台湾居民通行证"),
    OTHER(6,"其他");
    private final int code;
    private final String desc;

    CredentialsTypeEnum(int code, String desc) {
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
