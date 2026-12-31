package com.jd.mallcoo.custom.common.enums.th.NationalCoupon;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2025-08-21
 */
public enum UserGroupEnum implements CommonEnum {

    /**
     * 不限制
     */
    NONE(0, "不限制"),
    /**
     * 非登录用户
     */
    VISITOR(1,"非登录用户"),

    /**
     *登录用户
     */
    USER(2,"登录用户"),
    /**
     * 非会员
     */
    NOT_MEMBER(3,"非会员"),
    /**
     * 非会员
     */
    MEMBER(4,"会员");

    private final int code;
    private final String desc;

    UserGroupEnum(int code, String desc) {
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
