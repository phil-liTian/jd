package cn.mallcoo.ai.storage.document;

import cn.mallcoo.ai.storage.replay.ReplayMode;
import cn.mallcoo.ai.storage.replay.ReplayRunConfig;
import cn.mallcoo.ai.storage.replay.RunStatus;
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
import java.util.Map;

/** 回放批次元数据（Phase 2 启用执行逻辑） */
@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document("mc_replay_run")
@CompoundIndexes({
    @CompoundIndex(name = "idx_creator_status", def = "{'createdBy':1,'status':1,'createdAt':-1}"),
    @CompoundIndex(name = "idx_status_time", def = "{'status':1,'createdAt':-1}")
})
public class ReplayRun {

    @Id
    private String id;
    private String name;
    private String description;
    private ReplayMode mode;
    private ReplayRunConfig config;
    private List<String> fixtureIds;
    private Map<String, String> fixtureFilter;
    private RunStatus status;
    private Integer totalCount;
    private Integer passedCount;
    private Integer failedCount;
    private Integer skippedCount;
    private Long durationMs;
    private String createdBy;
    private String createdByName;
    private Instant startedAt;
    private Instant finishedAt;
    private Instant createdAt;
    private String errorMessage;
}
