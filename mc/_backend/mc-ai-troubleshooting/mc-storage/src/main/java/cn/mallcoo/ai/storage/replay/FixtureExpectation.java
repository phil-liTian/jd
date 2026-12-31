package cn.mallcoo.ai.storage.replay;

import cn.mallcoo.ai.storage.document.FaultCategory;
import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class FixtureExpectation {
    private List<ToolCallExpectation> toolCalls;
    private Integer maxAskUserCalls;
    private Boolean forbidDisabledSource;
    private List<FaultCategory> faultCategoryIn;
    private Integer minConfidence;
    private List<String> mustMention;
    private List<String> mustNotMention;
    private String conclusionRubric;
}
