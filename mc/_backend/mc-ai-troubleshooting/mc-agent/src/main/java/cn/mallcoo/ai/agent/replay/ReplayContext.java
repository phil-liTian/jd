package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.replay.ToolAuditSnapshot;
import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/** 单次 SEMI 回放 per-call 上下文，经 ThreadLocal 传递 */
@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class ReplayContext {
    private String fixtureId;
    private List<ToolAuditSnapshot> toolAudits;
    private int auditIndex;
    private boolean skipAuditWrite;
}
