package com.jd.mallcoo.tuan.common.enums;

/**
 * 拼团状态
 */
public enum GroupStatus implements CommonEnum {
    /**
     * 空
     */
    None(0, "空"),

    /**
     * 待开团
     */
    WaitOpen(10, "待开团"),

    /**
     * 待拼单
     */
    Spelling(20, "待拼单"),

    /**
     * 拼单失败
     */
    SpellFailed(30, "拼单失败"),

    /**
     * 拼单成功
     */
    SpellSuccess(40, "拼单成功");

    private final int code;
    private final String desc;

    GroupStatus(int code, String desc) {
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
