package com.jd.mallcoo.mall.enums;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/26 10:35
 */
public enum MaintenanceStatusEnum {


    /**
     * 空缺
     */
    NONE(1, "空缺"),

    /**
     * 正常
     */
    NORMAL(2, "正常"),

    /**
     * 即将到期
     */
    DUE_SOON(4, "即将到期"),

    /**
     * 已延期
     */
    DELAYED(8, "已延期"),

    /**
     * 已过期
     */
    EXPIRED(16, "已过期"),

    /**
     * 已停用
     */
    DEACTIVATED(32, "已停用"),

    /**
     * 待审核
     */
    WAIT_AUDIT(64, "待审核");


    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    MaintenanceStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static MaintenanceStatusEnum getEnum(int code) {
        for (MaintenanceStatusEnum e : MaintenanceStatusEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
