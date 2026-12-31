package cn.mallcoo.ai.storage.document;

import cn.mallcoo.ai.storage.replay.*;
import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.index.CompoundIndex;
import org.springframework.data.mongodb.core.index.CompoundIndexes;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;
import java.util.List;

/** 回放测试用例：从真实会话冻结的快照 + 期望断言 */
@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document("mc_replay_fixture")
@CompoundIndexes({
    @CompoundIndex(name = "idx_status_updated", def = "{'status':1,'updatedAt':-1}"),
    @CompoundIndex(name = "idx_biz_status", def = "{'businessTags':1,'status':1}"),
    @CompoundIndex(name = "idx_source_session", def = "{'sourceSessionId':1}"),
    @CompoundIndex(name = "idx_tags", def = "{'tags':1,'status':1}")
})
public class ReplayFixture {

    @Id
    private String id;
    private String title;
    private String description;
    private List<String> businessTags;
    private List<String> tags;
    private FixtureStatus status;
    private FixtureSource source;
    private String sourceSessionId;
    private String sourceOperationRecordId;
    private String createdBy;
    private String createdByName;
    private Long mallId;
    private String question;
    private List<ConversationTurnSnapshot> conversationHistory;
    private ReplayInput input;
    private List<ToolAuditSnapshot> toolAudits;
    private EnvironmentSnapshot environment;
    private FixtureExpectation expectation;
    private GoldenConclusion golden;
    private Instant createdAt;
    private Instant updatedAt;
}
