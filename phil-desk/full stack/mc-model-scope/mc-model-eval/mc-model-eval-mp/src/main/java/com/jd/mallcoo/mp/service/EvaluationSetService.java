package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.BaselineDerivationTypeEnum;
import com.jd.mallcoo.common.enums.EvaluationSetSourceTypeEnum;
import com.jd.mallcoo.common.enums.EvaluationSetSourceFileStatusEnum;
import com.jd.mallcoo.common.enums.EvaluationSetStatusEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.common.enums.FieldTypeEnum;
import com.jd.mallcoo.common.utils.AsyncUtil;
import com.jd.mallcoo.common.utils.BaseNumberUtil;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.response.EvaluationSetDto;
import com.jd.mallcoo.mp.contract.response.EvaluationSetItemDto;
import com.jd.mallcoo.mp.contract.request.EvaluationSetCreateRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetDeriveRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetIdRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemIdRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemListRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetListRequest;
import com.jd.mallcoo.mp.contract.request.OnlineEvaluationSetCreateRequest;
import com.jd.mallcoo.mp.contract.request.OnlineEvaluationSetRetryRequest;
import com.jd.mallcoo.mp.contract.request.ManualEvaluationSetCreateRequest;
import com.jd.mallcoo.mp.contract.request.ManualEvaluationSetRetryRequest;
import com.jd.mallcoo.mp.exception.EvaluationSetImportException;
import com.jd.mallcoo.mp.objmapping.EvaluationSetMapping;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskSampleRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSet;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import jakarta.annotation.Resource;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;
import org.springframework.web.multipart.MultipartFile;

import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import java.io.IOException;
import java.io.InputStream;
import java.nio.file.Files;
import java.nio.file.Path;

/**
 * 评测集导入、迭代及只读查询服务。
 */
@Service
public class EvaluationSetService {

    private static final Logger logger = LoggerFactory.getLogger(EvaluationSetService.class);
    private static final Set<Integer> MANUAL_AI_IDENTIFY_STATUSES = Set.of(1, 3);
    private static final Set<Integer> MANUAL_IDENTIFY_OWNERS = Set.of(2, 3);
    @Resource
    private EvaluationSetRepository evaluationSetRepository;

    @Resource
    private EvaluationSetItemRepository evaluationSetItemRepository;

    @Resource
    private EvaluationSetImportParser importParser;

    @Resource
    private EvaluationTaskRepository evaluationTaskRepository;

    @Resource
    private EvaluationTaskSampleRepository evaluationTaskSampleRepository;

    @Resource
    private EvaluationSetDerivationWorker derivationWorker;

    @Resource
    private EvaluationSetImportWorker importWorker;

    @Resource
    private EvaluationSetOnlineImportWorker onlineImportWorker;

    @Resource
    private EvaluationSetManualImportWorker manualImportWorker;

    @Resource
    private EvaluationSetSourceFileWorker sourceFileWorker;

    @Resource
    private EvaluationSetObjectStorage objectStorage;

    @Resource
    private ModelEngineVersionService modelEngineVersionService;

    /** 一次性导入评测集、样本和基线；成功后内容只读。 */
    public BizResult<Long> create(EvaluationSetCreateRequest request, MultipartFile file) {
        var setName = request.getName().trim();
        if (evaluationSetRepository.existsByName(setName)) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "评测集名称已存在");
        }
        if (file == null || file.isEmpty()) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_IMPORT_FILE_REQUIRED);
        }
        if (request.getBaselineModelId() != null
                && modelEngineVersionService.getMatchingVersion(
                request.getBaselineModelId(), request.getEvaluationType()) == null) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "基线模型不存在或不支持所选评估类型");
        }
        Path tempFile = null;
        try {
            tempFile = Files.createTempFile("evaluation-set-", ".tmp");
            try (InputStream inputStream = file.getInputStream()) {
                Files.copy(inputStream, tempFile, java.nio.file.StandardCopyOption.REPLACE_EXISTING);
            }
            EvaluationSetImportParser.ImportHeader importHeader;
            try (InputStream inputStream = Files.newInputStream(tempFile)) {
                importHeader = importParser.validateHeader(inputStream, file.getOriginalFilename());
            }
            var originalFileName = file.getOriginalFilename();
            var evaluationSet = AuthRepUtil.initializeCreate(() -> EvaluationSetMapping.INSTANCE.toEntity(request));
            evaluationSet.setEvaluationType(request.getEvaluationType().getCode());
            evaluationSet.setName(setName);
            evaluationSet.setSourceType(EvaluationSetSourceTypeEnum.EXCEL.getCode());
            evaluationSet.setOssUrl(null);
            evaluationSet.setSampleCount(0L);
            evaluationSet.setImportStatus(EvaluationSetStatusEnum.IMPORTING.getCode());
            evaluationSet.setBaselineModelId(request.getBaselineModelId());
            evaluationSet.setFieldCodeList(importHeader.fieldCodes());
            evaluationSetRepository.insert(evaluationSet);
            dispatchImport(evaluationSet.getId(), tempFile, originalFileName);
            tempFile = null;
            return BizResultUtil.success(evaluationSet.getId());
        } catch (EvaluationSetImportException exception) {
            return BizResultUtil.fail(exception.getCode(), exception.getMessage());
        } catch (IOException exception) {
            logger.warn("保存评测集临时文件失败 fileName={}", file.getOriginalFilename(), exception);
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_IMPORT_FILE_INVALID, "文件读取失败");
        } finally {
            if (tempFile != null) {
                try {
                    Files.deleteIfExists(tempFile);
                } catch (IOException exception) {
                    logger.warn("删除评测集临时文件失败 path={}", tempFile, exception);
                }
            }
        }
    }

    /** 创建在线来源评测集，样本由后台按订单游标分页拉取。 */
    public BizResult<Long> createOnline(OnlineEvaluationSetCreateRequest request) {
        var setName = request.getName().trim();
        if (evaluationSetRepository.existsByName(setName)) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "评测集名称已存在");
        }
        if (request.getCreateTimeStart().isAfter(request.getCreateTimeEnd())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "开始时间不能晚于结束时间");
        }
        var validationError = validateOnlineRequest(request);
        if (validationError != null) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, validationError);
        }
        var evaluationSet = AuthRepUtil.initializeCreate(EvaluationSet::new);
        evaluationSet.setName(setName);
        evaluationSet.setDescription(request.getDescription());
        evaluationSet.setEvaluationType(request.getEvaluationType().getCode());
        evaluationSet.setSourceType(EvaluationSetSourceTypeEnum.ONLINE_MODEL.getCode());
        evaluationSet.setOssUrl(null);
        evaluationSet.setSourceFileStatus(
                EvaluationSetSourceFileStatusEnum.NOT_GENERATED.getCode());
        evaluationSet.setSampleCount(0L);
        evaluationSet.setImportStatus(EvaluationSetStatusEnum.IMPORTING.getCode());
        evaluationSet.setBaselineModelId(request.getBaselineModelId());
        evaluationSet.setFieldCodeList(new ArrayList<>(request.getFieldCodeList()));
        evaluationSetRepository.insert(evaluationSet);
        Long setId = evaluationSet.getId();
        AsyncUtil.run(() -> onlineImportWorker.execute(setId, request))
                .exceptionally(exception -> {
                    logger.error("异步导入在线评测集失败 setId={}", setId, exception);
                    evaluationSetRepository.failImport(setId, truncate(exception.getMessage()));
                    return null;
                });
        return BizResultUtil.success(setId);
    }

    /** 从失败状态重新清理并全量重跑在线评测集导入。 */
    public BizResult<Void> retryOnline(OnlineEvaluationSetRetryRequest request) {
        var set = evaluationSetRepository.getActiveById(request.getSetId());
        if (set == null || !EvaluationSetSourceTypeEnum.ONLINE_MODEL.getCode().equals(set.getSourceType())) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_NOT_FOUND);
        }
        var validationError = validateOnlineRequest(request);
        if (validationError != null) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, validationError);
        }
        if (!sameOnlineImportConfig(set, request)) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "重试参数与原评测集配置不一致");
        }
        if (!evaluationSetRepository.beginImportRetry(request.getSetId())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "当前评测集不处于可重试状态");
        }
        evaluationSetItemRepository.deleteBySetId(request.getSetId());
        AsyncUtil.run(() -> onlineImportWorker.execute(request.getSetId(), request))
                .exceptionally(exception -> {
                    logger.error("重试导入在线评测集失败 setId={}", request.getSetId(), exception);
                    evaluationSetRepository.failImport(request.getSetId(), truncate(exception.getMessage()));
                    return null;
                });
        return BizResultUtil.success(null);
    }

    /** 创建线上人工识别评测集，样本由后台按 Doris 订单 ID 游标拉取。 */
    public BizResult<Long> createManualOnline(ManualEvaluationSetCreateRequest request) {
        var setName = request.getName().trim();
        if (evaluationSetRepository.existsByName(setName)) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "评测集名称已存在");
        }
        if (request.getCreateTimeStart().isAfter(request.getCreateTimeEnd())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "开始时间不能晚于结束时间");
        }
        var validationError = validateManualRequest(request);
        if (validationError != null) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, validationError);
        }
        var evaluationSet = AuthRepUtil.initializeCreate(EvaluationSet::new);
        evaluationSet.setName(setName);
        evaluationSet.setDescription(request.getDescription());
        evaluationSet.setEvaluationType(request.getEvaluationType().getCode());
        evaluationSet.setSourceType(EvaluationSetSourceTypeEnum.ONLINE_MANUAL.getCode());
        evaluationSet.setOssUrl(null);
        evaluationSet.setSourceFileStatus(
                EvaluationSetSourceFileStatusEnum.NOT_GENERATED.getCode());
        evaluationSet.setSampleCount(0L);
        evaluationSet.setImportStatus(EvaluationSetStatusEnum.IMPORTING.getCode());
        evaluationSet.setBaselineModelId(null);
        evaluationSet.setFieldCodeList(new ArrayList<>(request.getFieldCodeList()));
        evaluationSetRepository.insert(evaluationSet);
        Long setId = evaluationSet.getId();
        dispatchManualImport(setId, request);
        return BizResultUtil.success(setId);
    }

    /** 清理失败样本并按首次创建参数重新导入线上人工识别评测集。 */
    public BizResult<Void> retryManualOnline(ManualEvaluationSetRetryRequest request) {
        var set = evaluationSetRepository.getActiveById(request.getSetId());
        if (set == null
                || !EvaluationSetSourceTypeEnum.ONLINE_MANUAL.getCode().equals(set.getSourceType())) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_NOT_FOUND);
        }
        if (request.getCreateTimeStart().isAfter(request.getCreateTimeEnd())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "开始时间不能晚于结束时间");
        }
        var validationError = validateManualRequest(request);
        if (validationError != null) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, validationError);
        }
        if (!sameManualImportConfig(set, request)) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "重试参数与原评测集配置不一致");
        }
        if (!evaluationSetRepository.beginImportRetry(request.getSetId())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "当前评测集不处于可重试状态");
        }
        evaluationSetItemRepository.deleteBySetId(request.getSetId());
        dispatchManualImport(request.getSetId(), request);
        return BizResultUtil.success(null);
    }

    void dispatchManualImport(Long setId, ManualEvaluationSetCreateRequest request) {
        AsyncUtil.run(() -> manualImportWorker.execute(setId, request))
                .exceptionally(exception -> {
                    logger.error("异步导入线上人工识别评测集失败 setId={}", setId, exception);
                    evaluationSetRepository.failImport(setId, truncate(exception.getMessage()));
                    return null;
                });
    }

    /**
     * 逻辑删除评测集。评测集样本是任务和报告使用的不可变基线快照，因此不级联删除。
     */
    public BizResult<Void> delete(EvaluationSetIdRequest request) {
        var evaluationSet = evaluationSetRepository.getActiveById(request.getSetId());
        if (evaluationSet == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_NOT_FOUND);
        }
        if (EvaluationSetStatusEnum.IMPORTING.getCode().equals(evaluationSet.getImportStatus())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "导入中的评测集不能删除");
        }
        if (evaluationTaskRepository.existsBySetId(request.getSetId())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "评测集已被评估任务引用，不能删除");
        }
        if (!evaluationSetRepository.softDelete(request.getSetId())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "评测集删除失败，请稍后重试");
        }
        return BizResultUtil.success(null);
    }

    void dispatchImport(Long setId, Path tempFile, String originalFileName) {
        AsyncUtil.run(() -> importWorker.execute(setId, tempFile, originalFileName))
                .exceptionally(exception -> {
                    logger.error("异步导入评测集失败 setId={}", setId, exception);
                    evaluationSetRepository.failImport(setId, truncate(exception.getMessage()));
                    return null;
                });
    }

    /**
     * 查询评测集详情。
     */
    public BizResult<EvaluationSetDto> getById(EvaluationSetIdRequest request) {
        var evaluationSet = evaluationSetRepository.getActiveById(request.getSetId());
        if (evaluationSet == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_NOT_FOUND);
        }
        return BizResultUtil.success(EvaluationSetMapping.INSTANCE.toDto(evaluationSet));
    }

    /** 打开评测集原始 Excel 的 OSS 下载流，不在服务端缓存文件内容。 */
    public EvaluationSetObjectStorage.StoredObject openSourceFile(Long setId) {
        var evaluationSet = evaluationSetRepository.getActiveById(setId);
        if (evaluationSet == null || evaluationSet.getOssUrl() == null
                || evaluationSet.getOssUrl().isBlank()) {
            return null;
        }
        return objectStorage.download(evaluationSet.getOssUrl());
    }

    /** 异步生成可导出评测集的源文件；重复请求或已生成时按幂等成功处理。 */
    public BizResult<Void> generateSourceFile(EvaluationSetIdRequest request) {
        var evaluationSet = evaluationSetRepository.getActiveById(request.getSetId());
        if (evaluationSet == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_NOT_FOUND);
        }
        if (!EvaluationSetStatusEnum.READY.getCode().equals(evaluationSet.getImportStatus())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "仅可使用的评测集支持生成源文件");
        }
        if (!isSourceFileSupported(evaluationSet.getSourceType())) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST,
                    "仅线上模型识别、线上人工识别和评测集迭代支持生成源文件");
        }
        if (evaluationSet.getOssUrl() != null && !evaluationSet.getOssUrl().isBlank()) {
            return BizResultUtil.success(null);
        }
        if (!evaluationSetRepository.beginSourceFileGeneration(request.getSetId())) {
            return BizResultUtil.success(null);
        }
        dispatchSourceFileGeneration(request.getSetId());
        return BizResultUtil.success(null);
    }

    void dispatchSourceFileGeneration(Long setId) {
        AsyncUtil.run(() -> sourceFileWorker.execute(setId))
                .exceptionally(exception -> {
                    logger.error("异步生成评测集源文件失败 setId={}", setId, exception);
                    return null;
                });
    }

    private boolean isSourceFileSupported(Integer sourceType) {
        return EvaluationSetSourceTypeEnum.ONLINE_MODEL.getCode().equals(sourceType)
                || EvaluationSetSourceTypeEnum.ONLINE_MANUAL.getCode().equals(sourceType)
                || EvaluationSetSourceTypeEnum.DERIVE.getCode().equals(sourceType);
    }

    /**
     * 分页查询评测集。
     */
    public BizResult<Pager<EvaluationSetDto>> getList(EvaluationSetListRequest request) {
        var result = EvaluationSetMapping.INSTANCE.toDtoPager(evaluationSetRepository.getList(request));
        return BizResultUtil.success(result);
    }

    /** 查询全部未删除评测集。 */
    public BizResult<List<EvaluationSetDto>> getAll() {
        return BizResultUtil.success(EvaluationSetMapping.INSTANCE.toDtoList(evaluationSetRepository.getAll()));
    }

    /**
     * 查询指定评测集中的一个样本。
     */
    public BizResult<EvaluationSetItemDto> getItem(EvaluationSetItemIdRequest request) {
        if (evaluationSetRepository.getActiveById(request.getSetId()) == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_NOT_FOUND);
        }
        var item = evaluationSetItemRepository.getActiveById(request.getSetId(), request.getItemId());
        if (item == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_ITEM_NOT_FOUND);
        }
        return BizResultUtil.success(EvaluationSetMapping.INSTANCE.toItemDto(item));
    }

    /**
     * 分页查询指定评测集中的样本。
     */
    public BizResult<Pager<EvaluationSetItemDto>> getItemList(EvaluationSetItemListRequest request) {
        if (evaluationSetRepository.getActiveById(request.getSetId()) == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_NOT_FOUND);
        }
        var result = EvaluationSetMapping.INSTANCE.toItemDtoPager(
                evaluationSetItemRepository.getList(request.getSetId(), request));
        return BizResultUtil.success(result);
    }

    /** 校验迭代来源并立即返回新评测集 ID，样本在后台顺序落库。 */
    public BizResult<Long> derive(EvaluationSetDeriveRequest request) {
        var setName = request.getName().trim();
        if (evaluationSetRepository.existsByName(setName)) {
            return BizResultUtil.fail(CodeEnum.BAD_REQUEST, "评测集名称已存在");
        }
        var task = evaluationTaskRepository.getActiveById(request.getTaskId());
        if (task == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_TASK_NOT_FOUND);
        }
        if (task.getReport() == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_JOB_NOT_READY);
        }
        var sourceSet = evaluationSetRepository.getActiveById(task.getSetId());
        if (sourceSet == null) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_NOT_FOUND);
        }
        var taskSampleCount = evaluationTaskSampleRepository.countByTask(task.getId());
        if (sourceSet.getSampleCount() == null || taskSampleCount != sourceSet.getSampleCount()) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_JOB_NOT_READY);
        }
        if (requiresCandidate(request.getBaselineDerivationType())
                && evaluationTaskSampleRepository.countMissingCandidate(task.getId(),
                request.getBaselineDerivationType()
                        == BaselineDerivationTypeEnum.CANDIDATE_WITH_GROUND_TRUTH) > 0L) {
            return BizResultUtil.fail(CodeEnum.EVALUATION_SET_CANDIDATE_REQUIRED);
        }
        var eligibleSampleCount = evaluationTaskSampleRepository.countEligibleForDerivation(task.getId());
        var targetSet = buildDerivedSet(request, task, sourceSet, eligibleSampleCount);
        evaluationSetRepository.insert(targetSet);
        dispatchDerivation(task.getId(), targetSet.getId(), request.getBaselineDerivationType());
        return BizResultUtil.success(targetSet.getId());
    }

    private boolean requiresCandidate(BaselineDerivationTypeEnum derivationType) {
        return derivationType == BaselineDerivationTypeEnum.CANDIDATE_WITH_GROUND_TRUTH
                || derivationType == BaselineDerivationTypeEnum.CANDIDATE_ONLY;
    }

    private String validateOnlineRequest(OnlineEvaluationSetCreateRequest request) {
        if (request.getEvaluationType() != EvaluationTypeEnum.EXTRACTION) {
            return "在线导入当前仅支持字段识别";
        }
        var version = modelEngineVersionService.getMatchingVersion(
                request.getBaselineModelId(), request.getEvaluationType());
        if (version == null) {
            return "基线模型不存在或不支持字段识别";
        }
        if (request.getFieldCodeList() == null || request.getFieldCodeList().isEmpty()) {
            return "导入字段不能为空";
        }
        var selectedCodes = new HashSet<>(request.getFieldCodeList());
        if (selectedCodes.size() != request.getFieldCodeList().size()) {
            return "导入字段不能重复";
        }
        for (Integer code : selectedCodes) {
            if (!FieldTypeEnum.isExtractionCode(code)) {
                return "在线导入字段必须是字段识别类型";
            }
        }
        var modelCodes = new HashSet<Integer>();
        if (version.getFieldCodes() != null) {
            for (var field : version.getFieldCodes()) {
                if (field != null && field.getCode() != null) {
                    modelCodes.add(field.getCode());
                }
            }
        }
        if (!modelCodes.containsAll(selectedCodes)) {
            return "导入字段必须属于所选基线模型";
        }
        return null;
    }

    private String validateManualRequest(ManualEvaluationSetCreateRequest request) {
        if (request.getEvaluationType() != EvaluationTypeEnum.EXTRACTION) {
            return "线上人工识别导入当前仅支持字段识别";
        }
        if (request.getFieldCodeList() == null || request.getFieldCodeList().isEmpty()) {
            return "评测字段不能为空";
        }
        var selectedCodes = new HashSet<>(request.getFieldCodeList());
        if (selectedCodes.size() != request.getFieldCodeList().size()) {
            return "评测字段不能重复";
        }
        for (Integer code : selectedCodes) {
            if (!FieldTypeEnum.isManualReceiptCode(code)) {
                return "评测字段不属于人工识别结果支持范围";
            }
        }
        if (request.getManualIdentifyOwner() == null
                || request.getManualIdentifyOwner().isEmpty()) {
            return "最终识别角色不能为空";
        }
        var owners = new HashSet<>(request.getManualIdentifyOwner());
        if (owners.size() != request.getManualIdentifyOwner().size()) {
            return "最终识别角色不能重复";
        }
        if (!MANUAL_IDENTIFY_OWNERS.containsAll(owners)) {
            return "最终识别角色仅支持平台或商场";
        }
        if (request.getAiIdentifyStatus() != null
                && !MANUAL_AI_IDENTIFY_STATUSES.contains(request.getAiIdentifyStatus())) {
            return "AI识别状态仅支持识别通过或识别驳回";
        }
        return null;
    }

    private boolean sameOnlineImportConfig(EvaluationSet set,
                                           OnlineEvaluationSetCreateRequest request) {
        return set.getEvaluationType().equals(request.getEvaluationType().getCode())
                && set.getBaselineModelId() != null
                && BaseNumberUtil.eq(set.getBaselineModelId(), request.getBaselineModelId())
                && set.getFieldCodeList() != null
                && new HashSet<>(set.getFieldCodeList())
                .equals(new HashSet<>(request.getFieldCodeList()));
    }

    private boolean sameManualImportConfig(EvaluationSet set,
                                           ManualEvaluationSetCreateRequest request) {
        return set.getEvaluationType().equals(request.getEvaluationType().getCode())
                && set.getBaselineModelId() == null
                && set.getFieldCodeList() != null
                && new HashSet<>(set.getFieldCodeList())
                .equals(new HashSet<>(request.getFieldCodeList()));
    }

    private EvaluationSet buildDerivedSet(EvaluationSetDeriveRequest request,
                                          com.jd.mallcoo.pojo.mongo.eval.EvaluationTask task,
                                          EvaluationSet sourceSet,
                                          long sampleCount) {
        var targetSet = AuthRepUtil.initializeCreate(EvaluationSet::new);
        targetSet.setName(request.getName().trim());
        targetSet.setDescription(request.getDescription());
        targetSet.setEvaluationType(sourceSet.getEvaluationType());
        targetSet.setSourceType(EvaluationSetSourceTypeEnum.DERIVE.getCode());
        targetSet.setOssUrl(null);
        targetSet.setSampleCount(sampleCount);
        targetSet.setImportStatus(EvaluationSetStatusEnum.IMPORTING.getCode());
        targetSet.setSourceTaskId(task.getId());
        targetSet.setSourceSetId(sourceSet.getId());
        targetSet.setBaselineDerivationType(request.getBaselineDerivationType().getCode());
        targetSet.setFieldCodeList(task.getFieldCodeList() == null
                ? sourceSet.getFieldCodeList() : new ArrayList<>(task.getFieldCodeList()));
        return targetSet;
    }

    void dispatchDerivation(Long taskId, Long targetSetId,
                            BaselineDerivationTypeEnum derivationType) {
        AsyncUtil.run(() -> derivationWorker.execute(taskId, targetSetId, derivationType))
                .exceptionally(exception -> {
                    logger.error("异步迭代评测集失败 taskId={}, targetSetId={}, derivationType={}",
                            taskId, targetSetId, derivationType, exception);
                    evaluationSetRepository.failImport(targetSetId, truncate(exception.getMessage()));
                    return null;
                });
    }

    private String truncate(String error) {
        if (error == null) {
            return "unknown import error";
        }
        return error.length() <= 1000 ? error : error.substring(0, 1000);
    }

}
