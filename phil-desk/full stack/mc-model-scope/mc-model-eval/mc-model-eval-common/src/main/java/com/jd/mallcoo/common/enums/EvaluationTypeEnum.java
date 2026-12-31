package com.jd.mallcoo.common.enums;

/** 评估类型。 */
public enum EvaluationTypeEnum implements CommonEnum {
    EXTRACTION(1, "识别"),
    CLASSIFICATION(2, "分类"),
    FULL_TEXT(3, "全文本");

    private final Integer code;
    private final String desc;

    EvaluationTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
