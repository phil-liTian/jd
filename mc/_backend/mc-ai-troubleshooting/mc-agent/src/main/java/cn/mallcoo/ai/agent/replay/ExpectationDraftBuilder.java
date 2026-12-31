package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.document.FaultCategory;
import cn.mallcoo.ai.storage.replay.FixtureExpectation;
import cn.mallcoo.ai.storage.replay.GoldenConclusion;
import cn.mallcoo.ai.storage.replay.ToolAuditSnapshot;
import cn.mallcoo.ai.storage.replay.ToolCallArgsExpectation;
import cn.mallcoo.ai.storage.replay.ToolCallExpectation;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;

@Component
public class ExpectationDraftBuilder {

    public FixtureExpectation fromGolden(GoldenConclusion golden, List<ToolAuditSnapshot> audits) {
        List<ToolCallExpectation> toolCalls = new ArrayList<>();
        int seq = 1;
        if (audits != null) {
            for (ToolAuditSnapshot audit : audits) {
                String source = audit.getPluginCode() != null && !audit.getPluginCode().isBlank()
                        ? "plugin:" + audit.getPluginCode()
                        : audit.getToolType();
                toolCalls.add(ToolCallExpectation.builder()
                        .seq(seq++)
                        .tool("query_data_sources")
                        .optional(false)
                        .args(ToolCallArgsExpectation.builder()
                                .businessTag(audit.getBusinessTag())
                                .sourcesContain(List.of(source))
                                .build())
                        .build());
            }
        }
        List<FaultCategory> categories = new ArrayList<>();
        if (golden != null && golden.getFaultCategory() != null
                && golden.getFaultCategory() != FaultCategory.UNKNOWN) {
            categories.add(golden.getFaultCategory());
        }
        return FixtureExpectation.builder()
                .toolCalls(toolCalls)
                .maxAskUserCalls(1)
                .forbidDisabledSource(true)
                .faultCategoryIn(categories)
                .minConfidence(golden != null ? golden.getConfidenceScore() : null)
                .build();
    }
}
