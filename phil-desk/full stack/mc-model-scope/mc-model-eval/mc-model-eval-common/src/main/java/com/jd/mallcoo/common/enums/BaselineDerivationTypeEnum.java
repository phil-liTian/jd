package com.jd.mallcoo.common.enums;

/** 迭代评测集的baseline生成方式。 */
public enum BaselineDerivationTypeEnum implements CommonEnum {
    ORIGINAL_WITH_GROUND_TRUTH(1, "baseline结果 + 人工真值"),
    CANDIDATE_WITH_GROUND_TRUTH(2, "推理模型结果 + 人工真值"),
    CANDIDATE_ONLY(3, "推理模型结果");

    private final Integer code;
    private final String desc;

    BaselineDerivationTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
