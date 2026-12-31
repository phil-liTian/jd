package com.jd.mallcoo.common.enums;

/** 评估任务状态。 */
public enum EvaluationTaskStatusEnum implements CommonEnum {
    DRAFT(1, "草稿"),
    INFERENCING(2, "推理中"),
    DIFF_CALCULATED(5, "差异项计算完成"),
    LABELING(6, "标注中"),
    LABEL_FINISHED(7, "标注完成"),
    REPORT_GENERATED(8, "报告已生成");

    private final Integer code;
    private final String desc;

    EvaluationTaskStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}
