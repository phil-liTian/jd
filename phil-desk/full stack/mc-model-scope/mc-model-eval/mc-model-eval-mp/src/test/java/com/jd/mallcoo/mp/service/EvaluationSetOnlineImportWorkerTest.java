package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.mp.contract.request.OnlineEvaluationSetCreateRequest;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategy;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.repository.RecognitionMetadataFieldRepository;
import com.jd.mallcoo.mp.repository.RecognitionMetadataRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.mockito.ArgumentMatchers.anyList;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

/** Engine 识别记录在线导入测试。 */
@ExtendWith(MockitoExtension.class)
public class EvaluationSetOnlineImportWorkerTest {
    @Mock
    private RecognitionMetadataRepository metadataRepository;
    @Mock
    private RecognitionMetadataFieldRepository metadataFieldRepository;
    @Mock
    private EvaluationSetRepository setRepository;
    @Mock
    private EvaluationSetItemRepository itemRepository;
    @Mock
    private EvaluationStrategyRegistry strategyRegistry;
    @Mock
    private EvaluationStrategy strategy;
    @InjectMocks
    private EvaluationSetOnlineImportWorker worker;

    @Test
    public void executeShouldImportOnlySelectedBaselineFieldsAndPreferCleanValue() {
        var request = request(2);
        var first = metadata(20L, "https://example.com/20.jpg");
        var second = metadata(10L, "https://example.com/10.jpg");
        when(metadataRepository.getBatch(
                request.getCreateTimeStart(), request.getCreateTimeEnd(),
                request.getMallIdList(), null, 1000)).thenReturn(List.of(first, second));
        when(metadataFieldRepository.getByMetadataIds(
                List.of(20L, 10L), 901L, List.of(101, 202)))
                .thenReturn(List.of(
                        field(20L, 101, "原始商户", null),
                        field(20L, 202, "10.00", "9.90"),
                        field(10L, 101, "第二商户", null)));
        when(strategyRegistry.get(EvaluationTypeEnum.EXTRACTION)).thenReturn(strategy);

        worker.execute(1001L, request);

        @SuppressWarnings({"rawtypes", "unchecked"})
        ArgumentCaptor<List<EvaluationSetItem>> captor = ArgumentCaptor.forClass((Class) List.class);
        verify(itemRepository).insertBatch(captor.capture());
        var items = captor.getValue();
        assertEquals(2, items.size());
        assertEquals("原始商户", items.get(0).getBaselineValues().get(0).getValue());
        assertEquals("9.90", items.get(0).getBaselineValues().get(1).getValue());
        assertEquals(List.of(101),
                List.of(items.get(1).getBaselineValues().get(0).getCode()));
        verify(setRepository).completeImport(1001L, 2L);
        verify(itemRepository, never()).deleteBySetId(1001L);
    }

    @Test
    public void executeShouldContinueCursorPagingWhenFirstBatchHasNoBaselineFields() {
        var request = request(1);
        var first = metadata(20L, "https://example.com/20.jpg");
        var second = metadata(10L, "https://example.com/10.jpg");
        when(metadataRepository.getBatch(
                request.getCreateTimeStart(), request.getCreateTimeEnd(),
                request.getMallIdList(), null, 1000)).thenReturn(List.of(first));
        when(metadataRepository.getBatch(
                request.getCreateTimeStart(), request.getCreateTimeEnd(),
                request.getMallIdList(), 20L, 1000)).thenReturn(List.of(second));
        when(metadataFieldRepository.getByMetadataIds(
                List.of(20L), 901L, List.of(101, 202))).thenReturn(Collections.emptyList());
        when(metadataFieldRepository.getByMetadataIds(
                List.of(10L), 901L, List.of(101, 202)))
                .thenReturn(List.of(field(10L, 101, "第二商户", null)));
        when(strategyRegistry.get(EvaluationTypeEnum.EXTRACTION)).thenReturn(strategy);

        worker.execute(1002L, request);

        verify(metadataRepository).getBatch(
                request.getCreateTimeStart(), request.getCreateTimeEnd(),
                request.getMallIdList(), 20L, 1000);
        verify(itemRepository).insertBatch(anyList());
        verify(setRepository).completeImport(1002L, 1L);
    }

    private OnlineEvaluationSetCreateRequest request(int sampleCount) {
        var request = new OnlineEvaluationSetCreateRequest();
        request.setEvaluationType(EvaluationTypeEnum.EXTRACTION);
        request.setBaselineModelId(901L);
        request.setFieldCodeList(List.of(101, 202));
        request.setCreateTimeStart(LocalDateTime.of(2026, 8, 1, 0, 0));
        request.setCreateTimeEnd(LocalDateTime.of(2026, 8, 2, 0, 0));
        request.setMallIdList(List.of(100L));
        request.setSampleCount(sampleCount);
        return request;
    }

    private MRecognitionMetadata metadata(Long id, String imageUrl) {
        var metadata = new MRecognitionMetadata();
        metadata.setId(id);
        metadata.setImageUrl(imageUrl);
        return metadata;
    }

    private MRecognitionMetadataField field(Long metadataId, Integer code,
                                             String value, String cleanValue) {
        var field = new MRecognitionMetadataField();
        field.setMetadataId(metadataId);
        field.setFieldCode(code);
        field.setValue(value);
        field.setCleanValue(cleanValue);
        return field;
    }
}
