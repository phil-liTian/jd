package com.jd.mallcoo.common.enums;

/** mc-model-engine 识别记录来源类型。 */
public enum RecognitionSourceTypeEnum implements CommonEnum {
    PHOTOBONUS(1, "小票系统"),
    EVALUATION(2, "评估中心"),
    MODEL_TEST(3, "模型测试");

    private final Integer code;
    private final String desc;

    RecognitionSourceTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
