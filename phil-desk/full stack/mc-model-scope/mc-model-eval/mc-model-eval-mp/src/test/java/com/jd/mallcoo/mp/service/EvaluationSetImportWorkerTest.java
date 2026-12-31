package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemImportRequest;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategy;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.exception.EvaluationSetImportException;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.io.TempDir;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.io.InputStream;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.Collections;
import java.util.List;
import java.util.function.Consumer;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertSame;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.doAnswer;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.times;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

/** 评测集流式批量导入测试。 */
@ExtendWith(MockitoExtension.class)
public class EvaluationSetImportWorkerTest {

    @Mock
    private EvaluationSetRepository setRepository;
    @Mock
    private EvaluationSetItemRepository itemRepository;
    @Mock
    private EvaluationSetImportParser importParser;
    @Mock
    private EvaluationStrategyRegistry strategyRegistry;
    @Mock
    private EvaluationStrategy strategy;
    @Mock
    private EvaluationSetObjectStorage objectStorage;
    @InjectMocks
    private EvaluationSetImportWorker worker;
    @TempDir
    private Path tempDir;

    @Test
    public void executeShouldInsertAndReleaseEachParsedBatch() throws Exception {
        var tempFile = Files.write(tempDir.resolve("samples.xlsx"), new byte[]{1, 2, 3});
        when(strategyRegistry.get(EvaluationTypeEnum.EXTRACTION)).thenReturn(strategy);
        doAnswer(invocation -> {
            Consumer<List<EvaluationSetItemImportRequest>> consumer = invocation.getArgument(3);
            consumer.accept(List.of(item("1"), item("2")));
            consumer.accept(List.of(item("3")));
            return 3L;
        }).when(importParser).parseBatches(
                any(InputStream.class), eq("samples.xlsx"), eq(1000), any());
        when(objectStorage.upload(eq(tempFile), eq(101L), eq("samples.xlsx")))
                .thenReturn("oss://samples.xlsx");

        worker.execute(101L, tempFile, "samples.xlsx");

        @SuppressWarnings({"rawtypes", "unchecked"})
        ArgumentCaptor<List<EvaluationSetItem>> captor = ArgumentCaptor.forClass((Class) List.class);
        verify(itemRepository, times(2)).insertBatch(captor.capture());
        assertEquals(2, captor.getAllValues().get(0).size());
        assertEquals(1, captor.getAllValues().get(1).size());
        verify(setRepository).completeImport(101L, 3L, "oss://samples.xlsx");
        verify(itemRepository, never()).deleteBySetId(101L);
        assertFalse(Files.exists(tempFile));
    }

    @Test
    public void executeShouldCleanupInsertedBatchesWhenLaterBatchFails() throws Exception {
        var tempFile = Files.write(tempDir.resolve("invalid.xlsx"), new byte[]{1});
        var expected = new EvaluationSetImportException(CodeEnum.EVALUATION_SET_IMPORT_FILE_INVALID, "invalid");
        when(strategyRegistry.get(EvaluationTypeEnum.EXTRACTION)).thenReturn(strategy);
        doAnswer(invocation -> {
            Consumer<List<EvaluationSetItemImportRequest>> consumer = invocation.getArgument(3);
            consumer.accept(List.of(item("1")));
            throw expected;
        }).when(importParser).parseBatches(
                any(InputStream.class), eq("invalid.xlsx"), eq(1000), any());

        var actual = assertThrows(EvaluationSetImportException.class,
                () -> worker.execute(102L, tempFile, "invalid.xlsx"));

        assertSame(expected, actual);
        verify(itemRepository).deleteBySetId(102L);
        verify(objectStorage, never()).upload(any(Path.class), eq(102L), eq("invalid.xlsx"));
        verify(setRepository, never()).completeImport(eq(102L), eq(1L), any());
        assertFalse(Files.exists(tempFile));
    }

    private EvaluationSetItemImportRequest item(String suffix) {
        var item = new EvaluationSetItemImportRequest();
        item.setImageUrl("https://example.com/" + suffix + ".jpg");
        item.setBaselineValues(Collections.emptyList());
        return item;
    }
}
