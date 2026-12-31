package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.replay.FixtureStatus;
import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class FixtureImportResult {
    private String id;
    private FixtureStatus status;
    private String sourceSessionId;
    private int toolAuditCount;
    private List<String> warnings;
}
