package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.AnnotationSampleStatusEnum;
import com.jd.mallcoo.common.enums.AnnotationStatusEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.mp.contract.request.AnnotationCreateRequest;
import com.jd.mallcoo.mp.integration.AnnotationGateway;
import com.jd.mallcoo.mp.repository.EvaluationTaskRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskSampleRepository;
import com.jd.mallcoo.pojo.mongo.eval.AnnotationInfo;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

@ExtendWith(MockitoExtension.class)
public class EvaluationTaskServiceAnnotationRetryTest {
    @Mock
    private EvaluationTaskRepository taskRepository;
    @Mock
    private EvaluationTaskSampleRepository sampleRepository;
    @Mock
    private AnnotationGateway annotationGateway;
    @InjectMocks
    private EvaluationTaskService service;

    @Test
    public void failedCreateShouldReuseDispatchedSamplesAndFixedExternalRequest() {
        var task = task(AnnotationStatusEnum.FAILED);
        var samples = List.of(sample(11L), sample(12L));
        when(taskRepository.getActiveById(201L)).thenReturn(task);
        when(taskRepository.retryAnnotation(201L, 2L)).thenReturn(true);
        when(sampleRepository.getDispatchedForAnnotation(201L)).thenReturn(samples);
        when(annotationGateway.createTask(eq(task), eq(samples))).thenReturn(901L);
        when(taskRepository.completeAnnotation(201L, 901L)).thenReturn(true);

        var result = service.createAnnotation(request());

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        assertEquals(901L, result.getData());
        verify(sampleRepository, never()).getRandomForAnnotation(201L, 2);
        verify(sampleRepository, never()).markDispatched(eq(201L), eq(List.of(11L, 12L)));
    }

    @Test
    public void creatingTaskShouldResumeWithoutChangingTaskState() {
        var task = task(AnnotationStatusEnum.CREATING);
        var samples = List.of(sample(11L), sample(12L));
        when(taskRepository.getActiveById(201L)).thenReturn(task);
        when(sampleRepository.getDispatchedForAnnotation(201L)).thenReturn(samples);
        when(annotationGateway.createTask(task, samples)).thenReturn(901L);
        when(taskRepository.completeAnnotation(201L, 901L)).thenReturn(true);

        var result = service.createAnnotation(request());

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        verify(taskRepository, never()).retryAnnotation(201L, 2L);
        verify(taskRepository, never()).beginAnnotation(201L, 2L);
    }

    @Test
    public void creatingTaskShouldFillPartiallyFrozenSampleRange() {
        var task = task(AnnotationStatusEnum.CREATING);
        var first = sample(11L);
        var second = sample(12L);
        when(taskRepository.getActiveById(201L)).thenReturn(task);
        when(sampleRepository.getDispatchedForAnnotation(201L))
                .thenReturn(List.of(first), List.of(first, second));
        when(sampleRepository.getRandomForAnnotation(201L, 1)).thenReturn(List.of(second));
        when(annotationGateway.createTask(task, List.of(first, second))).thenReturn(901L);
        when(taskRepository.completeAnnotation(201L, 901L)).thenReturn(true);

        var result = service.createAnnotation(request());

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        verify(sampleRepository).markDispatched(201L, List.of(12L));
    }

    private AnnotationCreateRequest request() {
        var request = new AnnotationCreateRequest();
        request.setTaskId(201L);
        request.setSampleCount(2);
        return request;
    }

    private EvaluationTask task(AnnotationStatusEnum status) {
        var task = new EvaluationTask();
        task.setId(201L);
        var annotation = new AnnotationInfo();
        annotation.setStatus(status.getCode());
        annotation.setSampleCount(2L);
        task.setAnnotation(annotation);
        return task;
    }

    private EvaluationTaskSample sample(Long setItemId) {
        var sample = new EvaluationTaskSample();
        sample.setTaskId(201L);
        sample.setSetItemId(setItemId);
        sample.setAnnotationStatus(AnnotationSampleStatusEnum.DISPATCHED.getCode());
        return sample;
    }
}
