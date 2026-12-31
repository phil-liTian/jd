package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.replay.ActualConclusion;
import cn.mallcoo.ai.storage.replay.ActualToolCall;
import cn.mallcoo.ai.storage.replay.AssertionResult;
import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class ReplayResult {
    private boolean passed;
    private List<AssertionResult> assertions;
    private List<ActualToolCall> actualToolCalls;
    private ActualConclusion actualConclusion;
    private Long durationMs;
    private String errorMessage;
}
