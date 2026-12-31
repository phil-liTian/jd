package com.jd.mallcoo.custom.common.enums;

/**
 * 停车记录状态枚举
 *
 * @author mallcoo
 */
public enum ParkingStatusEnum implements CommonEnum {
    /**
     * 停车中
     */
    PARKING(1, "停车中"),
    /**
     * 已缴费
     */
    PAID(2, "已缴费"),
    /**
     * 已出场
     */
    EXITED(3, "已出场");

    private final int code;
    private final String desc;

    ParkingStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static String getDesc(int code) {
        ParkingStatusEnum[] values = ParkingStatusEnum.values();
        for (ParkingStatusEnum status : values) {
            if (status.getCode() == code) {
                return status.getDesc();
            }
        }
        return null;
    }

    public static ParkingStatusEnum getByCode(int code) {
        ParkingStatusEnum[] values = ParkingStatusEnum.values();
        for (ParkingStatusEnum status : values) {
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