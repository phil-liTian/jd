package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.replay.FixtureSource;
import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

@Data
@Builder(toBuilder = true)
@NoArgsConstructor
@AllArgsConstructor
public class FixtureImportRequest {
    private String sessionId;
    private String title;
    private String description;
    private List<String> tags;
    private FixtureSource source;
    @Builder.Default
    private boolean autoGenerateExpectation = true;
    @Builder.Default
    private boolean includeEnvironmentSnapshot = true;
}
