package cn.mallcoo.ai.gateway.security;

import jakarta.servlet.Filter;
import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.ServletRequest;
import jakarta.servlet.ServletResponse;
import jakarta.servlet.http.Cookie;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletRequestWrapper;

import java.io.IOException;
import java.util.ArrayList;
import java.util.List;

/**
 * 固定 mp_session 替换 Filter（dev/test 调试用）。
 * <p>
 * 配置 mallcoo.auth.fixed-mp-session 非空时，把请求 cookie 里的 mp_session 替换为配置固定值，
 * 使 LoginInterceptor 用该固定值调 mpuser 验证、拿到真实 CMSUserDTO（含 mallId），并透传到工具层。
 * 鉴权身份与工具层身份统一为固定账号，解决未绑商场账号导致 mallId 为空的问题。
 * <p>
 * 值须为完整有效的 mp_session 串（AES密文+末16字符签名），否则 jar 的 parseSession 验签失败、
 * LoginInterceptor 直接判 1002「请先登录MP后台」。
 * <p>
 * wrapper 只覆盖 getCookies()，不碰 body / getParameter / getHeader，与 jar 的
 * BodyReaderHttpServletRequestWrapper（仅包装 POST body 可重读）嵌套零冲突。
 * 空配置时原样放行，行为零变更。
 */
public class FixedMpSessionFilter implements Filter {

    /** cookie 名，与 jar AuthConst.SESSION_COOKIE_NAME 一致 */
    private static final String MP_SESSION_COOKIE = "mp_session";

    private final String fixedMpSession;

    public FixedMpSessionFilter(String fixedMpSession) {
        this.fixedMpSession = fixedMpSession;
    }

    /** 配置为空或 Maven 占位符未替换时不生效，原样放行 */
    private boolean enabled() {
        if (fixedMpSession == null || fixedMpSession.isBlank()) {
            return false;
        }
        // @..@ 未过滤残留时勿替换真实 cookie，否则 LoginInterceptor 恒 1002 → 前端 SSO 死循环
        if (fixedMpSession.startsWith("@") && fixedMpSession.endsWith("@")) {
            return false;
        }
        return true;
    }

    @Override
    public void doFilter(ServletRequest request, ServletResponse response, FilterChain chain)
            throws IOException, ServletException {
        if (enabled() && request instanceof HttpServletRequest httpReq) {
            chain.doFilter(new FixedMpSessionRequestWrapper(httpReq, fixedMpSession), response);
        } else {
            chain.doFilter(request, response);
        }
    }

    /**
     * 仅覆盖 getCookies()：mp_session cookie 替换为固定值，其余 cookie 原样保留；
     * 原数组无该 cookie 则追加。LoginInterceptor 取 token 只走 getCookies()，
     * 故覆盖此方法即可让鉴权用上固定值。其余方法全部委托 super。
     */
    private static class FixedMpSessionRequestWrapper extends HttpServletRequestWrapper {

        private final String fixedMpSession;

        FixedMpSessionRequestWrapper(HttpServletRequest request, String fixedMpSession) {
            super(request);
            this.fixedMpSession = fixedMpSession;
        }

        @Override
        public Cookie[] getCookies() {
            Cookie[] original = super.getCookies();
            List<Cookie> list = new ArrayList<>();
            boolean replaced = false;
            if (original != null) {
                for (Cookie c : original) {
                    if (MP_SESSION_COOKIE.equals(c.getName())) {
                        // 替换为固定值（拦截器只读 name/value，无需保留 path 等属性）
                        list.add(new Cookie(MP_SESSION_COOKIE, fixedMpSession));
                        replaced = true;
                    } else {
                        list.add(c);
                    }
                }
            }
            if (!replaced) {
                // 原 cookie 无 mp_session（前端未注入），补一条固定值
                list.add(new Cookie(MP_SESSION_COOKIE, fixedMpSession));
            }
            return list.toArray(new Cookie[0]);
        }
    }
}
