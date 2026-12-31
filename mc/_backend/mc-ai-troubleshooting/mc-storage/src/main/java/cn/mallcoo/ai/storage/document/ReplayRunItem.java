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

/** 回放批次内单用例执行结果（Phase 2 启用） */
@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document("mc_replay_run_item")
@CompoundIndexes({
    @CompoundIndex(name = "idx_run_fixture", def = "{'runId':1,'fixtureId':1}", unique = true),
    @CompoundIndex(name = "idx_run_status", def = "{'runId':1,'status':1}")
})
public class ReplayRunItem {

    @Id
    private String id;
    private String runId;
    private String fixtureId;
    private String fixtureTitle;
    private ItemStatus status;
    private Long durationMs;
    private List<ActualToolCall> actualToolCalls;
    private ActualConclusion actualConclusion;
    private List<AssertionResult> assertions;
    private Boolean passed;
    private DiffSummary diff;
    private String errorMessage;
    private Instant startedAt;
    private Instant finishedAt;
}
