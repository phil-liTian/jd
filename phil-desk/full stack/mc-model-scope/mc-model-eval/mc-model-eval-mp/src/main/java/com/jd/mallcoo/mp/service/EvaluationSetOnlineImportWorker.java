package com.jd.mallcoo.mp.service;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemImportRequest;
import com.jd.mallcoo.mp.contract.request.FieldValueRequest;
import com.jd.mallcoo.mp.contract.request.OnlineEvaluationSetCreateRequest;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.exception.EvaluationSetImportException;
import com.jd.mallcoo.mp.objmapping.EvaluationSetMapping;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.repository.RecognitionMetadataFieldRepository;
import com.jd.mallcoo.mp.repository.RecognitionMetadataRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import jakarta.annotation.Resource;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** 从 mc-model-engine 识别记录表导入在线评测集。 */
@Service
public class EvaluationSetOnlineImportWorker {
    private static final Logger logger = LoggerFactory.getLogger(EvaluationSetOnlineImportWorker.class);
    private static final int BATCH_SIZE = 1000;
    private static final int MAX_SAMPLE_COUNT = 200000;

    @Resource
    private RecognitionMetadataRepository metadataRepository;
    @Resource
    private RecognitionMetadataFieldRepository metadataFieldRepository;
    @Resource
    private EvaluationSetRepository setRepository;
    @Resource
    private EvaluationSetItemRepository itemRepository;
    @Resource
    private EvaluationStrategyRegistry strategyRegistry;

    /** 按主表 ID 游标读取，直到达到抽样数量或候选记录耗尽。 */
    public void execute(Long setId, OnlineEvaluationSetCreateRequest sourceRequest) {
        try {
            var targetCount = sourceRequest.getSampleCount();
            validateTargetCount(targetCount);
            long importedCount = 0L;
            Long lastId = null;
            var metadataBatch = fetchMetadataBatch(sourceRequest, lastId);
            while (!metadataBatch.isEmpty() && importedCount < targetCount) {
                var importItems = convertItems(metadataBatch, sourceRequest);
                var remaining = targetCount - (int) importedCount;
                if (importItems.size() > remaining) {
                    importItems = new ArrayList<>(importItems.subList(0, remaining));
                }
                if (!importItems.isEmpty()) {
                    processBatch(setId, importItems);
                    importedCount += importItems.size();
                }
                lastId = metadataBatch.get(metadataBatch.size() - 1).getId();
                metadataBatch = importedCount < targetCount
                        ? fetchMetadataBatch(sourceRequest, lastId)
                        : List.of();
            }
            if (importedCount == 0L) {
                throw new IllegalStateException("未找到符合条件且包含所选基线字段的识别样本");
            }
            setRepository.completeImport(setId, importedCount);
        } catch (RuntimeException exception) {
            cleanupInsertedItems(setId, exception);
            throw exception;
        }
    }

    private void validateTargetCount(Integer targetCount) {
        if (targetCount == null || targetCount <= 0 || targetCount > MAX_SAMPLE_COUNT) {
            throw new IllegalArgumentException("在线评测集抽样数量必须在1到200000之间");
        }
    }

    private List<MRecognitionMetadata> fetchMetadataBatch(OnlineEvaluationSetCreateRequest request,
                                                            Long lastId) {
        return metadataRepository.getBatch(
                request.getCreateTimeStart(), request.getCreateTimeEnd(),
                request.getMallIdList(), lastId, BATCH_SIZE);
    }

    private List<EvaluationSetItemImportRequest> convertItems(
            List<MRecognitionMetadata> metadataList, OnlineEvaluationSetCreateRequest request) {
        var metadataIds = BaseEntityUtil.toList(metadataList, MRecognitionMetadata::getId);
        var fields = metadataFieldRepository.getByMetadataIds(
                metadataIds, request.getBaselineModelId(), request.getFieldCodeList());
        var fieldsByMetadataId = BaseEntityUtil.groupingBy(
                fields, MRecognitionMetadataField::getMetadataId);
        var result = new ArrayList<EvaluationSetItemImportRequest>(metadataList.size());
        for (MRecognitionMetadata metadata : metadataList) {
            if (StrUtil.isBlank(metadata.getImageUrl())) {
                continue;
            }
            var values = buildFieldValues(
                    fieldsByMetadataId.get(metadata.getId()), request.getFieldCodeList());
            if (values.isEmpty()) {
                continue;
            }
            var item = new EvaluationSetItemImportRequest();
            item.setImageUrl(metadata.getImageUrl());
            item.setBaselineValues(values);
            result.add(item);
        }
        return result;
    }

    private List<FieldValueRequest> buildFieldValues(List<MRecognitionMetadataField> fields,
                                                      List<Integer> selectedCodes) {
        Map<Integer, MRecognitionMetadataField> fieldsByCode = new HashMap<>();
        if (fields != null) {
            for (MRecognitionMetadataField field : fields) {
                fieldsByCode.putIfAbsent(field.getFieldCode(), field);
            }
        }
        var result = new ArrayList<FieldValueRequest>();
        for (Integer code : selectedCodes) {
            var field = fieldsByCode.get(code);
            if (field == null) {
                continue;
            }
            var value = field.getCleanValue() != null ? field.getCleanValue() : field.getValue();
            if (value == null) {
                continue;
            }
            var fieldValue = new FieldValueRequest();
            fieldValue.setCode(code);
            fieldValue.setValue(value);
            result.add(fieldValue);
        }
        return result;
    }

    private void processBatch(Long setId, List<EvaluationSetItemImportRequest> importItems) {
        var strategy = strategyRegistry.get(EvaluationTypeEnum.EXTRACTION);
        var items = new ArrayList<EvaluationSetItem>(importItems.size());
        for (EvaluationSetItemImportRequest request : importItems) {
            var values = new ArrayList<FieldValue>();
            for (FieldValueRequest value : request.getBaselineValues()) {
                values.add(EvaluationSetMapping.INSTANCE.toFieldValue(value));
            }
            try {
                strategy.validateGroundTruth(values);
            } catch (IllegalArgumentException exception) {
                throw new EvaluationSetImportException(CodeEnum.FIELD_VALUES_INVALID,
                        CodeEnum.FIELD_VALUES_INVALID.getDesc(), exception);
            }
            items.add(com.jd.mallcoo.mp.utils.AuthRepUtil.initializeCreate(
                    () -> EvaluationSetMapping.INSTANCE.toItemEntity(request, setId)));
        }
        itemRepository.insertBatch(items);
    }

    private void cleanupInsertedItems(Long setId, Throwable cause) {
        try {
            itemRepository.deleteBySetId(setId);
        } catch (RuntimeException cleanupException) {
            cause.addSuppressed(cleanupException);
            logger.error("清理在线评测集样本失败 setId={}", setId, cleanupException);
        }
    }
}
