package cn.mallcoo.ai.gateway.dto.replay;

import lombok.Data;

import java.util.List;

@Data
public class FixtureImportRequestDto {
    private String sessionId;
    private String title;
    private String description;
    private List<String> tags;
    private boolean autoGenerateExpectation = true;
    private boolean includeEnvironmentSnapshot = true;
}
