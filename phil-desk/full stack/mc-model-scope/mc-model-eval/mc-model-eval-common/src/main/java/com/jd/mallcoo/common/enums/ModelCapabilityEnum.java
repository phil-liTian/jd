package com.jd.mallcoo.common.enums;

/** mc-model-engine 预置能力域。 */
public enum ModelCapabilityEnum implements CommonEnum {
    RECEIPT_RECOGNITION(1, "票据识别"),
    CATEGORY_RECOGNITION(2, "分类"),
    CHECK_RECOGNITION(3, "核查识别"),
    SCANNER_RECOGNITION(4, "扫描仪识别");

    private final Integer code;
    private final String desc;

    ModelCapabilityEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
