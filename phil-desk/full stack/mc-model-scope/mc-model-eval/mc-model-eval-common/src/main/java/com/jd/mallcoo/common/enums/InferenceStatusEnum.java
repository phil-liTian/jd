package com.jd.mallcoo.common.enums;

/** 单样本推理状态。 */
public enum InferenceStatusEnum implements CommonEnum {
    INITIALIZING(0, "初始化中"),
    PENDING(1, "待处理"),
    PROCESSING(2, "处理中"),
    SUCCEEDED(3, "已完成");

    private final Integer code;
    private final String desc;

    InferenceStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
