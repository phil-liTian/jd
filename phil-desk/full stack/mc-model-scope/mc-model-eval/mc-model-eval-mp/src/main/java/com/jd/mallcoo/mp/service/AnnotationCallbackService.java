package com.jd.mallcoo.mp.service;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.enums.AnnotationSampleStatusEnum;
import com.jd.mallcoo.common.enums.AnnotationStatusEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.CommonEnum;
import com.jd.mallcoo.common.enums.EvaluationTaskStatusEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.request.GroundTruthBatchCallbackRequest;
import com.jd.mallcoo.mp.contract.request.GroundTruthCallbackAppendRequest;
import com.jd.mallcoo.mp.contract.request.GroundTruthCallbackBeginRequest;
import com.jd.mallcoo.mp.contract.request.GroundTruthCallbackCompleteRequest;
import com.jd.mallcoo.mp.contract.request.GroundTruthCallbackItemRequest;
import com.jd.mallcoo.mp.contract.response.GroundTruthBatchCallbackResult;
import com.jd.mallcoo.mp.evaluation.CandidateResult;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategy;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskSampleRepository;
import com.jd.mallcoo.pojo.mongo.eval.AnnotationLabel;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import com.jd.mallcoo.pojo.mongo.eval.LabelDiff;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import jakarta.annotation.Resource;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Objects;

/** 分块接收标注结果，每批直接幂等冻结正式任务样本。 */
@Service
public class AnnotationCallbackService {
    private static final int APPEND_BATCH_SIZE = 500;

    @Resource
    private EvaluationTaskRepository taskRepository;
    @Resource
    private EvaluationTaskSampleRepository taskSampleRepository;
    @Resource
    private EvaluationSetItemRepository setItemRepository;
    @Resource
    private EvaluationStrategyRegistry strategyRegistry;

    public BizResult<Long> begin(GroundTruthCallbackBeginRequest request) {
        var task = taskRepository.getActiveById(request.getTaskId());
        if (task == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        if (task.getAnnotation() == null
                || !Objects.equals(task.getAnnotation().getSampleCount(), request.getTotalCount())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "回流结果总数与派发样本数不一致");
        }
        if (isFinished(task)) {
            return sameCallbackRequest(task, request.getCallbackRequestId())
                    ? BizResultUtil.success(task.getId())
                    : BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID);
        }
        if (AnnotationStatusEnum.DISPATCHED.getCode().equals(task.getAnnotation().getStatus())
                && taskRepository.beginAnnotationCallback(task.getId(),
                request.getCallbackRequestId(), request.getTotalCount())) {
            return BizResultUtil.success(task.getId());
        }
        task = taskRepository.getActiveById(task.getId());
        return sameReceivingTask(task, request.getCallbackRequestId())
                ? BizResultUtil.success(task.getId())
                : BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID);
    }

    public BizResult<Long> append(GroundTruthCallbackAppendRequest request) {
        var task = taskRepository.getActiveById(request.getTaskId());
        if (task == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        if (isFinished(task)) {
            return sameCallbackRequest(task, request.getCallbackRequestId())
                    ? BizResultUtil.success(task.getId())
                    : BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID);
        }
        if (!sameReceivingTask(task, request.getCallbackRequestId())) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID,
                    "标注结果回流尚未开始或请求标识不一致");
        }

        var strategy = resolveStrategy(task);
        Map<Long, EvaluationTaskSample> incoming;
        try {
            incoming = buildIncoming(strategy, request.getItems());
        } catch (RuntimeException exception) {
            return BizResultUtil.fail(CodeEnum.GROUND_TRUTH_INVALID,
                    StrUtil.blankToDefault(exception.getMessage(), "人工真值非法"));
        }
        var stored = sampleMap(task.getId(), new ArrayList<>(incoming.keySet()));
        if (stored.size() != incoming.size()) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_SAMPLE_NOT_FOUND);
        }
        var pending = new ArrayList<EvaluationTaskSample>();
        for (var entry : incoming.entrySet()) {
            var sample = stored.get(entry.getKey());
            if (AnnotationSampleStatusEnum.DISPATCHED.getCode().equals(sample.getAnnotationStatus())) {
                pending.add(entry.getValue());
            } else if (!sameFrozen(entry.getValue(), sample)) {
                return BizResultUtil.fail(CodeEnum.BAD_REQUEST,
                        "相同样本重复回流了不同标注结果");
            }
        }
        if (pending.isEmpty()) {
            return BizResultUtil.success(task.getId());
        }
        try {
            fillLabelDiffs(task, strategy, stored, pending);
            var matchedCount = taskSampleRepository.freezeBatch(task.getId(), pending);
            if (matchedCount != pending.size() && !allFrozen(task.getId(), pending)) {
                return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID,
                        "批量冻结标注结果发生并发冲突");
            }
        } catch (RuntimeException exception) {
            return BizResultUtil.fail(CodeEnum.GROUND_TRUTH_INVALID,
                    StrUtil.blankToDefault(exception.getMessage(), "人工真值处理失败"));
        }
        return BizResultUtil.success(task.getId());
    }

    public BizResult<Long> complete(GroundTruthCallbackCompleteRequest request) {
        var task = taskRepository.getActiveById(request.getTaskId());
        if (task == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        if (isFinished(task)) {
            return sameCallbackRequest(task, request.getCallbackRequestId())
                    ? BizResultUtil.success(task.getId())
                    : BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID);
        }
        if (!sameReceivingTask(task, request.getCallbackRequestId())) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID);
        }
        var validCount = taskSampleRepository.countValid(task.getId());
        var invalidCount = taskSampleRepository.countInvalid(task.getId());
        var expectedCount = task.getAnnotation().getSampleCount();
        if (expectedCount == null || expectedCount != validCount + invalidCount) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST,
                    "回流结果尚未完整接收，expected=" + expectedCount
                            + ", actual=" + (validCount + invalidCount));
        }
        if (taskRepository.finishAnnotationCallback(task.getId(),
                request.getCallbackRequestId(), validCount, invalidCount)) {
            return BizResultUtil.success(task.getId());
        }
        task = taskRepository.getActiveById(task.getId());
        return isFinished(task) && sameCallbackRequest(task, request.getCallbackRequestId())
                ? BizResultUtil.success(task.getId())
                : BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID);
    }

    /** 兼容旧调用方：在当前请求内分块并同步完成正式样本冻结。 */
    public BizResult<GroundTruthBatchCallbackResult> callback(
            GroundTruthBatchCallbackRequest request) {
        var task = taskRepository.getActiveById(request.getTaskId());
        if (task != null && isFinished(task)) {
            return BizResultUtil.success(result(
                    task.getAnnotation().getValidCount(), task.getAnnotation().getInvalidCount()));
        }
        var callbackRequestId = "legacy:" + request.getTaskId();
        var beginRequest = new GroundTruthCallbackBeginRequest();
        beginRequest.setTaskId(request.getTaskId());
        beginRequest.setCallbackRequestId(callbackRequestId);
        beginRequest.setTotalCount((long) request.getItems().size());
        var beginResult = begin(beginRequest);
        if (!successful(beginResult)) {
            return BizResultUtil.fail(beginResult.getBizCode(), "开始接收标注结果失败");
        }
        for (int from = 0; from < request.getItems().size(); from += APPEND_BATCH_SIZE) {
            var appendRequest = new GroundTruthCallbackAppendRequest();
            appendRequest.setTaskId(request.getTaskId());
            appendRequest.setCallbackRequestId(callbackRequestId);
            appendRequest.setItems(request.getItems().subList(
                    from, Math.min(from + APPEND_BATCH_SIZE, request.getItems().size())));
            var appendResult = append(appendRequest);
            if (!successful(appendResult)) {
                return BizResultUtil.fail(appendResult.getBizCode(), "冻结标注结果失败");
            }
        }
        var completeRequest = new GroundTruthCallbackCompleteRequest();
        completeRequest.setTaskId(request.getTaskId());
        completeRequest.setCallbackRequestId(callbackRequestId);
        var completeResult = complete(completeRequest);
        if (!successful(completeResult)) {
            return BizResultUtil.fail(completeResult.getBizCode(), "完成标注结果回流失败");
        }
        var invalidCount = taskSampleRepository.countInvalid(request.getTaskId());
        return BizResultUtil.success(result(request.getItems().size() - invalidCount, invalidCount));
    }

    private Map<Long, EvaluationTaskSample> buildIncoming(
            EvaluationStrategy strategy, List<GroundTruthCallbackItemRequest> requests) {
        Map<Long, EvaluationTaskSample> result = new HashMap<>();
        for (var request : requests) {
            if (result.containsKey(request.getSetItemId())) {
                throw new IllegalArgumentException("单批回流结果包含重复样本");
            }
            result.put(request.getSetItemId(), toFrozenSample(strategy, request));
        }
        return result;
    }

    private EvaluationTaskSample toFrozenSample(
            EvaluationStrategy strategy, GroundTruthCallbackItemRequest request) {
        var sample = new EvaluationTaskSample();
        sample.setSetItemId(request.getSetItemId());
        sample.setAnnotationCallbackId(request.getCallbackId());
        if (request.getLabelCode() != null) {
            if (request.getGroundTruthValues() != null || request.getLabelCode() <= 0
                    || StrUtil.isBlank(request.getLabelName())) {
                throw new IllegalArgumentException("标签样本格式非法");
            }
            var label = new AnnotationLabel();
            label.setCode(request.getLabelCode());
            label.setName(request.getLabelName());
            sample.setAnnotationLabel(label);
            sample.setAnnotationStatus(AnnotationSampleStatusEnum.INVALID.getCode());
            return sample;
        }
        if (request.getGroundTruthValues() == null || StrUtil.isNotBlank(request.getLabelName())) {
            throw new IllegalArgumentException("人工真值格式非法");
        }
        var values = toValues(request);
        strategy.validateGroundTruth(values);
        sample.setGroundTruthValues(values);
        sample.setAnnotationStatus(AnnotationSampleStatusEnum.VALID.getCode());
        return sample;
    }

    private void fillLabelDiffs(EvaluationTask task, EvaluationStrategy strategy,
                                Map<Long, EvaluationTaskSample> stored,
                                List<EvaluationTaskSample> incoming) {
        var validIds = new ArrayList<Long>();
        for (var sample : incoming) {
            if (sample.getAnnotationLabel() == null) {
                validIds.add(sample.getSetItemId());
            }
        }
        if (validIds.isEmpty()) {
            return;
        }
        Map<Long, EvaluationSetItem> baselineMap = new HashMap<>();
        for (var baseline : setItemRepository.getByIds(validIds)) {
            baselineMap.put(baseline.getId(), baseline);
        }
        if (baselineMap.size() != validIds.size()) {
            throw new IllegalStateException("评测集基线样本不存在");
        }
        for (var sample : incoming) {
            if (sample.getAnnotationLabel() != null) {
                continue;
            }
            var current = stored.get(sample.getSetItemId());
            var baseline = filterFieldValues(
                    baselineMap.get(sample.getSetItemId()).getBaselineValues(), task.getFieldCodeList());
            var groundTruth = filterFieldValues(sample.getGroundTruthValues(), task.getFieldCodeList());
            sample.setLabelDiff(strategy.calculateLabelDiff(
                    baseline, filterCandidate(current, task.getFieldCodeList()), groundTruth));
        }
    }

    private Map<Long, EvaluationTaskSample> sampleMap(Long taskId, List<Long> setItemIds) {
        Map<Long, EvaluationTaskSample> result = new HashMap<>();
        for (var sample : taskSampleRepository.getBySetItemIds(taskId, setItemIds)) {
            result.put(sample.getSetItemId(), sample);
        }
        return result;
    }

    private boolean allFrozen(Long taskId, List<EvaluationTaskSample> incoming) {
        var setItemIds = new ArrayList<Long>(incoming.size());
        for (var sample : incoming) {
            setItemIds.add(sample.getSetItemId());
        }
        var stored = sampleMap(taskId, setItemIds);
        if (stored.size() != incoming.size()) {
            return false;
        }
        for (var sample : incoming) {
            if (!sameFrozen(sample, stored.get(sample.getSetItemId()))) {
                return false;
            }
        }
        return true;
    }

    private boolean sameFrozen(EvaluationTaskSample requested, EvaluationTaskSample stored) {
        if (!Objects.equals(requested.getAnnotationCallbackId(), stored.getAnnotationCallbackId())) {
            return false;
        }
        if (requested.getAnnotationLabel() == null) {
            return AnnotationSampleStatusEnum.VALID.getCode().equals(stored.getAnnotationStatus())
                    && sameValues(requested.getGroundTruthValues(), stored.getGroundTruthValues());
        }
        return AnnotationSampleStatusEnum.INVALID.getCode().equals(stored.getAnnotationStatus())
                && sameLabel(requested.getAnnotationLabel(), stored.getAnnotationLabel());
    }

    private boolean sameLabel(AnnotationLabel requested, AnnotationLabel stored) {
        return stored != null && Objects.equals(requested.getCode(), stored.getCode())
                && Objects.equals(requested.getName(), stored.getName());
    }

    private boolean sameValues(List<FieldValue> requested, List<FieldValue> stored) {
        if (requested == null || stored == null || requested.size() != stored.size()) {
            return false;
        }
        var storedByCode = new HashMap<Integer, String>();
        for (var value : stored) {
            if (storedByCode.put(value.getCode(), value.getValue()) != null) {
                return false;
            }
        }
        for (var value : requested) {
            if (!storedByCode.containsKey(value.getCode())
                    || !Objects.equals(value.getValue(), storedByCode.get(value.getCode()))) {
                return false;
            }
        }
        return true;
    }

    private List<FieldValue> toValues(GroundTruthCallbackItemRequest request) {
        var values = new ArrayList<FieldValue>(request.getGroundTruthValues().size());
        for (var field : request.getGroundTruthValues()) {
            var value = new FieldValue();
            value.setCode(field.getCode());
            value.setValue(field.getValue());
            values.add(value);
        }
        return values;
    }

    private CandidateResult filterCandidate(EvaluationTaskSample sample, List<Integer> fieldCodes) {
        if (sample.getCandidateValues() == null) {
            return CandidateResult.degraded();
        }
        var candidate = new CandidateResult();
        candidate.setValues(filterFieldValues(sample.getCandidateValues(), fieldCodes));
        candidate.setMeta(sample.getCandidateMeta());
        return candidate;
    }

    private List<FieldValue> filterFieldValues(List<FieldValue> values, List<Integer> fieldCodes) {
        if (values == null) {
            return null;
        }
        var selectedCodes = new HashSet<>(fieldCodes);
        var result = new ArrayList<FieldValue>();
        for (var value : values) {
            if (value != null && selectedCodes.contains(value.getCode())) {
                result.add(value);
            }
        }
        return result;
    }

    private EvaluationStrategy resolveStrategy(EvaluationTask task) {
        return strategyRegistry.get(CommonEnum.getEnum(
                task.getTaskConfig().getEvaluationType(), EvaluationTypeEnum.class));
    }

    private boolean sameReceivingTask(EvaluationTask task, String callbackRequestId) {
        return task != null && task.getAnnotation() != null
                && EvaluationTaskStatusEnum.LABELING.getCode().equals(task.getStatus())
                && AnnotationStatusEnum.CALLBACK_RECEIVING.getCode()
                .equals(task.getAnnotation().getStatus())
                && sameCallbackRequest(task, callbackRequestId);
    }

    private boolean sameCallbackRequest(EvaluationTask task, String callbackRequestId) {
        return task != null && task.getAnnotation() != null
                && Objects.equals(callbackRequestId, task.getAnnotation().getCallbackRequestId());
    }

    private boolean isFinished(EvaluationTask task) {
        return task != null && task.getAnnotation() != null
                && (EvaluationTaskStatusEnum.LABEL_FINISHED.getCode().equals(task.getStatus())
                || EvaluationTaskStatusEnum.REPORT_GENERATED.getCode().equals(task.getStatus()))
                && AnnotationStatusEnum.FINISHED.getCode().equals(task.getAnnotation().getStatus());
    }

    private boolean successful(BizResult<?> result) {
        return result != null && CodeEnum.SUCCESS.getCode().equals(result.getBizCode());
    }

    private GroundTruthBatchCallbackResult result(long validCount, long invalidCount) {
        var result = new GroundTruthBatchCallbackResult();
        result.setValidCount(validCount);
        result.setInvalidCount(invalidCount);
        return result;
    }
}
