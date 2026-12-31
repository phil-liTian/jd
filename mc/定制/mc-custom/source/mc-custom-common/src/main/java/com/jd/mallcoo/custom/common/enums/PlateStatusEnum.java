package com.jd.mallcoo.custom.common.enums;

/**
 * 虚拟车牌状态枚举
 *
 * @author mallcoo
 */
public enum PlateStatusEnum implements CommonEnum {
    /**
     * 活跃状态
     */
    ACTIVE(1, "活跃"),
    /**
     * 已过期
     */
    EXPIRED(2, "已过期");

    private final int code;
    private final String desc;

    PlateStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static String getDesc(int code) {
        PlateStatusEnum[] values = PlateStatusEnum.values();
        for (PlateStatusEnum status : values) {
            if (status.getCode() == code) {
                return status.getDesc();
            }
        }
        return null;
    }

    public static PlateStatusEnum getByCode(int code) {
        PlateStatusEnum[] values = PlateStatusEnum.values();
        for (PlateStatusEnum status : values) {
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