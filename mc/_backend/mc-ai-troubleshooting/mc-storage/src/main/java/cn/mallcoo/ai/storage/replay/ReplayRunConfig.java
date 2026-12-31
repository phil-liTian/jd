package cn.mallcoo.ai.storage.replay;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class ReplayRunConfig {
    private String modelName;
    private Double temperature;
    private String promptOverride;
    private String baselinePromptHash;
    private String candidatePromptHash;
    private Boolean useFixtureEnvironment;
    private Integer parallelism;
    private Integer timeoutSec;
}
