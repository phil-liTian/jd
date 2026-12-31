package com.jd.mallcoo.mp.evaluation;

import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationMetrics;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import com.jd.mallcoo.pojo.mongo.eval.LabelDiff;
import com.jd.mallcoo.pojo.mongo.eval.ModelDiff;
import com.jd.mallcoo.pojo.mongo.eval.TaskConfig;

import java.util.List;

/** 评估类型的唯一领域扩展契约。 */
public interface EvaluationStrategy {
    EvaluationTypeEnum supports();
    /** 独立报告载荷版本；新增评估类型时必须声明自己的版本。 */
    String reportSchemaVersion();
    String annotationStrategyCode();
    List<Integer> annotationFieldCodes();
    void validateTaskConfig(TaskConfig config);
    InferenceRequest buildInferenceRequest(EvaluationTaskSample sample, TaskConfig config);
    CandidateResult normalizeCandidate(InferenceResponse response);
    void validateGroundTruth(List<FieldValue> groundTruth);
    ModelDiff calculateModelDiff(List<FieldValue> baseline, CandidateResult candidate);
    LabelDiff calculateLabelDiff(List<FieldValue> baseline, CandidateResult candidate, List<FieldValue> groundTruth);
    EvaluationMetrics calculateMetrics(MetricsContext context);
}
