package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.BaselineDerivationTypeEnum;
import com.jd.mallcoo.common.enums.EvaluationSetSourceTypeEnum;
import com.jd.mallcoo.common.enums.EvaluationSetSourceFileStatusEnum;
import com.jd.mallcoo.common.enums.EvaluationSetStatusEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategy;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.contract.request.EvaluationSetCreateRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetDeriveRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetIdRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemImportRequest;
import com.jd.mallcoo.mp.contract.request.OnlineEvaluationSetCreateRequest;
import com.jd.mallcoo.mp.contract.request.ManualEvaluationSetCreateRequest;
import com.jd.mallcoo.mp.contract.request.ManualEvaluationSetRetryRequest;
import com.jd.mallcoo.mp.exception.EvaluationSetImportException;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskSampleRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSet;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationReport;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import com.jd.mallcoo.pojo.mongo.eval.TaskConfig;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.pojo.mongo.model.FieldDTO;
import com.alibaba.excel.support.ExcelTypeEnum;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.Spy;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.mock.web.MockMultipartFile;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyLong;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.doNothing;
import static org.mockito.Mockito.doAnswer;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

import java.util.Collections;
import java.util.List;
import java.io.InputStream;
import java.nio.file.Path;
import java.time.LocalDateTime;

/**
 * 评测集导入记录业务规则测试。
 */
@ExtendWith(MockitoExtension.class)
public class EvaluationSetServiceTest {

    @Mock
    private EvaluationSetRepository evaluationSetRepository;

    @Mock
    private EvaluationSetItemRepository evaluationSetItemRepository;

    @Mock
    private EvaluationStrategyRegistry strategyRegistry;

    @Mock
    private EvaluationStrategy evaluationStrategy;

    @Mock
    private EvaluationSetImportParser importParser;

    @Mock
    private EvaluationTaskRepository evaluationTaskRepository;

    @Mock
    private EvaluationTaskSampleRepository evaluationTaskSampleRepository;

    @Mock
    private EvaluationSetDerivationWorker derivationWorker;

    @Mock
    private EvaluationSetImportWorker importWorker;

    @Mock
    private EvaluationSetManualImportWorker manualImportWorker;

    @Mock
    private EvaluationSetSourceFileWorker sourceFileWorker;

    @Mock
    private ModelEngineVersionService modelEngineVersionService;

    @Spy
    @InjectMocks
    private EvaluationSetService evaluationSetService;

    @Test
    public void createShouldInitializeImmutableSetRecord() {
        var request = new EvaluationSetCreateRequest();
        request.setName("  extraction-set  ");
        request.setEvaluationType(EvaluationTypeEnum.EXTRACTION);
        request.setBaselineModelId(501L);
        var file = importFile();
        when(modelEngineVersionService.getMatchingVersion(501L, EvaluationTypeEnum.EXTRACTION))
                .thenReturn(new ModelEngineVersion());
        when(importParser.validateHeader(any(InputStream.class), eq("samples.xlsx")))
                .thenReturn(new EvaluationSetImportParser.ImportHeader(
                        ExcelTypeEnum.XLSX, Collections.singletonList(101)));
        doAnswer(invocation -> {
            EvaluationSet entity = invocation.getArgument(0);
            entity.setId(101L);
            return null;
        }).when(evaluationSetRepository).insert(any(EvaluationSet.class));
        doNothing().when(evaluationSetService)
                .dispatchImport(eq(101L), any(Path.class), eq("samples.xlsx"));

        var result = evaluationSetService.create(request, file);

        var captor = ArgumentCaptor.forClass(EvaluationSet.class);
        verify(evaluationSetRepository).insert(captor.capture());
        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        assertEquals(Long.valueOf(101L), result.getData());
        assertEquals("extraction-set", captor.getValue().getName());
        assertEquals(Long.valueOf(0L), captor.getValue().getSampleCount());
        assertEquals(EvaluationSetStatusEnum.IMPORTING.getCode(), captor.getValue().getImportStatus());
        assertEquals(EvaluationSetSourceTypeEnum.EXCEL.getCode(), captor.getValue().getSourceType());
        assertEquals(Long.valueOf(501L), captor.getValue().getBaselineModelId());
    }

    @Test
    public void createShouldReturnImportError() {
        var request = new EvaluationSetCreateRequest();
        request.setName("excel-set");
        request.setEvaluationType(EvaluationTypeEnum.EXTRACTION);
        var file = importFile();
        when(importParser.validateHeader(any(InputStream.class), eq("samples.xlsx")))
                .thenThrow(new EvaluationSetImportException(
                CodeEnum.EVALUATION_SET_IMPORT_FILE_INVALID, "缺少必填表头“图片地址”"));

        var result = evaluationSetService.create(request, file);

        assertEquals(CodeEnum.EVALUATION_SET_IMPORT_FILE_INVALID.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository, never()).insert(any(EvaluationSet.class));
    }

    @Test
    public void createShouldRejectDuplicateName() {
        var request = new EvaluationSetCreateRequest();
        request.setName(" duplicate-set ");
        request.setEvaluationType(EvaluationTypeEnum.EXTRACTION);
        var file = importFile();
        when(evaluationSetRepository.existsByName("duplicate-set")).thenReturn(true);

        var result = evaluationSetService.create(request, file);

        assertEquals(CodeEnum.BAD_REQUEST.getCode().intValue(), result.getBizCode());
        verify(importParser, never()).validateHeader(any(InputStream.class), any());
        verify(evaluationSetRepository, never()).insert(any(EvaluationSet.class));
    }

    @Test
    public void createOnlineShouldRejectFieldOutsideBaselineModel() {
        var request = new OnlineEvaluationSetCreateRequest();
        request.setName("online-set");
        request.setEvaluationType(EvaluationTypeEnum.EXTRACTION);
        request.setBaselineModelId(501L);
        request.setFieldCodeList(List.of(202));
        request.setCreateTimeStart(LocalDateTime.of(2026, 8, 1, 0, 0));
        request.setCreateTimeEnd(LocalDateTime.of(2026, 8, 2, 0, 0));
        request.setSampleCount(100);
        request.setMallIdList(List.of(1001L));
        var version = new ModelEngineVersion();
        var modelField = new FieldDTO();
        modelField.setCode(101);
        version.setFieldCodes(List.of(modelField));
        when(modelEngineVersionService.getMatchingVersion(501L, EvaluationTypeEnum.EXTRACTION))
                .thenReturn(version);

        var result = evaluationSetService.createOnline(request);

        assertEquals(CodeEnum.BAD_REQUEST.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository, never()).insert(any(EvaluationSet.class));
    }

    @Test
    public void createManualOnlineShouldCreateSetWithoutBaselineModel() {
        var request = manualRequest();
        request.setManualIdentifyOwner(List.of(2, 3));
        doAnswer(invocation -> {
            EvaluationSet entity = invocation.getArgument(0);
            entity.setId(102L);
            return null;
        }).when(evaluationSetRepository).insert(any(EvaluationSet.class));
        doNothing().when(evaluationSetService)
                .dispatchManualImport(eq(102L), eq(request));

        var result = evaluationSetService.createManualOnline(request);

        var captor = ArgumentCaptor.forClass(EvaluationSet.class);
        verify(evaluationSetRepository).insert(captor.capture());
        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        assertEquals(Long.valueOf(102L), result.getData());
        assertEquals(EvaluationSetSourceTypeEnum.ONLINE_MANUAL.getCode(),
                captor.getValue().getSourceType());
        assertEquals(EvaluationTypeEnum.EXTRACTION.getCode(),
                captor.getValue().getEvaluationType());
        assertNull(captor.getValue().getBaselineModelId());
        assertEquals(List.of(101, 202), captor.getValue().getFieldCodeList());
        assertEquals(EvaluationSetSourceFileStatusEnum.NOT_GENERATED.getCode(),
                captor.getValue().getSourceFileStatus());
    }

    @Test
    public void generateSourceFileShouldClaimReadyOnlineSetAndDispatch() {
        var request = new EvaluationSetIdRequest();
        request.setSetId(101L);
        var set = sourceSet();
        set.setSourceType(EvaluationSetSourceTypeEnum.ONLINE_MODEL.getCode());
        set.setImportStatus(EvaluationSetStatusEnum.READY.getCode());
        when(evaluationSetRepository.getActiveById(101L)).thenReturn(set);
        when(evaluationSetRepository.beginSourceFileGeneration(101L)).thenReturn(true);
        doNothing().when(evaluationSetService).dispatchSourceFileGeneration(101L);

        var result = evaluationSetService.generateSourceFile(request);

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository).beginSourceFileGeneration(101L);
        verify(evaluationSetService).dispatchSourceFileGeneration(101L);
    }

    @Test
    public void generateSourceFileShouldClaimReadyDerivedSetAndDispatch() {
        var request = new EvaluationSetIdRequest();
        request.setSetId(101L);
        var set = sourceSet();
        set.setSourceType(EvaluationSetSourceTypeEnum.DERIVE.getCode());
        set.setImportStatus(EvaluationSetStatusEnum.READY.getCode());
        when(evaluationSetRepository.getActiveById(101L)).thenReturn(set);
        when(evaluationSetRepository.beginSourceFileGeneration(101L)).thenReturn(true);
        doNothing().when(evaluationSetService).dispatchSourceFileGeneration(101L);

        var result = evaluationSetService.generateSourceFile(request);

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository).beginSourceFileGeneration(101L);
        verify(evaluationSetService).dispatchSourceFileGeneration(101L);
    }

    @Test
    public void generateSourceFileShouldBeIdempotentWhenOssUrlExists() {
        var request = new EvaluationSetIdRequest();
        request.setSetId(101L);
        var set = sourceSet();
        set.setSourceType(EvaluationSetSourceTypeEnum.ONLINE_MANUAL.getCode());
        set.setImportStatus(EvaluationSetStatusEnum.READY.getCode());
        set.setOssUrl("https://oss.example/evaluation-set-101.xlsx");
        when(evaluationSetRepository.getActiveById(101L)).thenReturn(set);

        var result = evaluationSetService.generateSourceFile(request);

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository, never()).beginSourceFileGeneration(anyLong());
        verify(evaluationSetService, never()).dispatchSourceFileGeneration(anyLong());
    }

    @Test
    public void createManualOnlineShouldRejectUnsupportedField() {
        var request = manualRequest();
        request.setFieldCodeList(List.of(203));

        var result = evaluationSetService.createManualOnline(request);

        assertEquals(CodeEnum.BAD_REQUEST.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository, never()).insert(any(EvaluationSet.class));
    }

    @Test
    public void createManualOnlineShouldRequireIdentifyOwner() {
        var request = manualRequest();
        request.setManualIdentifyOwner(null);

        var result = evaluationSetService.createManualOnline(request);

        assertEquals(CodeEnum.BAD_REQUEST.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository, never()).insert(any(EvaluationSet.class));
    }

    @Test
    public void createManualOnlineShouldRejectUnsupportedIdentifyOwner() {
        var request = manualRequest();
        request.setManualIdentifyOwner(List.of(1));

        var result = evaluationSetService.createManualOnline(request);

        assertEquals(CodeEnum.BAD_REQUEST.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository, never()).insert(any(EvaluationSet.class));
    }

    @Test
    public void retryManualOnlineShouldClearFailedItemsAndDispatchAgain() {
        var request = manualRetryRequest();
        var set = sourceSet();
        set.setSourceType(EvaluationSetSourceTypeEnum.ONLINE_MANUAL.getCode());
        set.setImportStatus(EvaluationSetStatusEnum.FAILED.getCode());
        set.setBaselineModelId(null);
        set.setFieldCodeList(List.of(101, 202));
        when(evaluationSetRepository.getActiveById(101L)).thenReturn(set);
        when(evaluationSetRepository.beginImportRetry(101L)).thenReturn(true);
        doNothing().when(evaluationSetService).dispatchManualImport(101L, request);

        var result = evaluationSetService.retryManualOnline(request);

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        verify(evaluationSetItemRepository).deleteBySetId(101L);
        verify(evaluationSetService).dispatchManualImport(101L, request);
    }

    @Test
    public void deleteShouldOnlySoftDeleteSetAndKeepItems() {
        var request = new EvaluationSetIdRequest();
        request.setSetId(101L);
        var set = sourceSet();
        set.setImportStatus(EvaluationSetStatusEnum.READY.getCode());
        when(evaluationSetRepository.getActiveById(101L)).thenReturn(set);
        when(evaluationTaskRepository.existsBySetId(101L)).thenReturn(false);
        when(evaluationSetRepository.softDelete(101L)).thenReturn(true);

        var result = evaluationSetService.delete(request);

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository).softDelete(101L);
        verify(evaluationSetItemRepository, never()).deleteBySetId(anyLong());
    }

    @Test
    public void deleteShouldRejectSetReferencedByTask() {
        var request = new EvaluationSetIdRequest();
        request.setSetId(101L);
        var set = sourceSet();
        set.setImportStatus(EvaluationSetStatusEnum.READY.getCode());
        when(evaluationSetRepository.getActiveById(101L)).thenReturn(set);
        when(evaluationTaskRepository.existsBySetId(101L)).thenReturn(true);

        var result = evaluationSetService.delete(request);

        assertEquals(CodeEnum.BAD_REQUEST.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository, never()).softDelete(anyLong());
        verify(evaluationSetItemRepository, never()).deleteBySetId(anyLong());
    }

    @Test
    public void deleteShouldRejectSetThatIsStillImporting() {
        var request = new EvaluationSetIdRequest();
        request.setSetId(101L);
        var set = sourceSet();
        set.setImportStatus(EvaluationSetStatusEnum.IMPORTING.getCode());
        when(evaluationSetRepository.getActiveById(101L)).thenReturn(set);

        var result = evaluationSetService.delete(request);

        assertEquals(CodeEnum.BAD_REQUEST.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository, never()).softDelete(anyLong());
        verify(evaluationSetItemRepository, never()).deleteBySetId(anyLong());
    }

    @Test
    public void deriveShouldCreateMetadataAndDispatchCandidateWithTruth() {
        var request = deriveRequest(BaselineDerivationTypeEnum.CANDIDATE_WITH_GROUND_TRUTH);
        var task = completedTask();
        var sourceSet = sourceSet();
        when(evaluationTaskRepository.getActiveById(201L)).thenReturn(task);
        when(evaluationSetRepository.getActiveById(101L)).thenReturn(sourceSet);
        when(evaluationTaskSampleRepository.countByTask(201L)).thenReturn(2L);
        doAnswer(invocation -> {
            EvaluationSet entity = invocation.getArgument(0);
            entity.setId(301L);
            return null;
        }).when(evaluationSetRepository).insert(any(EvaluationSet.class));
        doNothing().when(evaluationSetService).dispatchDerivation(
                eq(201L), eq(301L), eq(BaselineDerivationTypeEnum.CANDIDATE_WITH_GROUND_TRUTH));

        var result = evaluationSetService.derive(request);

        var captor = ArgumentCaptor.forClass(EvaluationSet.class);
        verify(evaluationSetRepository).insert(captor.capture());
        verify(evaluationSetService).dispatchDerivation(
                201L, 301L, BaselineDerivationTypeEnum.CANDIDATE_WITH_GROUND_TRUTH);
        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        assertEquals(Long.valueOf(301L), result.getData());
        assertEquals(EvaluationSetSourceTypeEnum.DERIVE.getCode(), captor.getValue().getSourceType());
        assertEquals(Long.valueOf(201L), captor.getValue().getSourceTaskId());
        assertEquals(Long.valueOf(101L), captor.getValue().getSourceSetId());
        assertEquals(EvaluationTypeEnum.EXTRACTION.getCode(), captor.getValue().getEvaluationType());
        assertEquals(BaselineDerivationTypeEnum.CANDIDATE_WITH_GROUND_TRUTH.getCode(),
                captor.getValue().getBaselineDerivationType());
    }

    @Test
    public void deriveShouldRejectTaskWithoutReport() {
        var request = deriveRequest(BaselineDerivationTypeEnum.ORIGINAL_WITH_GROUND_TRUTH);
        var task = completedTask();
        task.setReport(null);
        when(evaluationTaskRepository.getActiveById(201L)).thenReturn(task);

        var result = evaluationSetService.derive(request);

        assertEquals(CodeEnum.EVALUATION_JOB_NOT_READY.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository, never()).insert(any(EvaluationSet.class));
    }

    @Test
    public void deriveShouldRejectMissingCandidateBeforeCreatingSet() {
        var request = deriveRequest(BaselineDerivationTypeEnum.CANDIDATE_ONLY);
        when(evaluationTaskRepository.getActiveById(201L)).thenReturn(completedTask());
        when(evaluationSetRepository.getActiveById(101L)).thenReturn(sourceSet());
        when(evaluationTaskSampleRepository.countByTask(201L)).thenReturn(2L);
        when(evaluationTaskSampleRepository.countMissingCandidate(201L, false)).thenReturn(1L);

        var result = evaluationSetService.derive(request);

        assertEquals(CodeEnum.EVALUATION_SET_CANDIDATE_REQUIRED.getCode().intValue(), result.getBizCode());
        verify(evaluationSetRepository, never()).insert(any(EvaluationSet.class));
    }

    private MockMultipartFile importFile() {
        return new MockMultipartFile(
                "file",
                "samples.xlsx",
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                new byte[]{1});
    }

    private ManualEvaluationSetCreateRequest manualRequest() {
        var request = new ManualEvaluationSetCreateRequest();
        request.setName("manual-set");
        request.setEvaluationType(EvaluationTypeEnum.EXTRACTION);
        request.setFieldCodeList(List.of(101, 202));
        request.setManualIdentifyOwner(List.of(2));
        request.setCreateTimeStart(LocalDateTime.of(2026, 8, 1, 0, 0));
        request.setCreateTimeEnd(LocalDateTime.of(2026, 8, 2, 0, 0));
        request.setSampleCount(100);
        return request;
    }

    private ManualEvaluationSetRetryRequest manualRetryRequest() {
        var request = new ManualEvaluationSetRetryRequest();
        request.setSetId(101L);
        request.setName("manual-set");
        request.setEvaluationType(EvaluationTypeEnum.EXTRACTION);
        request.setFieldCodeList(List.of(101, 202));
        request.setManualIdentifyOwner(List.of(2));
        request.setCreateTimeStart(LocalDateTime.of(2026, 8, 1, 0, 0));
        request.setCreateTimeEnd(LocalDateTime.of(2026, 8, 2, 0, 0));
        request.setSampleCount(100);
        return request;
    }

    private EvaluationSetItemImportRequest itemRequest() {
        var item = new EvaluationSetItemImportRequest();
        item.setImageUrl("https://example.com/sample.jpg");
        item.setBaselineValues(Collections.emptyList());
        return item;
    }

    private EvaluationSetDeriveRequest deriveRequest(BaselineDerivationTypeEnum type) {
        var request = new EvaluationSetDeriveRequest();
        request.setTaskId(201L);
        request.setName(" next-set ");
        request.setBaselineDerivationType(type);
        return request;
    }

    private EvaluationTask completedTask() {
        var task = new EvaluationTask();
        task.setId(201L);
        task.setSetId(101L);
        task.setReport(new EvaluationReport());
        var config = new TaskConfig();
        config.setCandidateModelId(1002L);
        task.setTaskConfig(config);
        return task;
    }

    private EvaluationSet sourceSet() {
        var set = new EvaluationSet();
        set.setId(101L);
        set.setSampleCount(2L);
        set.setEvaluationType(EvaluationTypeEnum.EXTRACTION.getCode());
        return set;
    }
}
