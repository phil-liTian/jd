package com.jd.mallcoo.mp.user.auth.utils;

import com.jd.mallcoo.mp.user.auth.AuthContext;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;

import java.util.ArrayList;
import java.util.Arrays;

/**
 * mock 一下 orgid 后面删除
 */
public class AuthContextUtil {

    private static final ThreadLocal<AuthContext> threadLocal = new InheritableThreadLocal();

    public AuthContextUtil() {
    }

    public static AuthContext getContext() {
        return threadLocal.get() == null ? new AuthContext() : (AuthContext) threadLocal.get();
    }

    public static CMSUserDTO getCurrentUser() {
        CMSUserDTO user = getContext().CMSUser;
        user.setOrgIdList(Arrays.asList(1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L, 9L));
        return user;
    }

    public static String getToken() {
        return getContext().token;
    }

    public static void setContext(AuthContext context) {
        threadLocal.set(context);
    }

    public static void remove() {
        threadLocal.remove();
    }
}
