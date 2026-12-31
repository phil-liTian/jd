package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 绿能数据来源类型
 */
public enum EnergyDataSourceEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    DATA_SOURCE(100, "一期刷数据"),
    BIND_CAR_DATA_SOURCE(101, "一期绑车牌数据"),
    ;

    private final int code;
    private final String desc;

    EnergyDataSourceEnum(int code, String desc) {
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
        EnergyDataSourceEnum[] prints = EnergyDataSourceEnum.values();
        for (EnergyDataSourceEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static EnergyDataSourceEnum getEnum(int code) {
        EnergyDataSourceEnum[] o = EnergyDataSourceEnum.values();
        for (EnergyDataSourceEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
