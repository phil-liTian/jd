package com.jd.mallcoo.custom.common.enums;

/**
 * 数据状态枚举
 *
 * @author mallcoo
 */
public enum BizStatusEnum implements CommonEnum {
    /**
     * 正常
     */
    NORMAL(1, "正常"),
    /**
     * 冻结
     */
    FROZEN(2, "冻结"),
    /**
     * 删除
     */
    DELETED(3, "删除");

    private final int code;
    private final String desc;

    BizStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static String getDesc(int code) {
        BizStatusEnum[] prints = BizStatusEnum.values();
        for (BizStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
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
