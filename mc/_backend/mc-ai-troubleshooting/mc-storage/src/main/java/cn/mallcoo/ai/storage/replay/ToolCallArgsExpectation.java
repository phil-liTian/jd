package cn.mallcoo.ai.storage.replay;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class ToolCallArgsExpectation {
    private String businessTag;
    private List<String> sourcesContain;
    private List<String> sourcesExact;
    private List<String> requireOneOf;
}
