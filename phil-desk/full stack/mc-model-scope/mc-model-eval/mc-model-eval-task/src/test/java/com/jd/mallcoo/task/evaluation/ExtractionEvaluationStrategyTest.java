package com.jd.mallcoo.task.evaluation;

import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import org.junit.jupiter.api.Test;

import java.util.Arrays;
import java.util.Collections;
import java.util.Map;
import java.util.Set;
import java.util.stream.Collectors;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;

/** EXTRACTION 策略独立行为测试。 */
public class ExtractionEvaluationStrategyTest {
    private final ExtractionEvaluationStrategy strategy = new ExtractionEvaluationStrategy();

    @Test
    public void modelDiffShouldCompareMissingAndChangedFields() {
        var candidate = new CandidateResult();
        candidate.setValues(Arrays.asList(value(101, "invoice"), value(103, "new")));

        var diff = strategy.calculateModelDiff(
                Arrays.asList(value(101, "invoice"), value(102, "old")), candidate);

        assertTrue(diff.getComparable());
        assertTrue(diff.getHasDiff());
        assertEquals(Arrays.asList(102, 103), diff.getChangedCodes());
    }

    @Test
    public void degradedCandidateShouldNotBeComparable() {
        var diff = strategy.calculateModelDiff(Collections.emptyList(), CandidateResult.degraded());

        assertFalse(diff.getComparable());
        assertNull(diff.getHasDiff());
        assertEquals(Collections.emptyList(), diff.getChangedCodes());
    }

    @Test
    public void successfulEmptyCandidateShouldRemainComparable() {
        var response = new InferenceResponse();
        response.setStatus(1);
        response.setFields(Collections.emptyMap());

        var candidate = strategy.normalizeCandidate(response, Collections.singletonList(101));
        var diff = strategy.calculateModelDiff(Collections.emptyList(), candidate);

        assertEquals(Collections.emptyList(), candidate.getValues());
        assertTrue(diff.getComparable());
        assertFalse(diff.getHasDiff());
    }

    @Test
    public void emptyStringAndMissingFieldShouldBeEquivalent() {
        var candidate = new CandidateResult();
        candidate.setValues(Collections.singletonList(value(101, "")));

        var diff = strategy.calculateModelDiff(Collections.emptyList(), candidate);

        assertTrue(diff.getComparable());
        assertFalse(diff.getHasDiff());
        assertEquals(Collections.emptyList(), diff.getChangedCodes());
    }

    @Test
    public void emptyGroundTruthShouldTreatEmptyAndMissingPredictionsAsCorrect() {
        var candidate = new CandidateResult();
        candidate.setValues(Collections.emptyList());

        var diff = strategy.calculateLabelDiff(
                Collections.emptyList(), candidate, Collections.singletonList(value(101, "")));

        assertEquals(Collections.emptyList(), diff.getBaselineChangedCodes());
        assertEquals(Collections.emptyList(), diff.getCandidateChangedCodes());
    }

    @Test
    public void engineReceiptFieldsShouldBeMappedToEvaluationFields() {
        var field = new InferenceFieldResult();
        field.setStatus(1);
        field.setValue("泡泡玛特");
        var response = new InferenceResponse();
        response.setStatus(1);
        response.setFields(Map.of("shop", field));

        var candidate = strategy.normalizeCandidate(response, Collections.singletonList(101));

        assertEquals(101, candidate.getValues().get(0).getCode());
        assertEquals("泡泡玛特", candidate.getValues().get(0).getValue());
    }

    @Test
    public void engineReceiptFieldsShouldUseEnumNamesAndIgnorePhaseTwoFields() {
        var field = new InferenceFieldResult();
        field.setStatus(1);
        field.setValue("value");
        var response = new InferenceResponse();
        response.setStatus(1);
        response.setFields(Map.of(
                "tradeAmount", field,
                "printTimeOnly", field,
                "tamperTp", field));

        var candidate = strategy.normalizeCandidate(response, Arrays.asList(202, 207));
        var codes = candidate.getValues().stream()
                .map(FieldValue::getCode)
                .collect(Collectors.toSet());

        assertEquals(Set.of(202, 207), codes);
    }

    @Test
    public void normalizeCandidateShouldIgnoreFieldsOutsideEvaluationScope() {
        var selectedField = new InferenceFieldResult();
        selectedField.setStatus(1);
        selectedField.setValue("泡泡玛特");
        var extraField = new InferenceFieldResult();
        extraField.setStatus(1);
        extraField.setValue("ORDER-001");
        var response = new InferenceResponse();
        response.setStatus(1);
        response.setFields(Map.of("shop", selectedField, "orderNbr", extraField));

        var candidate = strategy.normalizeCandidate(response, Collections.singletonList(101));

        assertEquals(1, candidate.getValues().size());
        assertEquals(101, candidate.getValues().get(0).getCode());
        assertEquals("泡泡玛特", candidate.getValues().get(0).getValue());
    }

    @Test
    public void duplicateCodesShouldBeRejected() {
        assertThrows(IllegalArgumentException.class,
                () -> strategy.validateGroundTruth(Arrays.asList(value(101, "a"), value(101, "b"))));
    }

    @Test
    public void metricsShouldExcludeDegradedCandidateFromComparableDenominator() {
        var normal = new MetricSample();
        normal.setBaseline(Collections.singletonList(value(101, "a")));
        var normalCandidate = new CandidateResult();
        normalCandidate.setValues(Collections.singletonList(value(101, "b")));
        normal.setCandidate(normalCandidate);
        var degraded = new MetricSample();
        degraded.setBaseline(Collections.singletonList(value(101, "a")));
        degraded.setCandidate(CandidateResult.degraded());
        var context = new MetricsContext();
        context.setSamples(Arrays.asList(normal, degraded));

        var metrics = strategy.calculateMetrics(context);

        assertEquals(Long.valueOf(2L), metrics.getTotalCount());
        assertEquals(Long.valueOf(1L), metrics.getComparableCount());
        assertEquals(Long.valueOf(1L), metrics.getDegradedCount());
        assertEquals(Long.valueOf(1L), metrics.getModelDiffCount());
    }

    private FieldValue value(int code, String value) {
        var fieldValue = new FieldValue();
        fieldValue.setCode(code);
        fieldValue.setValue(value);
        return fieldValue;
    }
}
