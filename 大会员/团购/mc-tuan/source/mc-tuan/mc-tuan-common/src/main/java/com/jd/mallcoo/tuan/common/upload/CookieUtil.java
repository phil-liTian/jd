package com.jd.mallcoo.tuan.common.upload;

import com.jd.mallcoo.tuan.common.enums.AuthTypeEnum;
import jakarta.servlet.http.Cookie;
import jakarta.servlet.http.HttpServletResponse;

public class CookieUtil {
    private static final ThreadLocal<Cookie[]> threadLocal = new InheritableThreadLocal();
    private static final ThreadLocal<HttpServletResponse> threadLocalResponse = new InheritableThreadLocal();
    private static final String MP_TOKEN = "mp_session";
    private static final String APP_TOKEN = "_token";

    public CookieUtil() {
    }

    public static Cookie[] getCookies() {
        return threadLocal.get() == null ? null : (Cookie[]) threadLocal.get();
    }

    public static HttpServletResponse getResponse() {
        return threadLocalResponse.get() == null ? null : (HttpServletResponse) threadLocalResponse.get();
    }

    public static String getCookieValue(AuthTypeEnum authType) {
        String tokenName;
        if (AuthTypeEnum.MP.equals(authType)) {
            tokenName = "mp_session";
        } else {
            if (!AuthTypeEnum.APP.equals(authType)) {
                return null;
            }

            tokenName = "_token";
        }

        if (getCookies() != null && getCookies().length > 0) {
            Cookie[] var2 = getCookies();
            int var3 = var2.length;

            for (int var4 = 0; var4 < var3; ++var4) {
                Cookie c = var2[var4];
                if (tokenName.equals(c.getName())) {
                    return tokenName + "=" + c.getValue();
                }
            }
        }

        return null;
    }

    public static void setCookies(Cookie[] context) {
        threadLocal.set(context);
    }

    public static void setResponse(HttpServletResponse response) {
        threadLocalResponse.set(response);
    }

    public static void remove() {
        threadLocal.remove();
        threadLocalResponse.remove();
    }
}
