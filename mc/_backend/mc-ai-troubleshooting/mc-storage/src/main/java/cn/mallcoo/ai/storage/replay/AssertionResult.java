package cn.mallcoo.ai.storage.replay;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class AssertionResult {
    private String rule;
    private AssertionLevel level;
    private Boolean passed;
    private String expected;
    private String actual;
    private String message;
}
