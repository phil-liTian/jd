package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.common.enums.FieldTypeEnum;
import com.jd.mallcoo.mp.exception.EvaluationSetImportException;
import org.junit.jupiter.api.Test;
import org.apache.poi.xssf.usermodel.XSSFWorkbook;

import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.util.ArrayList;
import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertSame;
import static org.junit.jupiter.api.Assertions.assertThrows;

/** 评测集 Excel 文件解析测试。 */
public class EvaluationSetImportParserTest {
    private final EvaluationSetImportParser parser = new EvaluationSetImportParser();

    @Test
    public void fieldTypeShouldMapChineseHeaderToCode() {
        assertEquals(FieldTypeEnum.MALL_NAME, FieldTypeEnum.getByFieldDesc("商场名称"));
        assertEquals(FieldTypeEnum.MERCHANT_NAME, FieldTypeEnum.getByFieldDesc("商户名称"));
        assertEquals(Integer.valueOf(102), FieldTypeEnum.MALL_NAME.getCode());
        assertEquals(Integer.valueOf(101), FieldTypeEnum.MERCHANT_NAME.getCode());
    }

    @Test
    public void fieldTypeShouldExcludePhaseTwoHeaders() {
        assertEquals(EvaluationTypeEnum.CLASSIFICATION,
                FieldTypeEnum.RECEIPT_TYPE.getEvaluationType());
        assertEquals(EvaluationTypeEnum.FULL_TEXT,
                FieldTypeEnum.TEXT.getEvaluationType());
        assertEquals(FieldTypeEnum.RECEIPT_TYPE, FieldTypeEnum.getByFieldDesc("票据类型"));
        assertNull(FieldTypeEnum.getExtractionByFieldDesc("票据类型"));
        assertNull(FieldTypeEnum.getExtractionByDesc("tamperTp"));
    }

    @Test
    public void parseShouldRejectUnsupportedFileExtension() {
        var exception = assertThrows(EvaluationSetImportException.class, () -> parser.parseBatches(
                new ByteArrayInputStream(new byte[]{1}), "samples.txt", 2, batch -> { }));

        assertEquals(CodeEnum.EVALUATION_SET_IMPORT_FILE_UNSUPPORTED, exception.getCode());
    }

    @Test
    public void parseShouldConsumeRowsInFixedSizeBatches() throws IOException {
        var batches = new ArrayList<List<String>>();

        var rowCount = parser.parseBatches(
                new ByteArrayInputStream(workbookBytes(3)), "samples.xlsx", 2,
                batch -> batches.add(batch.stream().map(item -> item.getImageUrl()).toList()));

        assertEquals(3L, rowCount);
        assertEquals(List.of("https://example.com/1.jpg", "https://example.com/2.jpg"), batches.get(0));
        assertEquals(List.of("https://example.com/3.jpg"), batches.get(1));
    }

    @Test
    public void parseShouldPropagateBatchConsumerFailure() throws IOException {
        var expected = new IllegalStateException("database unavailable");

        var actual = assertThrows(IllegalStateException.class, () -> parser.parseBatches(
                new ByteArrayInputStream(workbookBytes(1)), "samples.xlsx", 1,
                batch -> { throw expected; }));

        assertSame(expected, actual);
    }

    @Test
    public void diskReadCacheShouldStoreUtf8ValuesAndReleaseResources() {
        var cache = new EvaluationSetDiskReadCache();
        cache.init(null);
        try {
            cache.put("商场名称");
            cache.put(null);
            cache.put("https://example.com/1.jpg");
            cache.putFinished();

            assertEquals("商场名称", cache.get(0));
            assertNull(cache.get(1));
            assertEquals("https://example.com/1.jpg", cache.get(2));
            assertNull(cache.get(3));
        } finally {
            cache.destroy();
        }
        assertThrows(IllegalStateException.class, () -> cache.put("destroyed"));
    }

    private byte[] workbookBytes(int rowCount) throws IOException {
        try (var workbook = new XSSFWorkbook();
             var outputStream = new ByteArrayOutputStream()) {
            var sheet = workbook.createSheet("samples");
            var header = sheet.createRow(0);
            header.createCell(0).setCellValue("图片地址");
            header.createCell(1).setCellValue("商场名称");
            for (int index = 1; index <= rowCount; index++) {
                var row = sheet.createRow(index);
                row.createCell(0).setCellValue("https://example.com/" + index + ".jpg");
                row.createCell(1).setCellValue("商场" + index);
            }
            workbook.write(outputStream);
            return outputStream.toByteArray();
        }
    }
}
