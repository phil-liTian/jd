package com.jd.mallcoo.sms.center.common.headerContext;

/**
 * @author liuxiaoqing45
 * @date 2025/10/17
 */
public class HeaderContextUtil {
    private static final ThreadLocal<HeaderContext> threadLocal = new InheritableThreadLocal();

    public HeaderContextUtil() {
    }

    public static HeaderContext getContext() {
        return threadLocal.get() == null ? new HeaderContext() : (HeaderContext)threadLocal.get();
    }

    public static String getProjectType() {
        return getContext().getProjectType();
    }

    public static void setContext(HeaderContext context) {
        threadLocal.set(context);
    }

    public static void remove() {
        threadLocal.remove();
    }
}
