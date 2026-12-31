package com.jd.mallcoo.common.enums;

/** 评测集异步导入状态。 */
public enum EvaluationSetStatusEnum implements CommonEnum {
    IMPORTING(1, "导入中"),
    READY(2, "可使用"),
    FAILED(3, "导入失败");

    private final Integer code;
    private final String desc;

    EvaluationSetStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
