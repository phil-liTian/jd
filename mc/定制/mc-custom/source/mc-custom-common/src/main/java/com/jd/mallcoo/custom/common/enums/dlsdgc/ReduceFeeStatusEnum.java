package com.jd.mallcoo.custom.common.enums.dlsdgc;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2022-03-14
 */
public enum ReduceFeeStatusEnum implements CommonEnum {
    ReturnedFail(-3,"退还失败"),
    Timeout(-2,"扣减超时"),
    Failed(-1,"扣减失败"),
    UnReduce(0,"未扣减"),
    Reduced(1,"扣减成功"),
    Returned(2,"退还成功");


    private final int code;
    private final String desc;

    ReduceFeeStatusEnum(int code, String desc) {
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
}
