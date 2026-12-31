package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.document.FaultCategory;
import cn.mallcoo.ai.storage.replay.ActualConclusion;
import cn.mallcoo.ai.storage.replay.ActualToolCall;
import cn.mallcoo.ai.storage.replay.AssertionLevel;
import cn.mallcoo.ai.storage.replay.FixtureExpectation;
import cn.mallcoo.ai.storage.replay.ToolCallArgsExpectation;
import cn.mallcoo.ai.storage.replay.ToolCallExpectation;
import org.junit.jupiter.api.Test;

import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.assertTrue;

class AssertionEngineTest {

    private final AssertionEngine engine = new AssertionEngine();

    @Test
    void toolCall_sourcesContain_passes() {
        FixtureExpectation exp = FixtureExpectation.builder()
                .toolCalls(List.of(ToolCallExpectation.builder()
                        .seq(1)
                        .tool("query_data_sources")
                        .args(ToolCallArgsExpectation.builder()
                                .businessTag("park")
                                .sourcesContain(List.of("biz_log"))
                                .build())
                        .build()))
                .build();
        List<ActualToolCall> actual = List.of(ActualToolCall.builder()
                .seq(1)
                .tool("query_data_sources")
                .args(Map.of("businessTag", "park", "sources", List.of("biz_log", "trace")))
                .build());
        ReplayResult result = engine.evaluate(exp, actual, null);
        assertTrue(result.isPassed());
        assertTrue(result.getAssertions().stream()
                .anyMatch(a -> a.getRule().equals("tool_call_1_sources") && Boolean.TRUE.equals(a.getPassed())));
    }

    @Test
    void faultCategory_softAssertion_failsButNotBlocking() {
        FixtureExpectation exp = FixtureExpectation.builder()
                .faultCategoryIn(List.of(FaultCategory.CONFIG))
                .minConfidence(80)
                .build();
        ActualConclusion conclusion = ActualConclusion.builder()
                .faultCategory(FaultCategory.DATA)
                .confidenceScore(70)
                .conclusionText("数据异常导致")
                .build();
        ReplayResult result = engine.evaluate(exp, List.of(), conclusion);
        assertTrue(result.isPassed());
        assertTrue(result.getAssertions().stream()
                .anyMatch(a -> "fault_category".equals(a.getRule()) && !Boolean.TRUE.equals(a.getPassed())
                        && a.getLevel() == AssertionLevel.SOFT));
    }
}
