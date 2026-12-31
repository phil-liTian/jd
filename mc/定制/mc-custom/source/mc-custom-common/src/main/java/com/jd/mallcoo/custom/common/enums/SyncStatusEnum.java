package com.jd.mallcoo.custom.common.enums;

/**
 * 同步状态枚举
 *
 * @author mallcoo
 */
public enum SyncStatusEnum implements CommonEnum {
    /**
     * 待同步
     */
    PENDING(1, "待同步"),
    /**
     * 同步成功
     */
    SUCCESS(2, "同步成功"),
    /**
     * 同步失败
     */
    FAILED(3, "同步失败");

    private final int code;
    private final String desc;

    SyncStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static String getDesc(int code) {
        SyncStatusEnum[] values = SyncStatusEnum.values();
        for (SyncStatusEnum status : values) {
            if (status.getCode() == code) {
                return status.getDesc();
            }
        }
        return null;
    }

    public static SyncStatusEnum getByCode(int code) {
        SyncStatusEnum[] values = SyncStatusEnum.values();
        for (SyncStatusEnum status : values) {
            if (status.getCode() == code) {
                return status;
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