package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

public enum EnergySkinTypeEnum implements CommonEnum {
    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    One(1,"皮肤1"),
    Two(2,"皮肤2"),
    Three(3,"皮肤3"),
    Four(4,"皮肤4"),
    Five(5,"皮肤5");

    private final int code;
    private final String desc;

    EnergySkinTypeEnum(int code, String desc) {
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
        EnergySkinTypeEnum[] prints = EnergySkinTypeEnum.values();
        for (EnergySkinTypeEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static EnergySkinTypeEnum getEnum(int code) {
        EnergySkinTypeEnum[] o = EnergySkinTypeEnum.values();
        for (EnergySkinTypeEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}