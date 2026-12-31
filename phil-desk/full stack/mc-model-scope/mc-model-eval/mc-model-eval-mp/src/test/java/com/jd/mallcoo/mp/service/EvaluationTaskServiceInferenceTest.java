package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.EvaluationTaskStatusEnum;
import com.jd.mallcoo.mp.contract.request.EvaluationTaskIdRequest;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSet;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.Spy;
import org.mockito.junit.jupiter.MockitoExtension;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.mockito.Mockito.doNothing;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

@ExtendWith(MockitoExtension.class)
public class EvaluationTaskServiceInferenceTest {
    @Mock
    private EvaluationSetRepository setRepository;
    @Mock
    private EvaluationTaskRepository taskRepository;
    @Mock
    private InferenceQueueInitializer queueInitializer;
    @Spy
    @InjectMocks
    private EvaluationTaskService service;

    @Test
    public void startInferenceShouldOccupyAndDispatchInitializationAsynchronously() {
        var task = draftTask(false);
        var set = readySet();
        when(taskRepository.getActiveById(201L)).thenReturn(task);
        when(setRepository.getReadyById(301L)).thenReturn(set);
        when(taskRepository.beginInferenceInitialization(201L, 200_000L)).thenReturn(true);
        doNothing().when(service).dispatchInferenceInitialization(201L, 301L, 200_000L);

        var result = service.startInference(request());

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        assertEquals(201L, result.getData());
        verify(taskRepository).beginInferenceInitialization(201L, 200_000L);
        verify(service).dispatchInferenceInitialization(201L, 301L, 200_000L);
    }

    @Test
    public void repeatedStartShouldReturnWhileInitializationIsAlreadyRunning() {
        when(taskRepository.getActiveById(201L)).thenReturn(draftTask(true));

        var result = service.startInference(request());

        assertEquals(CodeEnum.SUCCESS.getCode().intValue(), result.getBizCode());
        verify(taskRepository, never()).beginInferenceInitialization(201L, 200_000L);
        verify(service, never()).dispatchInferenceInitialization(201L, 301L, 200_000L);
    }

    @Test
    public void initializationShouldActivateCompleteQueueBeforeChangingTaskState() {
        when(queueInitializer.initialize(201L, 301L)).thenReturn(200_000L);
        when(queueInitializer.activate(201L)).thenReturn(200_000L);
        when(taskRepository.completeInferenceInitialization(201L)).thenReturn(true);

        service.initializeInference(201L, 301L, 200_000L);

        verify(queueInitializer).activate(201L);
        verify(taskRepository).completeInferenceInitialization(201L);
    }

    private EvaluationTaskIdRequest request() {
        var request = new EvaluationTaskIdRequest();
        request.setTaskId(201L);
        return request;
    }

    private EvaluationTask draftTask(boolean initializing) {
        var task = new EvaluationTask();
        task.setId(201L);
        task.setSetId(301L);
        task.setStatus(EvaluationTaskStatusEnum.DRAFT.getCode());
        task.setInferenceQueueInitializing(initializing);
        return task;
    }

    private EvaluationSet readySet() {
        var set = new EvaluationSet();
        set.setId(301L);
        set.setSampleCount(200_000L);
        return set;
    }
}
