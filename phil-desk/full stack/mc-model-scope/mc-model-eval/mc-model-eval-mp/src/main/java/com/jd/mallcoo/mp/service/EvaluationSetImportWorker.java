package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.objmapping.EvaluationSetMapping;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemImportRequest;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.mp.exception.EvaluationSetImportException;
import jakarta.annotation.Resource;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

import java.io.FileInputStream;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.List;

/** 流式解析、校验并按批次异步落库评测集。 */
@Service
public class EvaluationSetImportWorker {
    private static final Logger logger = LoggerFactory.getLogger(EvaluationSetImportWorker.class);
    private static final int BATCH_SIZE = 1000;

    @Resource
    private EvaluationSetRepository setRepository;
    @Resource
    private EvaluationSetItemRepository itemRepository;
    @Resource
    private EvaluationSetImportParser importParser;
    @Resource
    private EvaluationStrategyRegistry strategyRegistry;
    @Resource
    private EvaluationSetObjectStorage objectStorage;

    /** 从临时文件分别打开解析流和 OSS 上传流，后台完成导入。 */
    public void execute(Long setId, Path tempFile, String originalFileName) {
        try {
            long sampleCount;
            try (FileInputStream excelInputStream = new FileInputStream(tempFile.toFile())) {
                sampleCount = importParser.parseBatches(
                        excelInputStream, originalFileName, BATCH_SIZE,
                        importItems -> processBatch(setId, importItems));
            }
            String ossUrl = objectStorage.upload(tempFile, setId, originalFileName);
            setRepository.completeImport(setId, sampleCount, ossUrl);
        } catch (IOException exception) {
            cleanupInsertedItems(setId, exception);
            throw new IllegalStateException("读取评测集临时文件失败", exception);
        } catch (RuntimeException exception) {
            cleanupInsertedItems(setId, exception);
            throw exception;
        } finally {
            try {
                Files.deleteIfExists(tempFile);
            } catch (IOException exception) {
                // 临时文件清理失败不影响已经完成的业务结果，仅记录为异步任务异常不可见的问题。
            }
        }
    }

    private void processBatch(Long setId, List<EvaluationSetItemImportRequest> importItems) {
        validateItems(importItems);
        var items = toEntities(setId, importItems);
        itemRepository.insertBatch(items);
    }

    private void validateItems(List<EvaluationSetItemImportRequest> items) {
        var strategy = strategyRegistry.get(EvaluationTypeEnum.EXTRACTION);
        try {
            for (var item : items) {
                var values = new ArrayList<FieldValue>();
                for (var value : item.getBaselineValues()) {
                    values.add(EvaluationSetMapping.INSTANCE.toFieldValue(value));
                }
                strategy.validateGroundTruth(values);
            }
        } catch (IllegalArgumentException exception) {
            throw new EvaluationSetImportException(
                    com.jd.mallcoo.common.enums.CodeEnum.FIELD_VALUES_INVALID,
                    com.jd.mallcoo.common.enums.CodeEnum.FIELD_VALUES_INVALID.getDesc(),
                    exception);
        }
    }

    private List<EvaluationSetItem> toEntities(Long setId, List<EvaluationSetItemImportRequest> importItems) {
        var items = new ArrayList<EvaluationSetItem>(importItems.size());
        for (var itemRequest : importItems) {
            items.add(com.jd.mallcoo.mp.utils.AuthRepUtil.initializeCreate(
                    () -> EvaluationSetMapping.INSTANCE.toItemEntity(itemRequest, setId)));
        }
        return items;
    }

    private void cleanupInsertedItems(Long setId, Throwable cause) {
        try {
            itemRepository.deleteBySetId(setId);
        } catch (RuntimeException cleanupException) {
            cause.addSuppressed(cleanupException);
            logger.error("清理失败评测集样本异常 setId={}", setId, cleanupException);
        }
    }
}
