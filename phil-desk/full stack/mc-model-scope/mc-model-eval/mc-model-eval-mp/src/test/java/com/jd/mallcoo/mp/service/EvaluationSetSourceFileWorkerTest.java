package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.EvaluationSetSourceTypeEnum;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemImportRequest;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSet;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.io.ByteArrayInputStream;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.atomic.AtomicReference;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyLong;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

/** 线上评测集源文件生成测试。 */
@ExtendWith(MockitoExtension.class)
public class EvaluationSetSourceFileWorkerTest {

    @Mock
    private EvaluationSetRepository setRepository;
    @Mock
    private EvaluationSetItemRepository itemRepository;
    @Mock
    private EvaluationSetObjectStorage objectStorage;
    @InjectMocks
    private EvaluationSetSourceFileWorker worker;

    @Test
    public void executeShouldGenerateImportCompatibleExcelAndUpload() throws Exception {
        var evaluationSet = onlineSet(2L);
        evaluationSet.setFieldCodeList(List.of(202, 101));
        when(setRepository.getActiveById(101L)).thenReturn(evaluationSet);
        when(itemRepository.getBatch(101L, null, 1000)).thenReturn(List.of(
                item(11L, "https://example.com/1.jpg",
                        field(202, "19.90"), field(101, "商户一")),
                item(12L, "https://example.com/2.jpg", field(101, "商户二"))));
        when(itemRepository.getBatch(101L, 12L, 1000)).thenReturn(List.of());
        var uploadedBytes = new AtomicReference<byte[]>();
        when(objectStorage.upload(any(Path.class), eq(101L),
                eq("evaluation-set-101.xlsx"))).thenAnswer(invocation -> {
                    Path file = invocation.getArgument(0);
                    uploadedBytes.set(Files.readAllBytes(file));
                    return "https://oss.example/evaluation-set-101.xlsx";
                });
        when(setRepository.completeSourceFileGeneration(
                101L, "https://oss.example/evaluation-set-101.xlsx")).thenReturn(true);

        worker.execute(101L);

        assertTrue(uploadedBytes.get().length > 0);
        var importedItems = new ArrayList<EvaluationSetItemImportRequest>();
        var parser = new EvaluationSetImportParser();
        var rowCount = parser.parseBatches(
                new ByteArrayInputStream(uploadedBytes.get()),
                "evaluation-set-101.xlsx", 1000, importedItems::addAll);
        assertEquals(2L, rowCount);
        assertEquals("https://example.com/1.jpg", importedItems.get(0).getImageUrl());
        assertEquals(List.of(101, 202), importedItems.get(0).getBaselineValues().stream()
                .map(value -> value.getCode()).toList());
        assertEquals(List.of("商户一", "19.90"), importedItems.get(0).getBaselineValues().stream()
                .map(value -> value.getValue()).toList());
        assertEquals(List.of(101), importedItems.get(1).getBaselineValues().stream()
                .map(value -> value.getCode()).toList());
        verify(setRepository).completeSourceFileGeneration(
                101L, "https://oss.example/evaluation-set-101.xlsx");
        verify(setRepository, never()).failSourceFileGeneration(anyLong(), any());
    }

    @Test
    public void executeShouldGenerateImportCompatibleExcelForDerivedSet() throws Exception {
        var evaluationSet = onlineSet(1L);
        evaluationSet.setSourceType(EvaluationSetSourceTypeEnum.DERIVE.getCode());
        evaluationSet.setFieldCodeList(List.of(101));
        when(setRepository.getActiveById(101L)).thenReturn(evaluationSet);
        when(itemRepository.getBatch(101L, null, 1000)).thenReturn(List.of(
                item(11L, "https://example.com/1.jpg", field(101, "商户一"))));
        when(itemRepository.getBatch(101L, 11L, 1000)).thenReturn(List.of());
        when(objectStorage.upload(any(Path.class), eq(101L),
                eq("evaluation-set-101.xlsx")))
                .thenReturn("https://oss.example/evaluation-set-101.xlsx");
        when(setRepository.completeSourceFileGeneration(
                101L, "https://oss.example/evaluation-set-101.xlsx")).thenReturn(true);

        worker.execute(101L);

        verify(setRepository).completeSourceFileGeneration(
                101L, "https://oss.example/evaluation-set-101.xlsx");
        verify(setRepository, never()).failSourceFileGeneration(anyLong(), any());
    }

    @Test
    public void executeShouldPersistFailureWithoutCompletingWhenUploadFails() {
        var evaluationSet = onlineSet(1L);
        evaluationSet.setFieldCodeList(List.of(101));
        when(setRepository.getActiveById(101L)).thenReturn(evaluationSet);
        when(itemRepository.getBatch(101L, null, 1000)).thenReturn(List.of(
                item(11L, "https://example.com/1.jpg", field(101, "商户一"))));
        when(itemRepository.getBatch(101L, 11L, 1000)).thenReturn(List.of());
        when(objectStorage.upload(any(Path.class), eq(101L),
                eq("evaluation-set-101.xlsx")))
                .thenThrow(new IllegalStateException("oss unavailable"));

        var exception = assertThrows(IllegalStateException.class, () -> worker.execute(101L));

        assertEquals("oss unavailable", exception.getMessage());
        var errorCaptor = ArgumentCaptor.forClass(String.class);
        verify(setRepository).failSourceFileGeneration(eq(101L), errorCaptor.capture());
        assertEquals("oss unavailable", errorCaptor.getValue());
        verify(setRepository, never()).completeSourceFileGeneration(anyLong(), any());
    }

    private EvaluationSet onlineSet(long sampleCount) {
        var set = new EvaluationSet();
        set.setId(101L);
        set.setSourceType(EvaluationSetSourceTypeEnum.ONLINE_MODEL.getCode());
        set.setSampleCount(sampleCount);
        return set;
    }

    private EvaluationSetItem item(Long id, String imageUrl, FieldValue... values) {
        var item = new EvaluationSetItem();
        item.setId(id);
        item.setSetId(101L);
        item.setImageUrl(imageUrl);
        item.setBaselineValues(List.of(values));
        return item;
    }

    private FieldValue field(Integer code, String value) {
        var field = new FieldValue();
        field.setCode(code);
        field.setValue(value);
        return field;
    }
}
