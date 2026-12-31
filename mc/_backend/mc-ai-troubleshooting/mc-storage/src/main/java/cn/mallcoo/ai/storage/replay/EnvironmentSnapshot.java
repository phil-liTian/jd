package cn.mallcoo.ai.storage.replay;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.time.Instant;
import java.util.Map;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class EnvironmentSnapshot {
    private String promptTemplateKey;
    private String promptContentHash;
    private String promptContent;
    private String businessConfigHash;
    private Map<String, BusinessConfigSnapshot> businessConfigs;
    private Instant capturedAt;
}
