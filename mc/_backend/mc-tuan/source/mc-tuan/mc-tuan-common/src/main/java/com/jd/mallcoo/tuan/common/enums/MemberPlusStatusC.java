package com.jd.mallcoo.tuan.common.enums;

/**
 * 付费会员状态枚举_ShardServiceClient
 */
public enum MemberPlusStatusC implements CommonEnum {
    Never(1, "从未"),
    Take_Effect(2, "生效中"),
    Expire(3, "已过期"),
    Freeze(4, "已冻结");

    private final int code;
    private final String desc;

    MemberPlusStatusC(int code, String desc) {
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
