package com.jd.mallcoo.crm.enums;

public enum SyncStateEnum {
    /**
     * 不存在
     */
    NOT_EXIST(0,"不存在"),
    /**
     *处理中
     */
    PROCESSING(1,"处理中"),
    /**
     *成功
     */
    SUCCESS(2,"成功"),
    /**
     * 失败
     */
    FAIL(3,"失败");

    SyncStateEnum(int code, String desc) {
        this.code = code;
        this.desc=desc;
    }
    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    private static final SyncStateEnum[] VALUES = SyncStateEnum.values();

    public static SyncStateEnum getEnum(int code) {
        for (SyncStateEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
