package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.common.enums.ReportTypeEnum;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
import com.jd.mallcoo.mp.evaluation.ExtractionEvaluationStrategy;
import com.jd.mallcoo.mp.repository.EvaluationSetItemRepository;
import com.jd.mallcoo.mp.repository.EvaluationSetRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskRepository;
import com.jd.mallcoo.mp.repository.EvaluationTaskSampleRepository;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationReport;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSet;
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

import java.util.Collections;
import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.ArgumentMatchers.isNull;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

@ExtendWith(MockitoExtension.class)
public class EvaluationStageWorkerTest {
    @Mock
    private EvaluationTaskRepository taskRepository;
    @Mock
    private EvaluationTaskSampleRepository taskSampleRepository;
    @Mock
    private EvaluationSetItemRepository setItemRepository;
    @Mock
    private EvaluationSetRepository setRepository;
    @Mock
    private EvaluationStrategyRegistry strategyRegistry;
    @InjectMocks
    private EvaluationStageWorker worker;

    @Test
    public void reportShouldIgnoreFieldsOutsideEvaluationScope() {
        var task = task(100L, 200L, Collections.singletonList(101));
        var sample = sample(300L, task.getId(), 400L,
                List.of(value(101, "same"), value(102, "candidate-extra")),
                List.of(value(101, "same"), value(102, "truth-extra")));
        var setItem = setItem(sample.getSetItemId(),
                List.of(value(101, "same"), value(102, "baseline-extra")));
        var set = new EvaluationSet();
        set.setId(task.getSetId());

        when(taskRepository.getActiveById(task.getId())).thenReturn(task);
        when(strategyRegistry.get(EvaluationTypeEnum.EXTRACTION))
                .thenReturn(new ExtractionEvaluationStrategy());
        when(taskSampleRepository.getBatch(eq(task.getId()), isNull(), eq(500),
                eq(false), eq(false))).thenReturn(Collections.singletonList(sample));
        when(taskSampleRepository.getBatch(task.getId(), sample.getId(), 500,
                false, false)).thenReturn(Collections.emptyList());
        when(setItemRepository.getByIds(Collections.singletonList(sample.getSetItemId())))
                .thenReturn(Collections.singletonList(setItem));
        when(setRepository.getActiveById(task.getSetId())).thenReturn(set);
        when(taskRepository.completeReport(eq(task.getId()), any(EvaluationReport.class)))
                .thenReturn(true);

        worker.generateReport(task.getId(), ReportTypeEnum.WITH_GROUND_TRUTH);

        var reportCaptor = ArgumentCaptor.forClass(EvaluationReport.class);
        verify(taskRepository).completeReport(eq(task.getId()), reportCaptor.capture());
        var metrics = reportCaptor.getValue().getMetrics();
        assertEquals(Long.valueOf(0L), metrics.getModelDiffCount());
        assertEquals(Long.valueOf(1L), metrics.getBaselineExactMatchCount());
        assertEquals(Long.valueOf(1L), metrics.getCandidateExactMatchCount());
        assertTrue(metrics.getChangedCodeCounts().isEmpty());
        assertTrue(metrics.getBaselineFieldErrorCounts().isEmpty());
        assertTrue(metrics.getCandidateFieldErrorCounts().isEmpty());
        assertEquals(Collections.singleton(101), metrics.getGlobalAccuracy()
                .getBaseline().getFieldMetrics().keySet());
        assertEquals(Collections.singleton(101), metrics.getGlobalAccuracy()
                .getCandidate().getFieldMetrics().keySet());
    }

    private EvaluationTask task(Long id, Long setId, List<Integer> fieldCodes) {
        var config = new TaskConfig();
        config.setEvaluationType(EvaluationTypeEnum.EXTRACTION.getCode());
        config.setCandidateModelId(600L);
        var task = new EvaluationTask();
        task.setId(id);
        task.setSetId(setId);
        task.setFieldCodeList(fieldCodes);
        task.setTaskConfig(config);
        return task;
    }

    private EvaluationTaskSample sample(Long id, Long taskId, Long setItemId,
                                        List<FieldValue> candidate,
                                        List<FieldValue> groundTruth) {
        var sample = new EvaluationTaskSample();
        sample.setId(id);
        sample.setTaskId(taskId);
        sample.setSetItemId(setItemId);
        sample.setCandidateValues(candidate);
        sample.setGroundTruthValues(groundTruth);
        return sample;
    }

    private EvaluationSetItem setItem(Long id, List<FieldValue> baseline) {
        var item = new EvaluationSetItem();
        item.setId(id);
        item.setBaselineValues(baseline);
        return item;
    }

    private FieldValue value(int code, String value) {
        var fieldValue = new FieldValue();
        fieldValue.setCode(code);
        fieldValue.setValue(value);
        return fieldValue;
    }
}
