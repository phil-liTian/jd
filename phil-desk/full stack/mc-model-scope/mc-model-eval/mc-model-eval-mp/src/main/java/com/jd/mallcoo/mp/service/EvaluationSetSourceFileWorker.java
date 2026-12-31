package com.jd.mallcoo.mp.service;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.ExcelWriter;
import com.jd.mallcoo.common.enums.CommonEnum;
import com.jd.mallcoo.common.enums.EvaluationSetSourceTypeEnum;
import com.jd.mallcoo.common.enums.FieldTypeEnum;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSet;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import jakarta.annotation.Resource;
import org.springframework.stereotype.Service;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** 将可导出评测集快照整理为兼容离线导入格式的 Excel 并上传 OSS。 */
@Service
public class EvaluationSetSourceFileWorker {
    private static final int BATCH_SIZE = 1000;
    private static final int ERROR_LENGTH_MAX = 1000;
    private static final String IMAGE_URL_HEADER = "图片地址";

    @Resource
    private EvaluationSetRepository setRepository;
    @Resource
    private EvaluationSetItemRepository itemRepository;
    @Resource
    private EvaluationSetObjectStorage objectStorage;

    public void execute(Long setId) {
        Path tempFile = null;
        try {
            var evaluationSet = requireSourceFileSupportedSet(setId);
            var fieldCodes = resolveFieldCodes(evaluationSet);
            tempFile = Files.createTempFile("evaluation-set-source-", ".xlsx");
            var writtenCount = writeExcel(tempFile, setId, fieldCodes);
            if (evaluationSet.getSampleCount() == null
                    || writtenCount != evaluationSet.getSampleCount()) {
                throw new IllegalStateException("评测集源文件样本数量与评测集快照不一致");
            }
            var fileName = "evaluation-set-" + setId + ".xlsx";
            String ossUrl = objectStorage.upload(tempFile, setId, fileName);
            if (!setRepository.completeSourceFileGeneration(setId, ossUrl)) {
                throw new IllegalStateException("评测集源文件状态已变化，无法登记 OSS 地址");
            }
        } catch (RuntimeException exception) {
            setRepository.failSourceFileGeneration(setId, truncate(exception.getMessage()));
            throw exception;
        } catch (IOException exception) {
            setRepository.failSourceFileGeneration(setId, truncate(exception.getMessage()));
            throw new IllegalStateException("生成评测集源文件失败", exception);
        } finally {
            if (tempFile != null) {
                try {
                    Files.deleteIfExists(tempFile);
                } catch (IOException ignored) {
                    // 临时文件清理失败不改变源文件生成结果。
                }
            }
        }
    }

    private EvaluationSet requireSourceFileSupportedSet(Long setId) {
        var evaluationSet = setRepository.getActiveById(setId);
        if (evaluationSet == null || !isSourceFileSupported(evaluationSet.getSourceType())) {
            throw new IllegalStateException(
                    "仅线上模型识别、线上人工识别和评测集迭代支持生成源文件");
        }
        return evaluationSet;
    }

    private boolean isSourceFileSupported(Integer sourceType) {
        return EvaluationSetSourceTypeEnum.ONLINE_MODEL.getCode().equals(sourceType)
                || EvaluationSetSourceTypeEnum.ONLINE_MANUAL.getCode().equals(sourceType)
                || EvaluationSetSourceTypeEnum.DERIVE.getCode().equals(sourceType);
    }

    private List<Integer> resolveFieldCodes(EvaluationSet evaluationSet) {
        if (evaluationSet.getFieldCodeList() == null
                || evaluationSet.getFieldCodeList().isEmpty()) {
            throw new IllegalStateException("评测集缺少导出字段配置");
        }
        var fieldCodes = new ArrayList<>(evaluationSet.getFieldCodeList());
        fieldCodes.sort(Comparator.naturalOrder());
        for (Integer fieldCode : fieldCodes) {
            var fieldType = CommonEnum.getEnum(fieldCode, FieldTypeEnum.class);
            if (fieldType == null || !fieldType.isExtractionField()) {
                throw new IllegalStateException("评测集包含不支持导出的字段 code：" + fieldCode);
            }
        }
        return fieldCodes;
    }

    private long writeExcel(Path tempFile, Long setId, List<Integer> fieldCodes) {
        ExcelWriter excelWriter = EasyExcel.write(tempFile.toFile())
                .head(buildHeader(fieldCodes))
                .build();
        try {
            var writeSheet = EasyExcel.writerSheet("samples").build();
            long writtenCount = 0L;
            Long lastId = null;
            var itemBatch = itemRepository.getBatch(setId, lastId, BATCH_SIZE);
            while (!itemBatch.isEmpty()) {
                excelWriter.write(toRows(itemBatch, fieldCodes), writeSheet);
                writtenCount += itemBatch.size();
                lastId = itemBatch.get(itemBatch.size() - 1).getId();
                itemBatch = itemRepository.getBatch(setId, lastId, BATCH_SIZE);
            }
            return writtenCount;
        } finally {
            excelWriter.finish();
        }
    }

    private List<List<String>> buildHeader(List<Integer> fieldCodes) {
        var header = new ArrayList<List<String>>(fieldCodes.size() + 1);
        header.add(List.of(IMAGE_URL_HEADER));
        for (Integer fieldCode : fieldCodes) {
            var fieldType = CommonEnum.getEnum(fieldCode, FieldTypeEnum.class);
            header.add(List.of(fieldType.getFieldDesc()));
        }
        return header;
    }

    private List<List<String>> toRows(List<EvaluationSetItem> items,
                                      List<Integer> fieldCodes) {
        var rows = new ArrayList<List<String>>(items.size());
        for (EvaluationSetItem item : items) {
            Map<Integer, String> valuesByCode = new HashMap<>();
            if (item.getBaselineValues() != null) {
                for (FieldValue value : item.getBaselineValues()) {
                    if (value != null && value.getCode() != null && value.getValue() != null) {
                        valuesByCode.put(value.getCode(), value.getValue());
                    }
                }
            }
            var row = new ArrayList<String>(fieldCodes.size() + 1);
            row.add(item.getImageUrl());
            for (Integer fieldCode : fieldCodes) {
                row.add(valuesByCode.getOrDefault(fieldCode, ""));
            }
            rows.add(row);
        }
        return rows;
    }

    private String truncate(String error) {
        var message = error == null || error.isBlank() ? "unknown source file error" : error;
        return message.length() <= ERROR_LENGTH_MAX
                ? message : message.substring(0, ERROR_LENGTH_MAX);
    }
}
