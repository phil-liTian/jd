package com.jd.mallcoo.common.enums;

/** 样本级标注状态。 */
public enum AnnotationSampleStatusEnum implements CommonEnum {
    NOT_REQUIRED(1, "无需标注"),
    DISPATCHED(2, "已派发标注"),
    VALID(3, "标注完成"),
    INVALID(4, "已打标签并排除");

    private final Integer code;
    private final String desc;

    AnnotationSampleStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
