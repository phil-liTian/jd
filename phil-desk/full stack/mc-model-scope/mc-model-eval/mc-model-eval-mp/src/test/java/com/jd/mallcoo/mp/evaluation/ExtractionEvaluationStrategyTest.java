package com.jd.mallcoo.mp.evaluation;

import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import org.junit.jupiter.api.Test;

import java.util.Arrays;
import java.util.Collections;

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
        response.setSuccessful(true);
        response.setValues(null);

        var candidate = strategy.normalizeCandidate(response);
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

    @Test
    public void metricsShouldCollectBaselineAndCandidateFieldBadcases() {
        var normal = new MetricSample();
        normal.setBaseline(Arrays.asList(value(101, "old mall"), value(102, "same shop")));
        var normalCandidate = new CandidateResult();
        normalCandidate.setValues(Arrays.asList(value(101, "right mall"), value(102, "wrong shop")));
        normal.setCandidate(normalCandidate);
        normal.setGroundTruth(Arrays.asList(value(101, "right mall"), value(102, "same shop")));

        var degraded = new MetricSample();
        degraded.setBaseline(Arrays.asList(value(101, "right mall"), value(102, "same shop")));
        degraded.setCandidate(CandidateResult.degraded());
        degraded.setGroundTruth(Arrays.asList(value(101, "right mall"), value(102, "same shop")));

        var context = new MetricsContext();
        context.setSamples(Arrays.asList(normal, degraded));

        var metrics = strategy.calculateMetrics(context);

        assertEquals(Long.valueOf(2L), metrics.getLabeledCount());
        assertEquals(Long.valueOf(1L), metrics.getBaselineExactMatchCount());
        assertEquals(Long.valueOf(0L), metrics.getCandidateExactMatchCount());
        assertEquals(Long.valueOf(1L), metrics.getBaselineFieldErrorCounts().get(101));
        assertEquals(Long.valueOf(1L), metrics.getCandidateFieldErrorCounts().get(101));
        assertEquals(Long.valueOf(2L), metrics.getCandidateFieldErrorCounts().get(102));
    }

    private FieldValue value(int code, String value) {
        var fieldValue = new FieldValue();
        fieldValue.setCode(code);
        fieldValue.setValue(value);
        return fieldValue;
    }
}
