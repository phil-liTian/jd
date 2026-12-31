package cn.mallcoo.ai.tools.base;

import org.springframework.stereotype.Component;

/** 默认实现：正常排障流程写入审计 */
@Component
public class DefaultAuditWriteGuard implements AuditWriteGuard {

    @Override
    public boolean skipAudit() {
        return false;
    }
}
