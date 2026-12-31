package com.jd.mallcoo.task.service;

import com.jd.mallcoo.common.enums.CommonEnum;
import com.jd.mallcoo.common.enums.EvaluationTaskStatusEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import com.jd.mallcoo.pojo.mongo.eval.ModelDiff;
import com.jd.mallcoo.pojo.mongo.eval.TaskConfig;
import com.jd.mallcoo.task.evaluation.CandidateResult;
import com.jd.mallcoo.task.evaluation.EvaluationStrategy;
import com.jd.mallcoo.task.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.task.evaluation.InferenceRequest;
import com.jd.mallcoo.task.evaluation.InferenceResponse;
import com.jd.mallcoo.task.integration.ModelGateway;
import com.jd.mallcoo.task.repository.EvaluationTaskRepository;
import com.jd.mallcoo.task.repository.EvaluationTaskSampleRepository;
import com.jd.mallcoo.task.repository.EvaluationSetItemRepository;
import jakarta.annotation.Resource;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;

/** 由 Hangfire 同步触发，每次领取并顺序执行一个候选样本。 */
@Service
public class InferenceWorker {
    private static final Logger logger = LoggerFactory.getLogger(InferenceWorker.class);
    private static final int RETRY_COUNT_MAX = 3;
    private static final int ERROR_LENGTH_MAX = 1000;

    @Resource
    private EvaluationTaskRepository taskRepository;
    @Resource
    private EvaluationTaskSampleRepository taskSampleRepository;
    @Resource
    private EvaluationSetItemRepository setItemRepository;
    @Resource
    private EvaluationStrategyRegistry strategyRegistry;
    @Resource
    private ModelGateway modelGateway;
    @Resource
    private InferenceImageLoader imageLoader;
    @Resource
    private EvaluationOrderNoGenerator orderNoGenerator;


    /** 从指定任务（为空时按全局顺序）出队一条样本并完成一次推理。 */
    public Long execute(Long specifiedTaskId) {
        var sample = taskSampleRepository.dequeue(specifiedTaskId, RETRY_COUNT_MAX);
        if (sample == null) {
            return null;
        }
        var taskId = sample.getTaskId();
        var task = taskRepository.getActiveById(taskId);
        if (task != null && !EvaluationTaskStatusEnum.INFERENCING.getCode().equals(task.getStatus())) {
            taskSampleRepository.releaseInference(sample.getId());
            return taskId;
        }
        EvaluationStrategy strategy = null;
        try {
            if (task == null) {
                throw new IllegalStateException("评估任务不存在");
            }
            var type = CommonEnum.getEnum(task.getTaskConfig().getEvaluationType(), EvaluationTypeEnum.class);
            strategy = strategyRegistry.get(type);
            inferOne(sample, task.getTaskConfig(), task.getFieldCodeList(),
                    task.getSetId(), strategy, type);
        } catch (RuntimeException exception) {
            var retryCount = sample.getInferenceRetryCount() == null ? 0 : sample.getInferenceRetryCount();
            var degradedDiff = retryCount + 1 >= RETRY_COUNT_MAX
                    ? degradedModelDiff(strategy) : null;
            taskSampleRepository.retryInference(sample.getId(), retryCount, RETRY_COUNT_MAX,
                    truncate(exception.getMessage()), degradedDiff);
            logger.warn("候选推理失败 taskId={}, setItemId={}, retryCount={}",
                    sample.getTaskId(), sample.getSetItemId(), retryCount + 1, exception);
        }
        if (!taskSampleRepository.hasUnfinished(taskId)) {
            completeTask(task);
        }
        return taskId;
    }

    private void completeTask(EvaluationTask task) {
        if (task == null || task.getInferenceSummary() == null
                || task.getInferenceSummary().getTotalCount() == null) {
            return;
        }
        var taskId = task.getId();
        var totalCount = taskSampleRepository.countByTask(taskId);
        if (totalCount != task.getInferenceSummary().getTotalCount()) {
            return;
        }
        if (taskSampleRepository.countMissingModelDiff(taskId) != 0L) {
            logger.error("推理已经结束但仍有样本缺少模型差异 taskId={}", taskId);
            return;
        }
        taskRepository.completeInferenceAndDiff(
                taskId, totalCount, taskSampleRepository.countDegraded(taskId));
    }

    private void inferOne(EvaluationTaskSample sample, TaskConfig config,
                          List<Integer> fieldCodes, Long setId, EvaluationStrategy strategy,
                          EvaluationTypeEnum type) {
        var setItem = setItemRepository.getActiveById(setId, sample.getSetItemId());
        if (setItem == null) {
            throw new IllegalStateException("评测集基线样本不存在");
        }
        var baseline = filterFieldValues(setItem.getBaselineValues(), fieldCodes);
        var request = strategy.buildInferenceRequest(sample, config);
        request.setMallId(0L);
        request.setOrderNo(orderNoGenerator.nextOrderNo());
        request.setSourceType(2);
        request.setModelVersionId(config.getCandidateModelId());
        request.setImageByteData(imageLoader.loadBytes(sample.getImageUrl()));
        var candidate = strategy.normalizeCandidate(invoke(type, request), fieldCodes);
        candidate.getMeta().setModelId(config.getCandidateModelId());
        candidate.getMeta().setRequestId(request.getOrderNo());
        var modelDiff = strategy.calculateModelDiff(baseline, candidate);
        var retryCount = sample.getInferenceRetryCount() == null ? 0 : sample.getInferenceRetryCount();
        taskSampleRepository.completeInference(sample.getId(), candidate.getValues(),
                candidate.getMeta(), modelDiff, retryCount);
    }

    private List<FieldValue> filterFieldValues(List<FieldValue> values, List<Integer> fieldCodes) {
        if (values == null) {
            throw new IllegalArgumentException("基线结果必须是数组");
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

    private ModelDiff degradedModelDiff(EvaluationStrategy strategy) {
        if (strategy != null) {
            try {
                return strategy.calculateModelDiff(List.of(), CandidateResult.degraded());
            } catch (RuntimeException exception) {
                logger.error("构造降级模型差异失败，使用通用不可比较结果", exception);
            }
        }
        var result = new ModelDiff();
        result.setComparable(false);
        result.setHasDiff(null);
        result.setChangedCount(0);
        result.setChangedCodes(List.of());
        return result;
    }

    private InferenceResponse invoke(EvaluationTypeEnum type, InferenceRequest request) {
        return switch (type) {
            case EXTRACTION -> unwrap(modelGateway.receipt(request));
            case CLASSIFICATION, FULL_TEXT ->
                    throw new IllegalArgumentException("暂不支持该类型推理");
        };
    }

    private InferenceResponse unwrap(
            com.jd.mallcoo.rpc.rest.entity.BizResult<InferenceResponse> result) {
        if (result == null || result.getBizCode() != 1 || result.getData() == null) {
            var message = result != null ? result.getMsg() : null;
            throw new IllegalArgumentException(message == null ? "模型网关返回失败" : message);
        }
        return result.getData();
    }

    private String truncate(String error) {
        if (error == null) {
            return "unknown inference error";
        }
        return error.length() <= ERROR_LENGTH_MAX ? error : error.substring(0, ERROR_LENGTH_MAX);
    }
}
