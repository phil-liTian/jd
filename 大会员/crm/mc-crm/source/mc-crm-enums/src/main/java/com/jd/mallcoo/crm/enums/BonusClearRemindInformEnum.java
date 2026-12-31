package com.jd.mallcoo.crm.enums;

/**
 * 积分清零提醒类型
 *
 * @author gelian
 * @date 2020/9/4 15:41
 */
public enum BonusClearRemindInformEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 积分清零提醒
     */
    REMIND(1, "积分清零提醒"),

    /**
     * 积分清零通知
     */
    INFORM(2, "积分清零通知"),

    ;


    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    BonusClearRemindInformEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
}
