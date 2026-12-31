package com.jd.mallcoo.invoicecenter.common.enums;

/**
 * @author : penghaiqing3
 * @date : 2024/03/14 17:00
 * @desc : 基础数据类型
 */
public enum FieldTypeEnum implements CommonEnum {
    /**
     * 文本
     */
    Text(1, "文本"),

    /**
     * 选择项
     */
    Select(2, "选择项");

    private final int code;
    private final String desc;

    FieldTypeEnum(int code, String desc) {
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
