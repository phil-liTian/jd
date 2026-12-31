package com.jd.mallcoo.crm.enums;

/**
 * 作废状态
 *
 * @author yuanchengman
 * @date 2021-03-01
 */
public enum DiscardStatusEnum implements CommonEnum {
    /**
     * 未设置
     */
    NONE(0, "未设置"),
    /**
     * 正常（未废弃）
     */
    UN_DISCARD(1, "正常"),
    /**
     * 废弃
     */
    DISCARD(2, "废弃");

    DiscardStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    private final int code;
    private final String desc;

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
