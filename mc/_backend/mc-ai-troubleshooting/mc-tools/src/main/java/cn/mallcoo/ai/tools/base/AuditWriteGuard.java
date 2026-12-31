package cn.mallcoo.ai.tools.base;

/** 审计写入守卫：回放等场景可跳过 mc_query_audit 落库 */
public interface AuditWriteGuard {

    boolean skipAudit();
}
