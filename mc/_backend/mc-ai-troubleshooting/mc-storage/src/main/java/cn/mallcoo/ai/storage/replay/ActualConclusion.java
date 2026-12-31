package cn.mallcoo.ai.storage.replay;

import cn.mallcoo.ai.storage.document.FaultCategory;
import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class ActualConclusion {
    private FaultCategory faultCategory;
    private Integer confidenceScore;
    private String conclusionText;
    private Integer loopRounds;
}
