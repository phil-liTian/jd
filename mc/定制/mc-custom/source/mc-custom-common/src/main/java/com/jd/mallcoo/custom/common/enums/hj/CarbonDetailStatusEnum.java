package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 碳明细发放状态
 */
public enum CarbonDetailStatusEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    SUCCESS(1,"发放成功"),
    FAIL(2,"发放失败"),
    ;

    private final int code;
    private final String desc;

    CarbonDetailStatusEnum(int code, String desc) {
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
        CarbonDetailStatusEnum[] prints = CarbonDetailStatusEnum.values();
        for (CarbonDetailStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static CarbonDetailStatusEnum getEnum(int code) {
        CarbonDetailStatusEnum[] o = CarbonDetailStatusEnum.values();
        for (CarbonDetailStatusEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
