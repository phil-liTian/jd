package com.jd.mallcoo.task.service;

import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertNotEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;

public class EvaluationOrderNoGeneratorTest {

    @Test
    public void shouldGenerateEvYearAndFifteenDigits() {
        var orderNo = EvaluationOrderNoGenerator.format(2026, 1L);

        assertTrue(orderNo.matches("ev2026\\d{15}"));
    }

    @Test
    public void differentDistributedSequencesShouldGenerateDifferentNumbers() {
        var first = EvaluationOrderNoGenerator.format(2026, 1L);
        var second = EvaluationOrderNoGenerator.format(2026, 2L);

        assertNotEquals(first, second);
    }

    @Test
    public void shouldRejectSequenceOutsideFifteenDigitRange() {
        assertThrows(IllegalStateException.class,
                () -> EvaluationOrderNoGenerator.format(2026, 1_000_000_000_000_000L));
    }
}
