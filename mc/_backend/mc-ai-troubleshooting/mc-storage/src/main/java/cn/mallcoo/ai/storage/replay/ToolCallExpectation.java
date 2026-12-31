package cn.mallcoo.ai.storage.replay;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class ToolCallExpectation {
    private Integer seq;
    private String tool;
    private Boolean optional;
    private ToolCallArgsExpectation args;
}
