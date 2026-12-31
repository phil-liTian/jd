package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.agent.tools.ParallelQueryDispatcher;
import cn.mallcoo.ai.storage.document.ReplayFixture;
import cn.mallcoo.ai.storage.replay.ActualConclusion;
import cn.mallcoo.ai.storage.replay.GoldenConclusion;
import cn.mallcoo.ai.storage.replay.ToolAuditSnapshot;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Component;

import java.util.List;

/** SEMI 回放：固定工具轨迹 + Mock HTTP，不调用 LLM */
@Slf4j
@Component
@RequiredArgsConstructor
public class ReplaySemiExecutor {

    private static final String REPLAY_OPERATOR = "replay";

    private final ParallelQueryDispatcher dispatcher;
    private final AssertionEngine assertionEngine;
    private final ObjectMapper objectMapper;

    public ReplayResult execute(ReplayFixture fixture) {
        long start = System.currentTimeMillis();
        String fixtureId = fixture.getId();
        String replayId = "replay-" + fixtureId;
        ReplayContextHolder.set(ReplayContext.builder()
                .fixtureId(fixtureId)
                .toolAudits(fixture.getToolAudits())
                .auditIndex(0)
                .skipAuditWrite(true)
                .build());
        try {
            List<ToolAuditSnapshot> audits = fixture.getToolAudits() != null
                    ? fixture.getToolAudits() : List.of();
            dispatcher.dispatch(
                    ReplaySpecBuilder.buildSpecs(audits, objectMapper),
                    replayId, REPLAY_OPERATOR, replayId,
                    null, fixture.getMallId(),
                    REPLAY_OPERATOR, REPLAY_OPERATOR, null);
            ReplayResult result = assertionEngine.evaluate(
                    fixture.getExpectation(),
                    ReplaySpecBuilder.buildActualCalls(audits),
                    toActualConclusion(fixture.getGolden()));
            result.setDurationMs(System.currentTimeMillis() - start);
            return result;
        } catch (Exception e) {
            log.error("SEMI 回放失败 fixtureId={}: {}", fixtureId, e.getMessage(), e);
            return ReplayResult.builder()
                    .passed(false)
                    .errorMessage(e.getMessage())
                    .durationMs(System.currentTimeMillis() - start)
                    .build();
        } finally {
            ReplayContextHolder.clear();
        }
    }

    private ActualConclusion toActualConclusion(GoldenConclusion golden) {
        if (golden == null) {
            return null;
        }
        return ActualConclusion.builder()
                .faultCategory(golden.getFaultCategory())
                .confidenceScore(golden.getConfidenceScore())
                .conclusionText(golden.getConclusionText())
                .build();
    }
}
