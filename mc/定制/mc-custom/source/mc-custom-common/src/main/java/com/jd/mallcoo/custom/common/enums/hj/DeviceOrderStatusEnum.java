package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

public enum DeviceOrderStatusEnum implements CommonEnum {

    FAIL(0,"失败"),
    IN_USE(1,"使用中"),
    RETURNED(2,"已归还"),
    WAIT_RETRY(3, "等待重试"),
    TIME_OUT(4, "接口超时"),
    NOT_FOUND(5, "未查询到订单"),
    ;

    private final int code;
    private final String desc;

    DeviceOrderStatusEnum(int code, String desc) {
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
        DeviceOrderStatusEnum[] prints = DeviceOrderStatusEnum.values();
        for (DeviceOrderStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static DeviceOrderStatusEnum getEnum(int code) {
        DeviceOrderStatusEnum[] o = DeviceOrderStatusEnum.values();
        for (DeviceOrderStatusEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }

}
