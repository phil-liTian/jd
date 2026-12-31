package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * 数据状态枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-08-24
 */
public enum BizStatusEnum implements CommonEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 正常
     */
    NORMAL(1, "正常"),
    /**
     * 已冻结
     */
    FREEZED(2, "已冻结"),
    /**
     * 已删除
     */
    DELETED(3, "已删除");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    BizStatusEnum(int code, String desc) {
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
