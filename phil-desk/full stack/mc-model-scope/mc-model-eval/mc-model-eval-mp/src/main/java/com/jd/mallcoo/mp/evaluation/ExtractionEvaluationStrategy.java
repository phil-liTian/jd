package com.jd.mallcoo.mp.evaluation;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.common.enums.FieldTypeEnum;
import com.jd.mallcoo.pojo.mongo.eval.CandidateMeta;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationMetrics;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import com.jd.mallcoo.pojo.mongo.eval.LabelDiff;
import com.jd.mallcoo.pojo.mongo.eval.ModelDiff;
import com.jd.mallcoo.pojo.mongo.eval.TaskConfig;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.Set;

/** 一期识别评估策略。 */
@Component
public class ExtractionEvaluationStrategy implements EvaluationStrategy {

    @Override
    public EvaluationTypeEnum supports() {
        return EvaluationTypeEnum.EXTRACTION;
    }

    @Override
    public String reportSchemaVersion() {
        return "extraction.v2";
    }

    @Override
    public String annotationStrategyCode() {
        return "field_extraction";
    }

    @Override
    public List<Integer> annotationFieldCodes() {
        var result = new ArrayList<Integer>();
        for (FieldTypeEnum fieldType : FieldTypeEnum.extractionFields()) {
            result.add(fieldType.getCode());
        }
        Collections.sort(result);
        return result;
    }

    @Override
    public void validateTaskConfig(TaskConfig config) {
        if (config == null || config.getCandidateModelId() == null
                || config.getCandidateModelId() <= 0L) {
            throw new IllegalArgumentException("候选模型不能为空");
        }
    }

    @Override
    public InferenceRequest buildInferenceRequest(EvaluationTaskSample sample, TaskConfig config) {
        validateTaskConfig(config);
        if (sample == null || StrUtil.isBlank(sample.getImageUrl())) {
            throw new IllegalArgumentException("样本图片地址不能为空");
        }
        var request = new InferenceRequest();
        request.setTaskId(sample.getTaskId());
        request.setSetItemId(sample.getSetItemId());
        request.setImageUrl(sample.getImageUrl());
        request.setModelId(config.getCandidateModelId());
        return request;
    }

    @Override
    public CandidateResult normalizeCandidate(InferenceResponse response) {
        if (response == null || !response.isSuccessful()) {
            var message = response == null ? "模型网关未返回结果" : response.getErrorMessage();
            throw new IllegalArgumentException(StrUtil.blankToDefault(message, "模型推理失败"));
        }
        var values = response.getValues() == null ? Collections.<FieldValue>emptyList() : response.getValues();
        validateFieldValues(values, "候选结果");
        var meta = new CandidateMeta();
        meta.setModelId(response.getModelId());
        meta.setRequestId(response.getRequestId());
        var result = new CandidateResult();
        result.setValues(new ArrayList<>(values));
        result.setMeta(meta);
        return result;
    }

    @Override
    public void validateGroundTruth(List<FieldValue> groundTruth) {
        if (groundTruth == null) {
            throw new IllegalArgumentException("人工真值不能为空");
        }
        validateFieldValues(groundTruth, "人工真值");
    }

    @Override
    public ModelDiff calculateModelDiff(List<FieldValue> baseline, CandidateResult candidate) {
        validateFieldValues(baseline, "基线结果");
        if (candidate == null || candidate.isDegraded()) {
            return buildModelDiff(false, null, Collections.<Integer>emptyList());
        }
        validateFieldValues(candidate.getValues(), "候选结果");
        var changedCodes = calculateChangedCodes(baseline, candidate.getValues());
        return buildModelDiff(true, !changedCodes.isEmpty(), changedCodes);
    }

    @Override
    public LabelDiff calculateLabelDiff(List<FieldValue> baseline, CandidateResult candidate,
                                        List<FieldValue> groundTruth) {
        validateFieldValues(baseline, "基线结果");
        validateGroundTruth(groundTruth);
        var result = new LabelDiff();
        result.setBaselineChangedCodes(calculateChangedCodes(baseline, groundTruth));
        if (candidate == null || candidate.isDegraded()) {
            result.setCandidateChangedCodes(null);
            return result;
        }
        validateFieldValues(candidate.getValues(), "候选结果");
        result.setCandidateChangedCodes(calculateChangedCodes(candidate.getValues(), groundTruth));
        return result;
    }

    @Override
    public EvaluationMetrics calculateMetrics(MetricsContext context) {
        var metrics = emptyMetrics();
        if (context == null || context.getSamples() == null) {
            return metrics;
        }
        for (MetricSample sample : context.getSamples()) {
            accumulate(metrics, sample);
        }
        return metrics;
    }

    private void validateFieldValues(List<FieldValue> values, String name) {
        if (values == null) {
            throw new IllegalArgumentException(name + "必须是数组");
        }
        Set<Integer> codes = new HashSet<>();
        for (FieldValue value : values) {
            if (value == null || value.getCode() == null || value.getValue() == null
                    || !isSupportedCode(value.getCode())) {
                throw new IllegalArgumentException(name + "包含非法字段值");
            }
            if (!codes.add(value.getCode())) {
                throw new IllegalArgumentException(name + "包含重复字段 code");
            }
        }
    }

    private boolean isSupportedCode(Integer code) {
        return FieldTypeEnum.isExtractionCode(code);
    }

    private List<Integer> calculateChangedCodes(List<FieldValue> left, List<FieldValue> right) {
        Map<Integer, String> leftValues = toValueMap(left);
        Map<Integer, String> rightValues = toValueMap(right);
        Set<Integer> allCodes = new HashSet<>(leftValues.keySet());
        allCodes.addAll(rightValues.keySet());
        var changedCodes = new ArrayList<Integer>();
        for (Integer code : allCodes) {
            if (!equivalentValue(leftValues.get(code), rightValues.get(code))) {
                changedCodes.add(code);
            }
        }
        Collections.sort(changedCodes);
        return changedCodes;
    }

    /** 缺失字段与显式空字符串都表示字段为空，评估时按同一语义比较。 */
    private boolean equivalentValue(String left, String right) {
        if (StrUtil.isEmpty(left) && StrUtil.isEmpty(right)) {
            return true;
        }
        return Objects.equals(left, right);
    }

    private Map<Integer, String> toValueMap(List<FieldValue> values) {
        Map<Integer, String> result = new HashMap<>();
        for (FieldValue value : values) {
            result.put(value.getCode(), value.getValue());
        }
        return result;
    }

    private ModelDiff buildModelDiff(boolean comparable, Boolean hasDiff, List<Integer> changedCodes) {
        var result = new ModelDiff();
        result.setComparable(comparable);
        result.setHasDiff(hasDiff);
        result.setChangedCount(changedCodes.size());
        result.setChangedCodes(changedCodes);
        return result;
    }

    private EvaluationMetrics emptyMetrics() {
        var metrics = new EvaluationMetrics();
        metrics.setTotalCount(0L);
        metrics.setComparableCount(0L);
        metrics.setDegradedCount(0L);
        metrics.setModelDiffCount(0L);
        metrics.setLabeledCount(0L);
        metrics.setBaselineExactMatchCount(0L);
        metrics.setCandidateExactMatchCount(0L);
        metrics.setChangedCodeCounts(new HashMap<Integer, Long>());
        metrics.setBaselineFieldErrorCounts(new HashMap<Integer, Long>());
        metrics.setCandidateFieldErrorCounts(new HashMap<Integer, Long>());
        return metrics;
    }

    private void accumulate(EvaluationMetrics metrics, MetricSample sample) {
        metrics.setTotalCount(metrics.getTotalCount() + 1L);
        var modelDiff = calculateModelDiff(sample.getBaseline(), sample.getCandidate());
        if (!Boolean.TRUE.equals(modelDiff.getComparable())) {
            metrics.setDegradedCount(metrics.getDegradedCount() + 1L);
        } else {
            metrics.setComparableCount(metrics.getComparableCount() + 1L);
            accumulateModelDiff(metrics, modelDiff);
        }
        if (sample.getGroundTruth() != null) {
            accumulateGroundTruth(metrics, sample);
        }
    }

    private void accumulateModelDiff(EvaluationMetrics metrics, ModelDiff modelDiff) {
        if (Boolean.TRUE.equals(modelDiff.getHasDiff())) {
            metrics.setModelDiffCount(metrics.getModelDiffCount() + 1L);
        }
        for (Integer code : modelDiff.getChangedCodes()) {
            metrics.getChangedCodeCounts().merge(code, 1L, Long::sum);
        }
    }

    private void accumulateGroundTruth(EvaluationMetrics metrics, MetricSample sample) {
        var labelDiff = calculateLabelDiff(sample.getBaseline(), sample.getCandidate(), sample.getGroundTruth());
        metrics.setLabeledCount(metrics.getLabeledCount() + 1L);
        if (labelDiff.getBaselineChangedCodes().isEmpty()) {
            metrics.setBaselineExactMatchCount(metrics.getBaselineExactMatchCount() + 1L);
        }
        for (Integer code : labelDiff.getBaselineChangedCodes()) {
            metrics.getBaselineFieldErrorCounts().merge(code, 1L, Long::sum);
        }
        if (labelDiff.getCandidateChangedCodes() != null && labelDiff.getCandidateChangedCodes().isEmpty()) {
            metrics.setCandidateExactMatchCount(metrics.getCandidateExactMatchCount() + 1L);
        }
        if (labelDiff.getCandidateChangedCodes() == null) {
            for (Integer code : groundTruthFieldCodes(sample)) {
                metrics.getCandidateFieldErrorCounts().merge(code, 1L, Long::sum);
            }
        } else {
            for (Integer code : labelDiff.getCandidateChangedCodes()) {
                metrics.getCandidateFieldErrorCounts().merge(code, 1L, Long::sum);
            }
        }
    }

    private Set<Integer> groundTruthFieldCodes(MetricSample sample) {
        Set<Integer> result = new HashSet<>();
        for (FieldValue value : sample.getBaseline()) {
            result.add(value.getCode());
        }
        for (FieldValue value : sample.getGroundTruth()) {
            result.add(value.getCode());
        }
        return result;
    }
}
