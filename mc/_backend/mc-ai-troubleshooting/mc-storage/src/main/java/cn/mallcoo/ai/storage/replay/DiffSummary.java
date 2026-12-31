package cn.mallcoo.ai.storage.replay;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class DiffSummary {
    private Boolean toolCallsChanged;
    private Boolean conclusionChanged;
    private Boolean faultCategoryChanged;
    private Integer confidenceDelta;
    private String summary;
}
