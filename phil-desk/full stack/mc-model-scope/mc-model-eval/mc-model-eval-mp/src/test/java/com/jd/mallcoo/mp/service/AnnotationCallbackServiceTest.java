package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.AnnotationSampleStatusEnum;
import com.jd.mallcoo.common.enums.AnnotationStatusEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.EvaluationTaskStatusEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.mp.contract.request.FieldValueRequest;
import com.jd.mallcoo.mp.contract.request.GroundTruthCallbackAppendRequest;
import com.jd.mallcoo.mp.contract.request.GroundTruthCallbackBeginRequest;
import com.jd.mallcoo.mp.contract.request.GroundTruthCallbackCompleteRequest;
import com.jd.mallcoo.mp.contract.request.GroundTruthCallbackItemRequest;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.evaluation.ExtractionEvaluationStrategy;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskSampleRepository;
import com.jd.mallcoo.pojo.mongo.eval.AnnotationInfo;
import com.jd.mallcoo.pojo.mongo.eval.AnnotationLabel;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import com.jd.mallcoo.pojo.mongo.eval.TaskConfig;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.anyList;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

@ExtendWith(MockitoExtension.class)
public class AnnotationCallbackServiceTest {
    @Mock
    private EvaluationTaskRepository taskRepository;
    @Mock
    private EvaluationTaskSampleRepository taskSampleRepository;
    @Mock
    private EvaluationSetItemRepository setItemRepository;
    @Mock
    private EvaluationStrategyRegistry strategyRegistry;
    @InjectMocks
    private AnnotationCallbackService service;

    @Test
    public void beginShouldEnterReceivingStateWithoutCreatingCallbackJob() {
        when(taskRepository.getActiveById(201L)).thenReturn(labelingTask());
        when(taskRepository.beginAnnotationCallback(201L, "callback-request", 2L)).thenReturn(true);

        var result = service.begin(beginRequest());

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        assertEquals(201L, result.getData());
        verify(taskRepository).beginAnnotationCallback(201L, "callback-request", 2L);
    }

    @Test
    public void appendShouldDirectlyFreezeFormalTaskSamples() {
        when(taskRepository.getActiveById(201L)).thenReturn(receivingTask());
        when(strategyRegistry.get(EvaluationTypeEnum.EXTRACTION))
                .thenReturn(new ExtractionEvaluationStrategy());
        when(taskSampleRepository.getBySetItemIds(eq(201L), anyList()))
                .thenReturn(List.of(dispatchedSample(11L), dispatchedSample(12L)));
        when(setItemRepository.getByIds(List.of(11L))).thenReturn(List.of(baselineItem()));
        when(taskSampleRepository.freezeBatch(eq(201L), anyList())).thenReturn(2L);

        var result = service.append(appendRequest());

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        var captor = ArgumentCaptor.forClass(List.class);
        verify(taskSampleRepository).freezeBatch(eq(201L), captor.capture());
        assertEquals(2, captor.getValue().size());

        @SuppressWarnings("unchecked")
        var frozen = (List<EvaluationTaskSample>) (List<?>) captor.getValue();
        var valid = frozen.stream()
                .filter(sample -> sample.getSetItemId().equals(11L)).findFirst().orElseThrow();
        assertEquals(AnnotationSampleStatusEnum.VALID.getCode(), valid.getAnnotationStatus());
        assertEquals("callback-11", valid.getAnnotationCallbackId());
        assertEquals("测试商场", valid.getGroundTruthValues().get(0).getValue());
        assertTrue(valid.getLabelDiff().getBaselineChangedCodes().isEmpty());
        assertNull(valid.getLabelDiff().getCandidateChangedCodes());

        var invalid = frozen.stream()
                .filter(sample -> sample.getSetItemId().equals(12L)).findFirst().orElseThrow();
        assertEquals(AnnotationSampleStatusEnum.INVALID.getCode(), invalid.getAnnotationStatus());
        assertEquals(1, invalid.getAnnotationLabel().getCode());
        assertNull(invalid.getGroundTruthValues());
    }

    @Test
    public void appendShouldTreatSameFrozenBatchAsIdempotent() {
        when(taskRepository.getActiveById(201L)).thenReturn(receivingTask());
        when(strategyRegistry.get(EvaluationTypeEnum.EXTRACTION))
                .thenReturn(new ExtractionEvaluationStrategy());
        when(taskSampleRepository.getBySetItemIds(eq(201L), anyList()))
                .thenReturn(List.of(validSample(), invalidSample()));

        var result = service.append(appendRequest());

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        verify(taskSampleRepository, never()).freezeBatch(eq(201L), anyList());
    }

    @Test
    public void completeShouldSynchronouslyConfirmFinalSampleState() {
        when(taskRepository.getActiveById(201L)).thenReturn(receivingTask());
        when(taskSampleRepository.countValid(201L)).thenReturn(1L);
        when(taskSampleRepository.countInvalid(201L)).thenReturn(1L);
        when(taskRepository.finishAnnotationCallback(201L, "callback-request", 1L, 1L))
                .thenReturn(true);

        var result = service.complete(completeRequest());

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        assertEquals(201L, result.getData());
        verify(taskRepository).finishAnnotationCallback(201L, "callback-request", 1L, 1L);
    }

    @Test
    public void completeShouldRejectIncompleteFrozenSamples() {
        when(taskRepository.getActiveById(201L)).thenReturn(receivingTask());
        when(taskSampleRepository.countValid(201L)).thenReturn(1L);
        when(taskSampleRepository.countInvalid(201L)).thenReturn(0L);

        var result = service.complete(completeRequest());

        assertEquals(CodeEnum.BAD_REQUEST.getCode().intValue(), result.getBizCode());
        verify(taskRepository, never())
                .finishAnnotationCallback(eq(201L), eq("callback-request"), eq(1L), eq(0L));
    }

    private GroundTruthCallbackBeginRequest beginRequest() {
        var request = new GroundTruthCallbackBeginRequest();
        request.setTaskId(201L);
        request.setCallbackRequestId("callback-request");
        request.setTotalCount(2L);
        return request;
    }

    private GroundTruthCallbackAppendRequest appendRequest() {
        var request = new GroundTruthCallbackAppendRequest();
        request.setTaskId(201L);
        request.setCallbackRequestId("callback-request");
        request.setItems(List.of(normalItem(), invalidItem()));
        return request;
    }

    private GroundTruthCallbackCompleteRequest completeRequest() {
        var request = new GroundTruthCallbackCompleteRequest();
        request.setTaskId(201L);
        request.setCallbackRequestId("callback-request");
        return request;
    }

    private GroundTruthCallbackItemRequest normalItem() {
        var item = new GroundTruthCallbackItemRequest();
        item.setSetItemId(11L);
        item.setCallbackId("callback-11");
        var field = new FieldValueRequest();
        field.setCode(101);
        field.setValue("测试商场");
        item.setGroundTruthValues(List.of(field));
        return item;
    }

    private GroundTruthCallbackItemRequest invalidItem() {
        var item = new GroundTruthCallbackItemRequest();
        item.setSetItemId(12L);
        item.setCallbackId("callback-12");
        item.setLabelCode(1);
        item.setLabelName("模糊");
        return item;
    }

    private EvaluationTaskSample dispatchedSample(Long setItemId) {
        var sample = new EvaluationTaskSample();
        sample.setTaskId(201L);
        sample.setSetItemId(setItemId);
        sample.setAnnotationStatus(AnnotationSampleStatusEnum.DISPATCHED.getCode());
        return sample;
    }

    private EvaluationTaskSample validSample() {
        var sample = dispatchedSample(11L);
        sample.setAnnotationStatus(AnnotationSampleStatusEnum.VALID.getCode());
        sample.setAnnotationCallbackId("callback-11");
        sample.setGroundTruthValues(List.of(fieldValue("测试商场")));
        return sample;
    }

    private EvaluationTaskSample invalidSample() {
        var sample = dispatchedSample(12L);
        sample.setAnnotationStatus(AnnotationSampleStatusEnum.INVALID.getCode());
        sample.setAnnotationCallbackId("callback-12");
        var label = new AnnotationLabel();
        label.setCode(1);
        label.setName("模糊");
        sample.setAnnotationLabel(label);
        return sample;
    }

    private EvaluationSetItem baselineItem() {
        var item = new EvaluationSetItem();
        item.setId(11L);
        item.setBaselineValues(List.of(fieldValue("测试商场")));
        return item;
    }

    private FieldValue fieldValue(String value) {
        var field = new FieldValue();
        field.setCode(101);
        field.setValue(value);
        return field;
    }

    private EvaluationTask labelingTask() {
        var task = baseTask();
        task.getAnnotation().setStatus(AnnotationStatusEnum.DISPATCHED.getCode());
        return task;
    }

    private EvaluationTask receivingTask() {
        var task = baseTask();
        task.getAnnotation().setStatus(AnnotationStatusEnum.CALLBACK_RECEIVING.getCode());
        task.getAnnotation().setCallbackRequestId("callback-request");
        return task;
    }

    private EvaluationTask baseTask() {
        var task = new EvaluationTask();
        task.setId(201L);
        task.setStatus(EvaluationTaskStatusEnum.LABELING.getCode());
        task.setFieldCodeList(List.of(101));
        var config = new TaskConfig();
        config.setEvaluationType(EvaluationTypeEnum.EXTRACTION.getCode());
        task.setTaskConfig(config);
        var annotation = new AnnotationInfo();
        annotation.setSampleCount(2L);
        task.setAnnotation(annotation);
        return task;
    }
}
