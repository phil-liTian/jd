package cn.mallcoo.ai.agent.hook;

import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertTrue;

class PromptSuffixBudgetTest {

    @Test
    void overBudgetWhenMergedExceedsLimit() {
        String overBudget = "x".repeat(PromptMiddleware.SUFFIX_WARN_CHARS + 1);
        assertTrue(PromptMiddleware.isSuffixOverBudget(overBudget));
    }

    @Test
    void withinBudgetWhenAtLimit() {
        String atLimit = "x".repeat(PromptMiddleware.SUFFIX_WARN_CHARS);
        assertFalse(PromptMiddleware.isSuffixOverBudget(atLimit));
    }
}
