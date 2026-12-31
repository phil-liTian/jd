package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.BaselineDerivationTypeEnum;
import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategy;
import com.jd.mallcoo.mp.evaluation.EvaluationStrategyRegistry;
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
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.mockito.ArgumentMatchers.anyList;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

@ExtendWith(MockitoExtension.class)
public class EvaluationSetDerivationWorkerTest {
    @Mock
    private EvaluationTaskRepository taskRepository;
    @Mock
    private EvaluationTaskSampleRepository taskSampleRepository;
    @Mock
    private EvaluationSetRepository setRepository;
    @Mock
    private EvaluationSetItemRepository setItemRepository;
    @Mock
    private EvaluationStrategyRegistry strategyRegistry;
    @Mock
    private EvaluationStrategy strategy;
    @InjectMocks
    private EvaluationSetDerivationWorker worker;

    @Test
    public void originalWithTruthShouldOverrideOnlyLabeledSample() {
        var samples = List.of(sample(11L, values(20, "truth")), sample(12L, null));
        prepare(samples, List.of(item(11L, 10, "old-a"), item(12L, 10, "old-b")));

        worker.execute(201L, 301L, BaselineDerivationTypeEnum.ORIGINAL_WITH_GROUND_TRUTH);

        var inserted = captureInserted();
        assertValue(inserted.get(0), 20, "truth");
        assertValue(inserted.get(1), 10, "old-b");
    }

    @Test
    public void candidateWithTruthShouldUseTruthThenCandidate() {
        var first = sample(11L, values(20, "truth"));
        first.setCandidateValues(values(30, "candidate-a"));
        var second = sample(12L, null);
        second.setCandidateValues(values(30, "candidate-b"));
        prepare(List.of(first, second), List.of(item(11L, 10, "old-a"), item(12L, 10, "old-b")));

        worker.execute(201L, 301L, BaselineDerivationTypeEnum.CANDIDATE_WITH_GROUND_TRUTH);

        var inserted = captureInserted();
        assertValue(inserted.get(0), 20, "truth");
        assertValue(inserted.get(1), 30, "candidate-b");
    }

    @Test
    public void candidateOnlyShouldRejectDegradedSample() {
        var degraded = sample(11L, values(20, "truth"));
        prepare(Collections.singletonList(degraded), Collections.singletonList(item(11L, 10, "old")));

        assertThrows(IllegalStateException.class,
                () -> worker.execute(201L, 301L, BaselineDerivationTypeEnum.CANDIDATE_ONLY));
    }

    private void prepare(List<EvaluationTaskSample> samples, List<EvaluationSetItem> items) {
        when(taskRepository.getActiveById(201L)).thenReturn(task());
        when(setRepository.getActiveById(301L)).thenReturn(targetSet(samples.size()));
        when(strategyRegistry.get(EvaluationTypeEnum.EXTRACTION)).thenReturn(strategy);
        when(taskSampleRepository.getBatch(201L, null, 500, false, true)).thenReturn(samples);
        org.mockito.Mockito.lenient().when(taskSampleRepository.getBatch(201L,
                samples.get(samples.size() - 1).getId(), 500, false, true))
                .thenReturn(Collections.emptyList());
        when(setItemRepository.getByIds(anyList())).thenReturn(items);
    }

    @SuppressWarnings("unchecked")
    private List<EvaluationSetItem> captureInserted() {
        var captor = ArgumentCaptor.forClass(List.class);
        verify(setItemRepository).insertBatch(captor.capture());
        return captor.getValue();
    }

    private EvaluationTask task() {
        var task = new EvaluationTask();
        task.setId(201L);
        task.setReport(new EvaluationReport());
        var config = new TaskConfig();
        config.setEvaluationType(EvaluationTypeEnum.EXTRACTION.getCode());
        task.setTaskConfig(config);
        return task;
    }

    private EvaluationSet targetSet(int sampleCount) {
        var set = new EvaluationSet();
        set.setId(301L);
        set.setSourceTaskId(201L);
        set.setSampleCount((long) sampleCount);
        return set;
    }

    private EvaluationTaskSample sample(long itemId, List<FieldValue> truth) {
        var sample = new EvaluationTaskSample();
        sample.setId(itemId + 1000L);
        sample.setSetItemId(itemId);
        sample.setGroundTruthValues(truth);
        return sample;
    }

    private EvaluationSetItem item(long itemId, int code, String value) {
        var item = new EvaluationSetItem();
        item.setId(itemId);
        item.setImageUrl("https://example.com/" + itemId + ".jpg");
        item.setBaselineValues(values(code, value));
        return item;
    }

    private List<FieldValue> values(int code, String value) {
        var fieldValue = new FieldValue();
        fieldValue.setCode(code);
        fieldValue.setValue(value);
        return Collections.singletonList(fieldValue);
    }

    private void assertValue(EvaluationSetItem item, int code, String value) {
        assertEquals(Integer.valueOf(code), item.getBaselineValues().get(0).getCode());
        assertEquals(value, item.getBaselineValues().get(0).getValue());
    }
}
