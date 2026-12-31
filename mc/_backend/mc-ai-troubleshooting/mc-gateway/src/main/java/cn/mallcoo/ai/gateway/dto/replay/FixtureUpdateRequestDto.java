package cn.mallcoo.ai.gateway.dto.replay;

import cn.mallcoo.ai.storage.replay.FixtureExpectation;
import lombok.Data;

import java.util.List;

@Data
public class FixtureUpdateRequestDto {
    private String title;
    private String description;
    private List<String> tags;
    private FixtureExpectation expectation;
}
