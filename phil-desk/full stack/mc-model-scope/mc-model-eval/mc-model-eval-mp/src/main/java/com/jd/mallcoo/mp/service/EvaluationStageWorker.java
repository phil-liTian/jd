package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.CommonEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.common.enums.ReportTypeEnum;
import com.jd.mallcoo.mp.evaluation.CandidateResult;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategy;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.evaluation.MetricSample;
import com.jd.mallcoo.mp.evaluation.MetricsContext;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskSampleRepository;
import com.jd.mallcoo.pojo.mongo.eval.*;
import jakarta.annotation.Resource;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** 由 AsyncUtil 调用，按 ID 游标顺序执行大数据阶段。 */
@Service
public class EvaluationStageWorker {
    private static final Logger logger = LoggerFactory.getLogger(EvaluationStageWorker.class);
    private static final int BATCH_SIZE = 500;

    @Resource
    private EvaluationTaskRepository taskRepository;
    @Resource
    private EvaluationTaskSampleRepository taskSampleRepository;
    @Resource
    private EvaluationSetItemRepository setItemRepository;
    @Resource
    private EvaluationSetRepository setRepository;
    @Resource
    private EvaluationStrategyRegistry strategyRegistry;

    public void generateReport(Long taskId, ReportTypeEnum reportType) {
        try {
            var task = requireTask(taskId);
            var strategy = resolveStrategy(task);
            var metrics = calculateAllMetrics(task, strategy, reportType);
            var report = buildReport(task, reportType, metrics, strategy.reportSchemaVersion());
            if (!taskRepository.completeReport(taskId, report)) {
                throw new IllegalStateException("报告已经生成，禁止覆盖");
            }
        } catch (RuntimeException exception) {
            taskRepository.failReport(taskId);
            logger.error("报告生成失败 taskId={}", taskId, exception);
        }
    }

    private EvaluationTask requireTask(Long taskId) {
        var task = taskRepository.getActiveById(taskId);
        if (task == null) {
            throw new IllegalStateException("评估任务不存在");
        }
        return task;
    }

    private EvaluationMetrics calculateAllMetrics(EvaluationTask task, EvaluationStrategy strategy,
                                                  ReportTypeEnum reportType) {
        EvaluationMetrics total = emptyMetrics();
        Long lastId = null;
        var samples = taskSampleRepository.getBatch(
                task.getId(), lastId, BATCH_SIZE, false, false);
        while (!samples.isEmpty()) {
            var baselineMap = getBaselineMap(samples);
            var metricSamples = new ArrayList<MetricSample>(samples.size());
            for (EvaluationTaskSample sample : samples) {
                var metricSample = new MetricSample();
                metricSample.setBaseline(filterFieldValues(requireBaseline(
                        baselineMap, sample.getSetItemId()).getBaselineValues(), task.getFieldCodeList()));
                metricSample.setCandidate(filterCandidate(toCandidate(sample), task.getFieldCodeList()));
                metricSample.setGroundTruth(filterFieldValues(sample.getGroundTruthValues(), task.getFieldCodeList()));
                metricSamples.add(metricSample);
            }
            var context = new MetricsContext();
            context.setSamples(metricSamples);
            mergeMetrics(total, strategy.calculateMetrics(context));
            lastId = samples.get(samples.size() - 1).getId();
            samples = taskSampleRepository.getBatch(
                    task.getId(), lastId, BATCH_SIZE, false, false);
        }
        if (reportType == ReportTypeEnum.WITH_GROUND_TRUTH) {
            populateAccuracyMetrics(total, task.getFieldCodeList());
        }
        return total;
    }

    private Map<Long, EvaluationSetItem> getBaselineMap(List<EvaluationTaskSample> samples) {
        var itemIds = new ArrayList<Long>(samples.size());
        for (EvaluationTaskSample sample : samples) {
            itemIds.add(sample.getSetItemId());
        }
        Map<Long, EvaluationSetItem> result = new HashMap<>();
        for (EvaluationSetItem item : setItemRepository.getByIds(itemIds)) {
            result.put(item.getId(), item);
        }
        return result;
    }

    private EvaluationSetItem requireBaseline(Map<Long, EvaluationSetItem> baselineMap, Long setItemId) {
        var item = baselineMap.get(setItemId);
        if (item == null) {
            throw new IllegalStateException("评测集基线样本不存在");
        }
        return item;
    }

    private CandidateResult toCandidate(EvaluationTaskSample sample) {
        if (sample.getCandidateValues() == null) {
            return CandidateResult.degraded();
        }
        var result = new CandidateResult();
        result.setValues(sample.getCandidateValues());
        result.setMeta(sample.getCandidateMeta());
        return result;
    }

    private CandidateResult filterCandidate(CandidateResult candidate, List<Integer> fieldCodes) {
        if (candidate == null || candidate.isDegraded()) {
            return candidate;
        }
        var result = new CandidateResult();
        result.setValues(filterFieldValues(candidate.getValues(), fieldCodes));
        result.setMeta(candidate.getMeta());
        return result;
    }

    private List<FieldValue> filterFieldValues(
            List<FieldValue> values, List<Integer> fieldCodes) {
        if (values == null) {
            return null;
        }
        if (fieldCodes == null || fieldCodes.isEmpty()) {
            return java.util.Collections.emptyList();
        }
        var selected = new java.util.HashSet<>(fieldCodes);
        var result = new ArrayList<com.jd.mallcoo.pojo.mongo.eval.FieldValue>();
        for (var value : values) {
            if (value != null && selected.contains(value.getCode())) {
                result.add(value);
            }
        }
        return result;
    }

    private EvaluationStrategy resolveStrategy(EvaluationTask task) {
        return strategyRegistry.get(CommonEnum.getEnum(
                task.getTaskConfig().getEvaluationType(), EvaluationTypeEnum.class));
    }

    private EvaluationReport buildReport(EvaluationTask task, ReportTypeEnum reportType,
                                         EvaluationMetrics metrics, String schemaVersion) {
        var set = setRepository.getActiveById(task.getSetId());
        if (set == null) {
            throw new IllegalStateException("评测集不存在");
        }
        var report = new EvaluationReport();
        report.setReportId(task.getId());
        report.setReportType(reportType.getCode());
        report.setEvaluationType(task.getTaskConfig().getEvaluationType());
        report.setSchemaVersion(schemaVersion);
        report.setSetId(task.getSetId());
        report.setCandidateModelId(task.getTaskConfig().getCandidateModelId());
        report.setMetrics(metrics);
        report.setGeneratedAt(LocalDateTime.now());
        return report;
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

    private void mergeMetrics(EvaluationMetrics target, EvaluationMetrics source) {
        target.setTotalCount(target.getTotalCount() + source.getTotalCount());
        target.setComparableCount(target.getComparableCount() + source.getComparableCount());
        target.setDegradedCount(target.getDegradedCount() + source.getDegradedCount());
        target.setModelDiffCount(target.getModelDiffCount() + source.getModelDiffCount());
        target.setLabeledCount(target.getLabeledCount() + source.getLabeledCount());
        target.setBaselineExactMatchCount(
                target.getBaselineExactMatchCount() + source.getBaselineExactMatchCount());
        target.setCandidateExactMatchCount(
                target.getCandidateExactMatchCount() + source.getCandidateExactMatchCount());
        for (Map.Entry<Integer, Long> entry : source.getChangedCodeCounts().entrySet()) {
            target.getChangedCodeCounts().merge(entry.getKey(), entry.getValue(), Long::sum);
        }
        for (Map.Entry<Integer, Long> entry : source.getBaselineFieldErrorCounts().entrySet()) {
            target.getBaselineFieldErrorCounts().merge(entry.getKey(), entry.getValue(), Long::sum);
        }
        for (Map.Entry<Integer, Long> entry : source.getCandidateFieldErrorCounts().entrySet()) {
            target.getCandidateFieldErrorCounts().merge(entry.getKey(), entry.getValue(), Long::sum);
        }
    }

    private void populateAccuracyMetrics(EvaluationMetrics metrics, List<Integer> fieldCodes) {
        var totalCount = metrics.getTotalCount();
        var labeledCount = metrics.getLabeledCount();
        var baselineErrorCount = labeledCount - metrics.getBaselineExactMatchCount();
        var candidateErrorCount = labeledCount - metrics.getCandidateExactMatchCount();
        metrics.setGlobalAccuracy(buildAccuracyScope(
                totalCount, labeledCount, baselineErrorCount, candidateErrorCount,
                metrics.getBaselineFieldErrorCounts(), metrics.getCandidateFieldErrorCounts(), fieldCodes));
        metrics.setLocalAccuracy(buildAccuracyScope(
                labeledCount, labeledCount, baselineErrorCount, candidateErrorCount,
                metrics.getBaselineFieldErrorCounts(), metrics.getCandidateFieldErrorCounts(), fieldCodes));
    }

    private AccuracyScopeMetrics buildAccuracyScope(
            long sampleCount, long groundTruthCount, long baselineErrorCount,
            long candidateErrorCount, Map<Integer, Long> baselineFieldErrors,
            Map<Integer, Long> candidateFieldErrors, List<Integer> fieldCodes) {
        var result = new AccuracyScopeMetrics();
        result.setSampleCount(sampleCount);
        result.setGroundTruthCount(groundTruthCount);
        result.setBaseline(buildModelAccuracy(
                sampleCount, baselineErrorCount, baselineFieldErrors, fieldCodes));
        result.setCandidate(buildModelAccuracy(
                sampleCount, candidateErrorCount, candidateFieldErrors, fieldCodes));
        return result;
    }

    private ModelAccuracyMetrics buildModelAccuracy(
            long sampleCount, long errorCount, Map<Integer, Long> fieldErrors,
            List<Integer> fieldCodes) {
        var result = new ModelAccuracyMetrics();
        result.setErrorCount(errorCount);
        result.setCorrectCount(Math.max(0L, sampleCount - errorCount));
        result.setAccuracy(calculateAccuracy(sampleCount, errorCount));
        Map<Integer, FieldAccuracyMetrics> fieldMetrics = new java.util.LinkedHashMap<>();
        if (fieldCodes != null) {
            for (Integer fieldCode : fieldCodes) {
                var fieldErrorCount = fieldErrors.getOrDefault(fieldCode, 0L);
                var fieldMetric = new FieldAccuracyMetrics();
                fieldMetric.setFieldCode(fieldCode);
                fieldMetric.setSampleCount(sampleCount);
                fieldMetric.setErrorCount(fieldErrorCount);
                fieldMetric.setCorrectCount(Math.max(0L, sampleCount - fieldErrorCount));
                fieldMetric.setAccuracy(calculateAccuracy(sampleCount, fieldErrorCount));
                fieldMetrics.put(fieldCode, fieldMetric);
            }
        }
        result.setFieldMetrics(fieldMetrics);
        return result;
    }

    private double calculateAccuracy(long sampleCount, long errorCount) {
        if (sampleCount <= 0L) {
            return 0D;
        }
        return Math.max(0D, (double) (sampleCount - errorCount) / sampleCount);
    }
}
