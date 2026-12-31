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
public class ConversationTurnSnapshot {
    private String role;
    private String text;
    private List<String> images;
}
