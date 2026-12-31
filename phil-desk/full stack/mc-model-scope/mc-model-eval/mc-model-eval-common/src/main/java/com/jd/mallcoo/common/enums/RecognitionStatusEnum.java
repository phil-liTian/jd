package com.jd.mallcoo.common.enums;

/** mc-model-engine 识别状态。 */
public enum RecognitionStatusEnum implements CommonEnum {
    SUCCESS(1, "成功"),
    PARTIAL(2, "部分成功"),
    FAILED(3, "失败");

    private final Integer code;
    private final String desc;

    RecognitionStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
