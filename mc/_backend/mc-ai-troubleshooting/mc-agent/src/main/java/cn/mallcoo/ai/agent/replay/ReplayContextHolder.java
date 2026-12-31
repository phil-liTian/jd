package cn.mallcoo.ai.agent.replay;

/** 回放上下文 ThreadLocal 持有器 */
public final class ReplayContextHolder {

    private static final ThreadLocal<ReplayContext> HOLDER = new ThreadLocal<>();

    private ReplayContextHolder() {
    }

    public static void set(ReplayContext ctx) {
        HOLDER.set(ctx);
    }

    public static ReplayContext get() {
        return HOLDER.get();
    }

    public static void clear() {
        HOLDER.remove();
    }

    public static boolean isSkipAudit() {
        ReplayContext ctx = get();
        return ctx != null && ctx.isSkipAuditWrite();
    }
}
