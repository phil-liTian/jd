package cn.mallcoo.ai.gateway.dto.replay;

import lombok.Data;

import java.util.List;

@Data
public class FixtureImportFromRecordDto {
    private String operationRecordId;
    private String title;
    private String description;
    private List<String> tags;
    private boolean autoGenerateExpectation = true;
    private boolean includeEnvironmentSnapshot = true;
}
