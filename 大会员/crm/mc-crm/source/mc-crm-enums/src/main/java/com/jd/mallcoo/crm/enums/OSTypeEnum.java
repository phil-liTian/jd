package com.jd.mallcoo.crm.enums;

/**
 * @author zzc
 * 操作系统类型
 */
public enum OSTypeEnum {
    /**
     * 未设置
     */
    NONE(0),
    /**
     *安卓|1
     */
    Android(1),
    /**
     *苹果|2
     */
    IOS(2),
    /**
     * 网站|3
     */
    Web(3);

    private int code;

    OSTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return this.code;
    }
}
