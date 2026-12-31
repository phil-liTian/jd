package mc.jd.mallcoo.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.AuthHelper;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.io.ClassPathResource;
import org.springframework.http.MediaType;
import org.springframework.stereotype.Controller;
import org.springframework.util.StreamUtils;
import org.springframework.web.bind.annotation.GetMapping;

import java.io.IOException;
import java.nio.charset.StandardCharsets;

/**
 * 管理页入口：无登录态跳转 MP 登录页，有登录态返回 admin.html。
 */
@Controller
public class AdminPageController {

    @Value("${auth.login-url:/a/passport/login}")
    private String loginUrl;

    @GetMapping({"/admin", "/admin.html"})
    public void adminPage(HttpServletRequest request, HttpServletResponse response) throws IOException {
        if (StringUtils.isBlank(resolveToken(request))) {
            response.sendRedirect(loginUrl);
            return;
        }
        ClassPathResource resource = new ClassPathResource("static/admin.html");
        response.setContentType(MediaType.TEXT_HTML_VALUE);
        response.setCharacterEncoding(StandardCharsets.UTF_8.name());
        StreamUtils.copy(resource.getInputStream(), response.getOutputStream());
    }

    private String resolveToken(HttpServletRequest request) {
        try {
            return AuthHelper.getToken(request);
        } catch (Exception ignored) {
            return null;
        }
    }
}
