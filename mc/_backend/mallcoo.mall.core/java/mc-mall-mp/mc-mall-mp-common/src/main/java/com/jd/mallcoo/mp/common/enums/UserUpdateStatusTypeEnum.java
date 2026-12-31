package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 用户更新状态类型枚举
 *
 * @author mallcoo
 */
public enum UserUpdateStatusTypeEnum implements CommonEnum {
    /**
     * 用户解冻或者冻结
     */
    USER(0, "用户解冻或者冻结"),
    /**
     * 会员解冻或者冻结
     */
    MALL_CARD(1, "会员解冻或者冻结"),
    /**
     * 商户解冻或者冻结
     */
    SHOP(2, "商户解冻或者冻结");

    private final int code;
    private final String desc;

    UserUpdateStatusTypeEnum(int code, String desc) {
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
