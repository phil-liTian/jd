package com.jd.mallcoo.mp.service;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.AnnotationStatusEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.EvaluationTaskStatusEnum;
import com.jd.mallcoo.common.enums.ReportTypeEnum;
import com.jd.mallcoo.common.enums.FieldTypeEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.common.utils.AsyncUtil;
import com.jd.mallcoo.mp.contract.response.EvaluationTaskDto;
import com.jd.mallcoo.mp.contract.response.EvaluationTaskSampleDto;
import com.jd.mallcoo.mp.contract.request.AnnotationCreateRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationTaskCreateRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationTaskIdRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationTaskListRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationTaskSampleListRequest;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.integration.AnnotationGateway;
import com.jd.mallcoo.mp.objmapping.EvaluationTaskMapping;
import com.jd.mallcoo.mp.objmapping.EvaluationSetMapping;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskSampleRepository;
import com.jd.mallcoo.pojo.mongo.eval.AnnotationInfo;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationReport;
import com.jd.mallcoo.pojo.mongo.eval.InferenceSummary;
import com.jd.mallcoo.pojo.mongo.eval.TaskConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import jakarta.annotation.Resource;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.stream.Collectors;

/** 评估任务生命周期与单次标注编排。 */
@Service
public class EvaluationTaskService {
    private static final Logger logger = LoggerFactory.getLogger(EvaluationTaskService.class);
    @Resource
    private EvaluationSetRepository evaluationSetRepository;
    @Resource
    private EvaluationTaskRepository evaluationTaskRepository;
    @Resource
    private EvaluationTaskSampleRepository evaluationTaskSampleRepository;
    @Resource
    private EvaluationSetItemRepository evaluationSetItemRepository;
    @Resource
    private InferenceQueueInitializer inferenceQueueInitializer;
    @Resource
    private EvaluationStrategyRegistry strategyRegistry;
    @Resource
    private EvaluationStageWorker evaluationStageWorker;
    @Autowired(required = false)
    private AnnotationGateway annotationGateway;

    /** 使用 requestId 幂等创建 DRAFT 任务并冻结策略配置。 */
    public BizResult<Long> create(EvaluationTaskCreateRequest request) {
        var existing = evaluationTaskRepository.getByRequestId(request.getRequestId());
        if (existing != null) {
            return BizResultUtil.success(existing.getId());
        }
        var evaluationSet = evaluationSetRepository.getReadyById(request.getSetId());
        if (evaluationSet == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_NOT_FOUND);
        }
        if (!isValidFieldCodeList(request.getFieldCodeList())
                || !isFieldCodeListInSet(request.getFieldCodeList(), evaluationSet.getFieldCodeList())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "评测字段包含非法字段");
        }
        EvaluationTypeEnum evaluationType = com.jd.mallcoo.common.enums.CommonEnum.getEnum(
                evaluationSet.getEvaluationType(), EvaluationTypeEnum.class);
        var config = buildTaskConfig(request, evaluationType);
        try {
            strategyRegistry.get(evaluationType).validateTaskConfig(config);
        } catch (IllegalArgumentException exception) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, exception.getMessage());
        }
        var task = AuthRepUtil.initializeCreate(EvaluationTask::new);
        task.setSetId(request.getSetId());
        task.setName(request.getName().trim());
        task.setFieldCodeList(new ArrayList<>(new LinkedHashSet<>(request.getFieldCodeList())));
        task.setRequestId(request.getRequestId());
        task.setStatus(EvaluationTaskStatusEnum.DRAFT.getCode());
        task.setTaskConfig(config);
        task.setInferenceSummary(emptyInferenceSummary());
        task.setAnnotation(emptyAnnotation());
        task.setReportGenerating(false);
        task.setInferenceQueueInitializing(false);
        evaluationTaskRepository.insert(task);
        return BizResultUtil.success(task.getId());
    }

    public BizResult<EvaluationTaskDto> getById(EvaluationTaskIdRequest request) {
        var task = evaluationTaskRepository.getActiveById(request.getTaskId());
        if (task == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        var dto = EvaluationTaskMapping.INSTANCE.toDto(task);
        var set = evaluationSetRepository.getActiveById(task.getSetId());
        dto.setEvaluationSetName(set == null ? null : set.getName());
        return BizResultUtil.success(dto);
    }

    /** 按用户请求扫描样本并刷新任务级推理进度。 */
    public BizResult<InferenceSummary> refreshInferenceSummary(EvaluationTaskIdRequest request) {
        var task = evaluationTaskRepository.getActiveById(request.getTaskId());
        if (task == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        if (!EvaluationTaskStatusEnum.INFERENCING.getCode().equals(task.getStatus())) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID);
        }
        var summary = evaluationTaskSampleRepository.summarizeInference(task.getId());
        if (task.getInferenceSummary() == null
                || task.getInferenceSummary().getTotalCount() == null
                || !task.getInferenceSummary().getTotalCount().equals(summary.getTotalCount())) {
            logger.error("刷新推理进度时样本数量不一致 taskId={}, expected={}, actual={}",
                    task.getId(),
                    task.getInferenceSummary() == null ? null : task.getInferenceSummary().getTotalCount(),
                    summary.getTotalCount());
            return BizResultUtil.fail(CodeEnum.EVALUATION_JOB_NOT_READY);
        }
        if (evaluationTaskRepository.refreshInferenceSummary(task.getId(), summary)) {
            return BizResultUtil.success(summary);
        }
        var latest = evaluationTaskRepository.getActiveById(task.getId());
        if (latest == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        return BizResultUtil.success(latest.getInferenceSummary());
    }

    public BizResult<Pager<EvaluationTaskDto>> getList(EvaluationTaskListRequest request) {
        List<Long> setIds = null;
        if (request.getEvaluationSetId() != null) {
            setIds = List.of(request.getEvaluationSetId());
        } else if (StrUtil.isNotBlank(request.getEvaluationSetName())) {
            setIds = evaluationSetRepository.getAll().stream()
                    .filter(set -> request.getEvaluationSetName().trim().equals(set.getName()))
                    .map(com.jd.mallcoo.pojo.mongo.eval.EvaluationSet::getId)
                    .toList();
        }
        var pager = EvaluationTaskMapping.INSTANCE.toDtoPager(evaluationTaskRepository.getList(request, setIds));
        var setNameMap = evaluationSetRepository.getAll().stream().collect(Collectors.toMap(
                com.jd.mallcoo.pojo.mongo.eval.EvaluationSet::getId,
                com.jd.mallcoo.pojo.mongo.eval.EvaluationSet::getName,
                (left, right) -> left));
        for (var dto : pager.getData()) {
            dto.setEvaluationSetName(setNameMap.get(dto.getSetId()));
        }
        return BizResultUtil.success(pager);
    }

    public BizResult<Pager<EvaluationTaskSampleDto>> getSampleList(EvaluationTaskSampleListRequest request) {
        var task = evaluationTaskRepository.getActiveById(request.getTaskId());
        if (task == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        if (request.getCandidateBadcaseFieldCode() != null
                && (task.getFieldCodeList() == null
                || !task.getFieldCodeList().contains(request.getCandidateBadcaseFieldCode()))) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "候选模型 badcase 字段不在本次评测范围内");
        }
        var pager = EvaluationTaskMapping.INSTANCE.toSampleDtoPager(
                evaluationTaskSampleRepository.getList(request));
        var setItemIds = pager.getData().stream()
                .map(EvaluationTaskSampleDto::getSetItemId)
                .toList();
        var baselineMap = new HashMap<Long, List<com.jd.mallcoo.pojo.mongo.eval.FieldValue>>();
        for (var item : evaluationSetItemRepository.getByIds(setItemIds)) {
            baselineMap.put(item.getId(), item.getBaselineValues());
        }
        for (var sample : pager.getData()) {
            sample.setBaselineValues(EvaluationSetMapping.INSTANCE.toFieldValueDtoList(
                    baselineMap.get(sample.getSetItemId())));
        }
        return BizResultUtil.success(pager);
    }

    /** 获取已经冻结的报告快照，报告渲染与任务详情解耦。 */
    public BizResult<EvaluationReport> getReport(EvaluationTaskIdRequest request) {
        var task = evaluationTaskRepository.getActiveById(request.getTaskId());
        if (task == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        if (task.getReport() == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_JOB_NOT_READY);
        }
        if (task.getReport().getEvaluationType() == null) {
            task.getReport().setEvaluationType(task.getTaskConfig().getEvaluationType());
        }
        if (task.getReport().getSchemaVersion() == null) {
            task.getReport().setSchemaVersion("extraction.v1");
        }
        return BizResultUtil.success(task.getReport());
    }

    /** 初始化任务样本队列，等待 Hangfire 调度独立 task 应用执行。 */
    public BizResult<Long> startInference(EvaluationTaskIdRequest request) {
        var task = evaluationTaskRepository.getActiveById(request.getTaskId());
        if (task == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        if (EvaluationTaskStatusEnum.INFERENCING.getCode().equals(task.getStatus())
                || (EvaluationTaskStatusEnum.DRAFT.getCode().equals(task.getStatus())
                && Boolean.TRUE.equals(task.getInferenceQueueInitializing()))) {
            return BizResultUtil.success(task.getId());
        }
        if (!EvaluationTaskStatusEnum.DRAFT.getCode().equals(task.getStatus())) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID);
        }
        var set = evaluationSetRepository.getReadyById(task.getSetId());
        if (set == null || set.getSampleCount() == null || set.getSampleCount() <= 0L) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_JOB_NOT_READY);
        }
        if (!evaluationTaskRepository.beginInferenceInitialization(task.getId(), set.getSampleCount())) {
            var latest = evaluationTaskRepository.getActiveById(task.getId());
            if (latest != null && (EvaluationTaskStatusEnum.INFERENCING.getCode().equals(latest.getStatus())
                    || (EvaluationTaskStatusEnum.DRAFT.getCode().equals(latest.getStatus())
                    && Boolean.TRUE.equals(latest.getInferenceQueueInitializing())))) {
                return BizResultUtil.success(task.getId());
            }
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID);
        }
        dispatchInferenceInitialization(task.getId(), task.getSetId(), set.getSampleCount());
        return BizResultUtil.success(task.getId());
    }

    void dispatchInferenceInitialization(Long taskId, Long setId, long expectedCount) {
        AsyncUtil.run(() -> initializeInference(taskId, setId, expectedCount))
                .exceptionally(exception -> {
                    evaluationTaskRepository.failInferenceInitialization(taskId);
                    logger.error("异步初始化推理队列失败 taskId={}, setId={}", taskId, setId, exception);
                    return null;
                });
    }

    void initializeInference(Long taskId, Long setId, long expectedCount) {
        var initializedCount = inferenceQueueInitializer.initialize(taskId, setId);
        if (initializedCount != expectedCount) {
            throw new IllegalStateException("推理队列样本数量不一致 expected="
                    + expectedCount + ", actual=" + initializedCount);
        }
        inferenceQueueInitializer.activate(taskId);
        if (!evaluationTaskRepository.completeInferenceInitialization(taskId)) {
            throw new IllegalStateException("评估任务推理队列初始化状态更新失败");
        }
    }

    /** 校验报告路径后创建任务唯一的报告作业。 */
    public BizResult<Long> generateReport(EvaluationTaskIdRequest request) {
        var task = evaluationTaskRepository.getActiveById(request.getTaskId());
        if (task == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        if (task.getReport() != null) {
            return BizResultUtil.success(task.getReport().getReportId());
        }
        var reportType = resolveReportType(task);
        if (reportType == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_JOB_NOT_READY);
        }
        if (Boolean.TRUE.equals(task.getReportGenerating())) {
            return BizResultUtil.success(task.getId());
        }
        if (evaluationTaskRepository.startReport(task.getId(), reportType) == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID);
        }
        AsyncUtil.run(() -> evaluationStageWorker.generateReport(task.getId(), reportType));
        return BizResultUtil.success(task.getId());
    }

    /** 首次随机抽样；失败或创建中断后复用已派发样本和固定请求标识恢复。 */
    public BizResult<Long> createAnnotation(AnnotationCreateRequest request) {
        if (annotationGateway == null) {
            return BizResultUtil.fail(CodeEnum.EXTERNAL_ADAPTER_UNAVAILABLE);
        }
        var task = evaluationTaskRepository.getActiveById(request.getTaskId());
        if (task == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        var annotation = task.getAnnotation();
        var creating = annotation != null
                && AnnotationStatusEnum.CREATING.getCode().equals(annotation.getStatus());
        var retrying = annotation != null
                && AnnotationStatusEnum.FAILED.getCode().equals(annotation.getStatus());
        if ((creating || retrying) && (annotation.getSampleCount() == null
                || annotation.getSampleCount().longValue() != request.getSampleCount())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "重试时不能修改首次抽样数量");
        }
        if (!creating && !retrying) {
            var availableCount = evaluationTaskSampleRepository.countAvailableForAnnotation(task.getId());
            if (request.getSampleCount() > availableCount) {
                return BizResultUtil.fail(CodeEnum.BAD_REQUEST,
                        "抽样数量不能超过可标注的不一致样本数 " + availableCount);
            }
        }
        var occupied = retrying
                ? evaluationTaskRepository.retryAnnotation(task.getId(), request.getSampleCount())
                : creating || evaluationTaskRepository.beginAnnotation(
                task.getId(), request.getSampleCount());
        if (!occupied) {
            return BizResultUtil.fail(retrying
                    ? CodeEnum.EVALUATION_TASK_STATE_INVALID : CodeEnum.ANNOTATION_ALREADY_CREATED);
        }
        var samples = evaluationTaskSampleRepository.getDispatchedForAnnotation(task.getId());
        var missingCount = request.getSampleCount() - samples.size();
        if (missingCount > 0) {
            var missingSamples = evaluationTaskSampleRepository.getRandomForAnnotation(
                    task.getId(), missingCount);
            if (missingSamples.size() != missingCount) {
                evaluationTaskRepository.failAnnotation(task.getId(), "可标注样本数量发生变化");
                return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_SAMPLE_NOT_FOUND,
                        "可标注样本数量已发生变化，请刷新后重试");
            }
            var itemIds = missingSamples.stream().map(EvaluationTaskSample::getSetItemId).toList();
            evaluationTaskSampleRepository.markDispatched(task.getId(), itemIds);
            samples = evaluationTaskSampleRepository.getDispatchedForAnnotation(task.getId());
        }
        if (samples.size() != request.getSampleCount()) {
            evaluationTaskRepository.failAnnotation(task.getId(), "冻结标注样本失败");
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_STATE_INVALID,
                    "冻结标注样本数量与任务配置不一致");
        }
        return dispatchAnnotation(task, samples);
    }

    private TaskConfig buildTaskConfig(EvaluationTaskCreateRequest request,
                                       EvaluationTypeEnum evaluationType) {
        var config = new TaskConfig();
        config.setEvaluationType(evaluationType.getCode());
        config.setCandidateModelId(request.getCandidateModelId());
        return config;
    }

    private boolean isValidFieldCodeList(List<Integer> fieldCodeList) {
        if (fieldCodeList == null || fieldCodeList.isEmpty()
                || new LinkedHashSet<>(fieldCodeList).size() != fieldCodeList.size()) {
            return false;
        }
        for (var code : fieldCodeList) {
            if (!FieldTypeEnum.isExtractionCode(code)) {
                return false;
            }
        }
        return true;
    }

    private boolean isFieldCodeListInSet(List<Integer> fieldCodeList, List<Integer> setFieldCodes) {
        return setFieldCodes == null || setFieldCodes.isEmpty()
                || setFieldCodes.containsAll(fieldCodeList);
    }

    private InferenceSummary emptyInferenceSummary() {
        var summary = new InferenceSummary();
        summary.setTotalCount(0L);
        summary.setTerminalCount(0L);
        summary.setNormalSuccessCount(0L);
        summary.setDegradedCount(0L);
        return summary;
    }

    private AnnotationInfo emptyAnnotation() {
        var annotation = new AnnotationInfo();
        annotation.setStatus(AnnotationStatusEnum.NOT_CREATED.getCode());
        annotation.setSampleCount(0L);
        annotation.setValidCount(0L);
        annotation.setInvalidCount(0L);
        return annotation;
    }

    private ReportTypeEnum resolveReportType(EvaluationTask task) {
        var annotation = task.getAnnotation();
        if (annotation == null || AnnotationStatusEnum.NOT_CREATED.getCode().equals(annotation.getStatus())) {
            return EvaluationTaskStatusEnum.DIFF_CALCULATED.getCode().equals(task.getStatus())
                    ? ReportTypeEnum.MODEL_ONLY : null;
        }
        return AnnotationStatusEnum.FINISHED.getCode().equals(annotation.getStatus())
                && EvaluationTaskStatusEnum.LABEL_FINISHED.getCode().equals(task.getStatus())
                ? ReportTypeEnum.WITH_GROUND_TRUTH : null;
    }

    private BizResult<Long> dispatchAnnotation(EvaluationTask task,
                                                List<EvaluationTaskSample> samples) {
        logger.info("派发标注样本 taskId={}, sampleCount={}", task.getId(), samples.size());
        try {
            var externalTaskId = annotationGateway.createTask(task, samples);
            if (externalTaskId == null) {
                throw new IllegalStateException("外部标注工单 ID 不能为空");
            }
            if (!evaluationTaskRepository.completeAnnotation(task.getId(), externalTaskId)) {
                throw new IllegalStateException("评测任务标注状态更新失败");
            }
            return BizResultUtil.success(externalTaskId);
        } catch (RuntimeException exception) {
            logger.error("创建外部标注工单失败 taskId={}", task.getId(), exception);
            var error = StrUtil.blankToDefault(exception.getMessage(), exception.getClass().getSimpleName());
            evaluationTaskRepository.failAnnotation(task.getId(), StrUtil.sub(error, 0, 500));
            return BizResultUtil.fail(CodeEnum.FAIL, "创建标注工单失败，可在任务页面手动重试");
        }
    }
}
