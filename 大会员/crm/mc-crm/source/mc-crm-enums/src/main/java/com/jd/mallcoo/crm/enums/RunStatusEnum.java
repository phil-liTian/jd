package com.jd.mallcoo.crm.enums;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-30
 */
public enum RunStatusEnum {

    /**
     * 待运行
     */
    NONE(0),
    /**
     * 运行完成
     */
    FINISHED(1),
    /**
     * 运行中
     */
    RUNNING(2);

    /**
     * 枚举值
     */
    private final int code;

    private static final RunStatusEnum[] VALUES = RunStatusEnum.values();

    RunStatusEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

    public static RunStatusEnum getEnum(int code) {
        for (RunStatusEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
