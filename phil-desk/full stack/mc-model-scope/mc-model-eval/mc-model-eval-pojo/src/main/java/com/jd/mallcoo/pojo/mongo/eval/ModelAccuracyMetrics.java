package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.Map;

/** 一个模型在指定统计范围内的样本级与字段级准确率。 */
public class ModelAccuracyMetrics {
    @Field("correct_count")
    private Long correctCount;
    @Field("error_count")
    private Long errorCount;
    /** 0 到 1 之间的小数。 */
    @Field("accuracy")
    private Double accuracy;
    @Field("field_metrics")
    private Map<Integer, FieldAccuracyMetrics> fieldMetrics;

    public Long getCorrectCount() { return correctCount; }
    public void setCorrectCount(Long correctCount) { this.correctCount = correctCount; }
    public Long getErrorCount() { return errorCount; }
    public void setErrorCount(Long errorCount) { this.errorCount = errorCount; }
    public Double getAccuracy() { return accuracy; }
    public void setAccuracy(Double accuracy) { this.accuracy = accuracy; }
    public Map<Integer, FieldAccuracyMetrics> getFieldMetrics() { return fieldMetrics; }
    public void setFieldMetrics(Map<Integer, FieldAccuracyMetrics> fieldMetrics) { this.fieldMetrics = fieldMetrics; }
}
