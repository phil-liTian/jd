package com.jd.mallcoo.mp.service;

import cn.hutool.core.util.StrUtil;
import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.context.AnalysisContext;
import com.alibaba.excel.event.AnalysisEventListener;
import com.alibaba.excel.exception.ExcelAnalysisStopException;
import com.alibaba.excel.support.ExcelTypeEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.FieldTypeEnum;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemImportRequest;
import com.jd.mallcoo.mp.contract.request.FieldValueRequest;
import com.jd.mallcoo.mp.exception.EvaluationSetImportException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import java.io.InputStream;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Objects;
import java.util.Set;
import java.util.TreeMap;
import java.util.function.Consumer;
import java.util.stream.Collectors;

/** 使用 EasyExcel 解析评测集 Excel 宽表文件。 */
@Component
public class EvaluationSetImportParser {
    private static final Logger logger = LoggerFactory.getLogger(EvaluationSetImportParser.class);
    private static final String IMAGE_URL_HEADER = "图片地址";
    private static final int IMPORT_ROW_COUNT_MAX = 200000;

    /**
     * 流式解析 Excel，并按固定大小同步交给调用方处理；内存中最多保留一个批次。
     * 调用方负责管理输入流生命周期，batchConsumer 不应在方法返回后继续持有批次。
     */
    public long parseBatches(InputStream inputStream, String fileName, int batchSize,
                             Consumer<List<EvaluationSetItemImportRequest>> batchConsumer) {
        if (batchSize <= 0) {
            throw new IllegalArgumentException("batchSize 必须大于 0");
        }
        Objects.requireNonNull(batchConsumer, "batchConsumer 不能为空");
        return parseExcel(inputStream, fileName, resolveExcelType(fileName), batchSize, batchConsumer);
    }

    /**
     * 只读取并校验表头。该方法会在表头读取完成后立即停止 EasyExcel，避免请求线程解析整份文件。
     */
    public ImportHeader validateHeader(InputStream inputStream, String fileName) {
        var excelType = resolveExcelType(fileName);
        var header = new HeaderAccumulator();
        try {
            EasyExcel.read(inputStream, new HeaderListener(header))
                    .excelType(excelType)
                    .readCache(new EvaluationSetDiskReadCache())
                    .autoCloseStream(false)
                    .ignoreEmptyRow(true)
                    .sheet(0)
                    .headRowNumber(1)
                    .doRead();
        } catch (ExcelAnalysisStopException ignored) {
            return header.finish(excelType);
        } catch (RuntimeException exception) {
            var importException = findImportException(exception);
            if (importException != null) {
                throw importException;
            }
            logger.warn("校验评测集导入文件表头失败 fileName={}", fileName, exception);
            throw new EvaluationSetImportException(
                    CodeEnum.EVALUATION_SET_IMPORT_FILE_INVALID,
                    "文件无法解析，请确认文件格式及内容正确",
                    exception);
        }
        return header.finish(excelType);
    }

    private long parseExcel(InputStream inputStream, String fileName, ExcelTypeEnum excelType,
                            int batchSize,
                            Consumer<List<EvaluationSetItemImportRequest>> batchConsumer) {
        var accumulator = new ImportAccumulator(batchSize, batchConsumer);
        try {
            EasyExcel.read(inputStream, new ImportRowListener(accumulator))
                    .excelType(excelType)
                    .readCache(new EvaluationSetDiskReadCache())
                    .autoCloseStream(false)
                    .ignoreEmptyRow(true)
                    .sheet(0)
                    .headRowNumber(1)
                    .doRead();
            return accumulator.finish();
        } catch (EvaluationSetImportException exception) {
            throw exception;
        } catch (RuntimeException exception) {
            var processingException = findBatchProcessingException(exception);
            if (processingException != null) {
                throw processingException;
            }
            var importException = findImportException(exception);
            if (importException != null) {
                throw importException;
            }
            logger.warn("解析评测集导入文件失败 fileName={}", fileName, exception);
            throw new EvaluationSetImportException(
                    CodeEnum.EVALUATION_SET_IMPORT_FILE_INVALID,
                    "文件无法解析，请确认文件格式及内容正确",
                    exception);
        }
    }

    private ExcelTypeEnum resolveExcelType(String fileName) {
        if (StrUtil.isBlank(fileName)) {
            throw new EvaluationSetImportException(
                    CodeEnum.EVALUATION_SET_IMPORT_FILE_UNSUPPORTED,
                    CodeEnum.EVALUATION_SET_IMPORT_FILE_UNSUPPORTED.getDesc());
        }
        var normalizedName = fileName.toLowerCase(Locale.ROOT);
        if (normalizedName.endsWith(".xlsx")) {
            return ExcelTypeEnum.XLSX;
        }
        if (normalizedName.endsWith(".xls")) {
            return ExcelTypeEnum.XLS;
        }
        throw new EvaluationSetImportException(
                CodeEnum.EVALUATION_SET_IMPORT_FILE_UNSUPPORTED,
                CodeEnum.EVALUATION_SET_IMPORT_FILE_UNSUPPORTED.getDesc());
    }

    private EvaluationSetImportException findImportException(Throwable throwable) {
        Throwable current = throwable;
        while (current != null) {
            if (current instanceof EvaluationSetImportException importException) {
                return importException;
            }
            current = current.getCause();
        }
        return null;
    }

    private RuntimeException findBatchProcessingException(Throwable throwable) {
        Throwable current = throwable;
        while (current != null) {
            if (current instanceof BatchProcessingException processingException
                    && processingException.getCause() instanceof RuntimeException cause) {
                return cause;
            }
            current = current.getCause();
        }
        return null;
    }

    private static EvaluationSetImportException invalid(String message) {
        return new EvaluationSetImportException(CodeEnum.EVALUATION_SET_IMPORT_FILE_INVALID, message);
    }

    /** 已通过表头校验的 Excel 元数据。 */
    public record ImportHeader(ExcelTypeEnum excelType, List<Integer> fieldCodes) {
    }

    private static class HeaderListener extends AnalysisEventListener<Map<Integer, String>> {
        private final HeaderAccumulator accumulator;

        private HeaderListener(HeaderAccumulator accumulator) {
            this.accumulator = accumulator;
        }

        @Override
        public void invokeHeadMap(Map<Integer, String> headMap, AnalysisContext context) {
            accumulator.acceptHead(headMap);
            throw new ExcelAnalysisStopException();
        }

        @Override
        public void invoke(Map<Integer, String> row, AnalysisContext context) {
            // 没有表头时由 finish() 统一报错；正常情况下不会走到这里。
        }

        @Override
        public void doAfterAllAnalysed(AnalysisContext context) {
            // 统一在 finish() 中校验空文件。
        }
    }

    private static class HeaderAccumulator {
        private final Map<Integer, FieldTypeEnum> fieldTypeByColumn = new LinkedHashMap<>();
        private Integer imageUrlColumn;

        private void acceptHead(Map<Integer, String> headMap) {
            Set<Integer> fieldCodes = new HashSet<>();
            for (Map.Entry<Integer, String> entry : new TreeMap<>(headMap).entrySet()) {
                var header = ImportAccumulator.normalizeHeader(entry.getValue());
                if (StrUtil.isBlank(header)) {
                    continue;
                }
                if (IMAGE_URL_HEADER.equals(header)) {
                    if (imageUrlColumn != null) {
                        throw invalid("表头“图片地址”不能重复");
                    }
                    imageUrlColumn = entry.getKey();
                    continue;
                }
                var fieldType = FieldTypeEnum.getExtractionByFieldDesc(header);
                if (fieldType == null) {
                    throw invalid("不支持的字段表头：“" + header + "”");
                }
                if (!fieldCodes.add(fieldType.getCode())) {
                    throw invalid("字段表头“" + header + "”重复");
                }
                fieldTypeByColumn.put(entry.getKey(), fieldType);
            }
            if (imageUrlColumn == null) {
                throw invalid("缺少必填表头“图片地址”");
            }
            if (fieldTypeByColumn.isEmpty()) {
                throw invalid("至少需要一个业务字段表头");
            }
        }

        private ImportHeader finish(ExcelTypeEnum excelType) {
            if (imageUrlColumn == null || fieldTypeByColumn.isEmpty()) {
                throw invalid("文件不包含有效表头");
            }
            var fieldCodes = fieldTypeByColumn.values().stream()
                    .map(FieldTypeEnum::getCode)
                    .sorted()
                    .collect(Collectors.toList());
            return new ImportHeader(excelType, fieldCodes);
        }
    }

    /** 使用 Map 行数据规避 Java 17 下 EasyExcel 2.x Bean/CGLIB 反射访问问题。 */
    private static class ImportRowListener extends AnalysisEventListener<Map<Integer, String>> {
        private final ImportAccumulator accumulator;

        private ImportRowListener(ImportAccumulator accumulator) {
            this.accumulator = accumulator;
        }

        @Override
        public void invokeHeadMap(Map<Integer, String> headMap, AnalysisContext context) {
            accumulator.acceptHead(headMap);
        }

        @Override
        public void invoke(Map<Integer, String> row, AnalysisContext context) {
            accumulator.acceptRow(row, context.readRowHolder().getRowIndex() + 1);
        }

        @Override
        public void doAfterAllAnalysed(AnalysisContext context) {
            // 统一在读取结束后由 accumulator 校验空文件。
        }
    }

    /** Excel 表头映射和逐行校验逻辑。 */
    private static class ImportAccumulator {
        private final int batchSize;
        private final Consumer<List<EvaluationSetItemImportRequest>> batchConsumer;
        private final Map<Integer, FieldTypeEnum> fieldTypeByColumn = new LinkedHashMap<>();
        private List<EvaluationSetItemImportRequest> items;
        private Integer imageUrlColumn;
        private long rowCount;

        private ImportAccumulator(int batchSize,
                                  Consumer<List<EvaluationSetItemImportRequest>> batchConsumer) {
            this.batchSize = batchSize;
            this.batchConsumer = batchConsumer;
            this.items = new ArrayList<>(batchSize);
        }

        public void acceptHead(Map<Integer, String> headMap) {
            Set<Integer> fieldCodes = new HashSet<>();
            for (Map.Entry<Integer, String> entry : new TreeMap<>(headMap).entrySet()) {
                var header = normalizeHeader(entry.getValue());
                if (StrUtil.isBlank(header)) {
                    continue;
                }
                if (IMAGE_URL_HEADER.equals(header)) {
                    if (imageUrlColumn != null) {
                        throw invalid("表头“图片地址”不能重复");
                    }
                    imageUrlColumn = entry.getKey();
                    continue;
                }
                var fieldType = FieldTypeEnum.getExtractionByFieldDesc(header);
                if (fieldType == null) {
                    throw invalid("不支持的字段表头：“" + header + "”");
                }
                if (!fieldCodes.add(fieldType.getCode())) {
                    throw invalid("字段表头“" + header + "”重复");
                }
                fieldTypeByColumn.put(entry.getKey(), fieldType);
            }
            if (imageUrlColumn == null) {
                throw invalid("缺少必填表头“图片地址”");
            }
            if (fieldTypeByColumn.isEmpty()) {
                throw invalid("至少需要一个业务字段表头");
            }
        }

        public void acceptRow(Map<Integer, String> row, int rowNumber) {
            if (rowCount >= IMPORT_ROW_COUNT_MAX) {
                throw new EvaluationSetImportException(
                        CodeEnum.EVALUATION_SET_IMPORT_LIMIT_EXCEEDED,
                        CodeEnum.EVALUATION_SET_IMPORT_LIMIT_EXCEEDED.getDesc());
            }
            var imageUrl = StrUtil.trim(row.get(imageUrlColumn));
            if (StrUtil.isBlank(imageUrl)) {
                throw invalid("第 " + rowNumber + " 行“图片地址”不能为空");
            }
            if (imageUrl.length() > 2000) {
                throw invalid("第 " + rowNumber + " 行“图片地址”不能超过 2000 个字符");
            }
            var baselineValues = new ArrayList<FieldValueRequest>();
            for (Map.Entry<Integer, FieldTypeEnum> entry : fieldTypeByColumn.entrySet()) {
                var value = row.get(entry.getKey());
                if (StrUtil.isBlank(value)) {
                    continue;
                }
                var fieldValue = new FieldValueRequest();
                fieldValue.setCode(entry.getValue().getCode());
                fieldValue.setValue(value);
                baselineValues.add(fieldValue);
            }
            var item = new EvaluationSetItemImportRequest();
            item.setImageUrl(imageUrl);
            item.setBaselineValues(baselineValues);
            items.add(item);
            rowCount++;
            if (items.size() >= batchSize) {
                flush();
            }
        }

        public long finish() {
            if (rowCount == 0L) {
                throw invalid("导入文件不包含样本数据");
            }
            flush();
            return rowCount;
        }

        private void flush() {
            if (items.isEmpty()) {
                return;
            }
            try {
                batchConsumer.accept(items);
            } catch (EvaluationSetImportException exception) {
                throw exception;
            } catch (RuntimeException exception) {
                throw new BatchProcessingException(exception);
            }
            items = new ArrayList<>(batchSize);
        }

        private static String normalizeHeader(String header) {
            var normalized = StrUtil.trim(header);
            if (StrUtil.isNotEmpty(normalized) && normalized.charAt(0) == 0xFEFF) {
                return StrUtil.trim(normalized.substring(1));
            }
            return normalized;
        }
    }

    /** 区分批次消费异常和 Excel 文件解析异常，避免把数据库错误误报为文件格式错误。 */
    private static class BatchProcessingException extends RuntimeException {
        private BatchProcessingException(RuntimeException cause) {
            super(cause);
        }
    }
}
