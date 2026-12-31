package com.jd.mallcoo.custom.common.enums.dfxtd;

import com.jd.mallcoo.custom.common.enums.CommonEnum;


public enum MemberUPStatusEnum implements CommonEnum {
    /**
     * 无意义
     */
    None(0, ""),

    Success(1, "执行成功"),

    UP_Fail(2, "升级失败"),

    Protection_Fail(3, "保级失败"),

    Fail(4, "执行失败");

    private final int code;
    private final String desc;

    MemberUPStatusEnum(int code, String desc) {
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
