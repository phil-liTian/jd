package com.jd.mallcoo.mp.user.auth.utils;
import com.alibaba.ttl.TransmittableThreadLocal;
import com.jd.mallcoo.mp.user.auth.AuthContext;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;

/**
 * @author zhangzhiyang
 */
public class AuthContextUtil {
    // 替换为 TransmittableThreadLocal
    private final static ThreadLocal<AuthContext> threadLocal = new TransmittableThreadLocal<>();

    public static AuthContext getContext() {
        if (threadLocal.get() == null) {
            return new AuthContext();
        }
        return threadLocal.get();
    }

    public static CMSUserDTO getCurrentUser() {
        return getContext().CMSUser;
    }

    public static String getToken() {return getContext().token;}

    public static void setContext(final AuthContext context) {
        threadLocal.set(context);
    }

    public static void remove() {
        threadLocal.remove();
    }
}
