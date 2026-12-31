package com.jd.mallcoo.common.enums;

/** 报告类型。 */
public enum ReportTypeEnum implements CommonEnum {
    MODEL_ONLY(1, "模型差异报告"),
    WITH_GROUND_TRUTH(2, "人工真值报告");

    private final Integer code;
    private final String desc;

    ReportTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
