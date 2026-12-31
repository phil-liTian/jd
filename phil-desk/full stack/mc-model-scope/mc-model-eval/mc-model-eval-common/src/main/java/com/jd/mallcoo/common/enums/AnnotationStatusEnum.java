package com.jd.mallcoo.common.enums;

/** 任务级标注状态。 */
public enum AnnotationStatusEnum implements CommonEnum {
    NOT_CREATED(1, "未创建"),
    CREATING(2, "创建中"),
    DISPATCHED(3, "已派发"),
    CALLBACK_RECEIVING(4, "回流中"),
    FINISHED(5, "已完成"),
    FAILED(6, "失败");

    private final Integer code;
    private final String desc;

    AnnotationStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
