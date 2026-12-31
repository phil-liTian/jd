package com.jd.mallcoo.custom.common.enums.dfxtd;

import com.jd.mallcoo.custom.common.enums.CommonEnum;


public enum RecordTypeEnum implements CommonEnum {
    /**
     * 无意义
     */
    None(0, ""),

    Upgrade(1, "升级"),

    Protection(2, "保级"),
    ;

    private final int code;
    private final String desc;

    RecordTypeEnum(int code, String desc) {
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
