package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

public enum LeaseDeviceTypeEnum implements CommonEnum {
    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    CAR(1,"车"),
    UMBRELLA(2,"雨伞"),
    WHEELCHAIR(3,"轮椅"),
    CABINET(4,"柜子"),
    TISSUE(5,"纸巾机");

    private final int code;
    private final String desc;

    LeaseDeviceTypeEnum(int code, String desc) {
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

    public static String getDesc(int code) {
        LeaseDeviceTypeEnum[] prints = LeaseDeviceTypeEnum.values();
        for (LeaseDeviceTypeEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static LeaseDeviceTypeEnum getEnum(int code) {
        LeaseDeviceTypeEnum[] o = LeaseDeviceTypeEnum.values();
        for (LeaseDeviceTypeEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}