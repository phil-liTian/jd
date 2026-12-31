package com.jd.mallcoo.common.enums;

/** 评测集源文件生成状态，仅用于后台任务并发控制和失败排查。 */
public enum EvaluationSetSourceFileStatusEnum implements CommonEnum {
    NOT_GENERATED(1, "未生成"),
    GENERATING(2, "生成中"),
    READY(3, "已生成"),
    FAILED(4, "生成失败");

    private final Integer code;
    private final String desc;

    EvaluationSetSourceFileStatusEnum(Integer code, String desc) {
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
