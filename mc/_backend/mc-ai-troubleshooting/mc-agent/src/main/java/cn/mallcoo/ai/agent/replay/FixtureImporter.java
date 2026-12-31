package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.document.BizOperationRecord;
import cn.mallcoo.ai.storage.document.ChatMessage;
import cn.mallcoo.ai.storage.document.QueryAudit;
import cn.mallcoo.ai.storage.document.ReplayFixture;
import cn.mallcoo.ai.storage.repository.BizOperationRecordRepository;
import cn.mallcoo.ai.storage.repository.ChatMessageRepository;
import cn.mallcoo.ai.storage.repository.QueryAuditRepository;
import cn.mallcoo.ai.storage.repository.ReplayFixtureRepository;
import cn.mallcoo.ai.storage.replay.ConversationTurnSnapshot;
import cn.mallcoo.ai.storage.replay.EnvironmentSnapshot;
import cn.mallcoo.ai.storage.replay.FixtureExpectation;
import cn.mallcoo.ai.storage.replay.FixtureSource;
import cn.mallcoo.ai.storage.replay.FixtureStatus;
import cn.mallcoo.ai.storage.replay.GoldenConclusion;
import cn.mallcoo.ai.storage.replay.ToolAuditSnapshot;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Component;

import java.time.Instant;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Map;

@Component
@RequiredArgsConstructor
public class FixtureImporter {

    private static final String TOOL_TYPE_PLUGIN = "plugin";

    private final BizOperationRecordRepository operationRecordRepository;
    private final QueryAuditRepository queryAuditRepository;
    private final ChatMessageRepository chatMessageRepository;
    private final ReplayFixtureRepository replayFixtureRepository;
    private final EnvironmentSnapshotBuilder environmentSnapshotBuilder;
    private final ExpectationDraftBuilder expectationDraftBuilder;

    public FixtureImportResult importFromSession(FixtureImportRequest req, String operatorId, String operatorName) {
        List<String> warnings = new ArrayList<>();
        BizOperationRecord record = operationRecordRepository.findBySessionIdOrderByCreatedAtDesc(req.getSessionId())
                .stream()
                .findFirst()
                .orElse(null);
        if (record == null) {
            throw new IllegalArgumentException("会话不存在或无排障记录");
        }
        List<QueryAudit> audits = new ArrayList<>(
                queryAuditRepository.findBySessionIdOrderByCreatedAtDesc(req.getSessionId()));
        Collections.reverse(audits);
        if (audits.isEmpty()) {
            warnings.add("mc_query_audit 无记录，需人工补工具快照与断言");
        }
        List<ToolAuditSnapshot> toolAudits = mapAudits(audits);
        GoldenConclusion golden = toGolden(record);
        List<String> businessTags = record.getBusinessTags() != null
                ? record.getBusinessTags()
                : List.of();
        EnvironmentSnapshot env = req.isIncludeEnvironmentSnapshot()
                ? environmentSnapshotBuilder.build(businessTags, "")
                : null;
        FixtureExpectation expectation = req.isAutoGenerateExpectation()
                ? expectationDraftBuilder.fromGolden(golden, toolAudits)
                : null;
        String title = req.getTitle() != null && !req.getTitle().isBlank()
                ? req.getTitle()
                : truncate(record.getQuestion(), 50);
        Instant now = Instant.now();
        ReplayFixture fixture = ReplayFixture.builder()
                .title(title)
                .description(req.getDescription())
                .businessTags(businessTags)
                .tags(req.getTags() != null ? req.getTags() : List.of())
                .status(FixtureStatus.DRAFT)
                .source(req.getSource() != null ? req.getSource() : FixtureSource.IMPORT_SESSION)
                .sourceSessionId(req.getSessionId())
                .sourceOperationRecordId(record.getId())
                .createdBy(operatorId)
                .createdByName(operatorName)
                .mallId(record.getMallId())
                .question(record.getQuestion())
                .conversationHistory(mapHistory(record))
                .toolAudits(toolAudits)
                .environment(env)
                .expectation(expectation)
                .golden(golden)
                .createdAt(now)
                .updatedAt(now)
                .build();
        replayFixtureRepository.save(fixture);
        return FixtureImportResult.builder()
                .id(fixture.getId())
                .status(fixture.getStatus())
                .sourceSessionId(fixture.getSourceSessionId())
                .toolAuditCount(toolAudits.size())
                .warnings(warnings)
                .build();
    }

    public FixtureImportResult importFromRecord(String operationRecordId, FixtureImportRequest req,
                                                String operatorId, String operatorName) {
        BizOperationRecord record = operationRecordRepository.findById(operationRecordId)
                .orElseThrow(() -> new IllegalArgumentException("排障记录不存在"));
        FixtureImportRequest merged = req.toBuilder()
                .sessionId(record.getSessionId())
                .source(FixtureSource.IMPORT_FEEDBACK)
                .build();
        if (merged.getTags() == null || merged.getTags().isEmpty()) {
            merged.setTags(List.of("negative"));
        }
        return importFromSession(merged, operatorId, operatorName);
    }

    static List<ToolAuditSnapshot> mapAudits(List<QueryAudit> audits) {
        List<ToolAuditSnapshot> snapshots = new ArrayList<>();
        if (audits == null || audits.isEmpty()) {
            return snapshots;
        }
        int seq = 1;
        for (QueryAudit audit : audits) {
            String businessTag = audit.getBusinessTag();
            String mockUrlKey = audit.getToolType() + ":" + businessTag + ":" + seq;
            snapshots.add(ToolAuditSnapshot.builder()
                    .seq(seq)
                    .toolType(audit.getToolType())
                    .businessTag(businessTag)
                    .pluginCode(extractPluginCode(audit))
                    .requestParams(audit.getRequestParams())
                    .responseSnapshot(audit.getResponseSnapshot())
                    .statusCode(audit.getStatusCode())
                    .mockUrlKey(mockUrlKey)
                    .build());
            seq++;
        }
        return snapshots;
    }

    private static String extractPluginCode(QueryAudit audit) {
        if (!TOOL_TYPE_PLUGIN.equals(audit.getToolType())) {
            return null;
        }
        String params = audit.getRequestParams();
        if (params == null || params.isBlank()) {
            return null;
        }
        try {
            JsonNode node = new ObjectMapper().readTree(params);
            JsonNode codeNode = node.get("pluginCode");
            if (codeNode != null && !codeNode.isNull() && !codeNode.asText().isBlank()) {
                return codeNode.asText();
            }
        } catch (Exception ignored) {
            // requestParams 非 JSON 时忽略，pluginCode 留空由人工补全
        }
        return null;
    }

    private GoldenConclusion toGolden(BizOperationRecord record) {
        return GoldenConclusion.builder()
                .faultCategory(record.getFaultCategory())
                .confidenceScore(record.getConfidenceScore())
                .conclusionText(record.getConclusionText())
                .loopRounds(record.getLoopRounds())
                .build();
    }

    private List<ConversationTurnSnapshot> mapHistory(BizOperationRecord record) {
        if (record.getConversationHistory() != null && !record.getConversationHistory().isEmpty()) {
            return record.getConversationHistory().stream()
                    .map(this::toTurnSnapshot)
                    .toList();
        }
        return chatMessageRepository.findBySessionIdOrderBySeqAsc(record.getSessionId()).stream()
                .map(this::toTurnSnapshot)
                .toList();
    }

    private ConversationTurnSnapshot toTurnSnapshot(ChatMessage msg) {
        return ConversationTurnSnapshot.builder()
                .role(msg.getRole())
                .text(msg.getText())
                .images(msg.getImages())
                .build();
    }

    @SuppressWarnings("unchecked")
    private ConversationTurnSnapshot toTurnSnapshot(Map<String, Object> turn) {
        String role = turn.get("role") != null ? String.valueOf(turn.get("role")) : null;
        String text = turn.get("text") != null ? String.valueOf(turn.get("text")) : null;
        List<String> images = null;
        Object imagesObj = turn.get("images");
        if (imagesObj instanceof List<?> list) {
            images = list.stream().map(String::valueOf).toList();
        }
        return ConversationTurnSnapshot.builder()
                .role(role)
                .text(text)
                .images(images)
                .build();
    }

    private static String truncate(String text, int maxLen) {
        if (text == null) {
            return "";
        }
        if (text.length() <= maxLen) {
            return text;
        }
        return text.substring(0, maxLen);
    }
}
