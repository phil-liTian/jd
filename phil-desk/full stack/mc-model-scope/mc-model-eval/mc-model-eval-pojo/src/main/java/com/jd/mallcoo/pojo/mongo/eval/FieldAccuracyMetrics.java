package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

/** 单个评测字段的准确率快照。 */
public class FieldAccuracyMetrics {
    @Field("field_code")
    private Integer fieldCode;
    @Field("sample_count")
    private Long sampleCount;
    @Field("correct_count")
    private Long correctCount;
    @Field("error_count")
    private Long errorCount;
    /** 0 到 1 之间的小数。 */
    @Field("accuracy")
    private Double accuracy;

    public Integer getFieldCode() { return fieldCode; }
    public void setFieldCode(Integer fieldCode) { this.fieldCode = fieldCode; }
    public Long getSampleCount() { return sampleCount; }
    public void setSampleCount(Long sampleCount) { this.sampleCount = sampleCount; }
    public Long getCorrectCount() { return correctCount; }
    public void setCorrectCount(Long correctCount) { this.correctCount = correctCount; }
    public Long getErrorCount() { return errorCount; }
    public void setErrorCount(Long errorCount) { this.errorCount = errorCount; }
    public Double getAccuracy() { return accuracy; }
    public void setAccuracy(Double accuracy) { this.accuracy = accuracy; }
}
