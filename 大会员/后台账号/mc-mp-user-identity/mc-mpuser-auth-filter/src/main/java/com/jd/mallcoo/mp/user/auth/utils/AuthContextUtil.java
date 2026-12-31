package com.jd.mallcoo.mp.user.auth.utils;

import com.jd.mallcoo.mp.user.auth.AuthContext;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;

/**
 * @author zzc
 */
public class AuthContextUtil {
    private final static ThreadLocal<AuthContext> threadLocal = new InheritableThreadLocal<>();

    public static AuthContext getContext() {
        if (threadLocal.get() == null) {
            return new AuthContext();
        }
        return threadLocal.get();
    }

    public static CMSUserDTO getCurrentUser() {
        return getContext().CMSUser;
    }

    public static String getClientIp() {
        return getContext().ClientIp;
    }

    public static String getUserAgent() {
        return getContext().UserAgent;
    }

    public static void setContext(final AuthContext context) {
        threadLocal.set(context);
    }

    public static void remove() {
        threadLocal.remove();
    }
}
