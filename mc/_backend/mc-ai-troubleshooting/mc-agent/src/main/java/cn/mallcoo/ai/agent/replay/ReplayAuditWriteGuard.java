package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.tools.base.AuditWriteGuard;
import org.springframework.stereotype.Component;

/** 回放模式：跳过生产审计写入 */
@Component
public class ReplayAuditWriteGuard implements AuditWriteGuard {

    @Override
    public boolean skipAudit() {
        return ReplayContextHolder.isSkipAudit();
    }
}
