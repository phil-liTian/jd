package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import jakarta.servlet.http.HttpServletRequest;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.LinkedHashMap;
import java.util.Map;

/**
 * 当前登录用户信息接口。
 *
 * <p>受 LoginInterceptor 保护：未登录时由过滤器直接返回错误 JSON（code=1002），
 * 不会到达本方法。前端据此判断登录态。
 *
 * <p>SSO 登录/登出地址由前端 Vite env（VITE_LOGIN）提供，后端不参与重定向。
 *
 * <p>dev 旁路模式（mallcoo.auth.bypass.enabled=true）下 LoginInterceptor 不注册，
 * resolver 返回的 CurrentUser.dto() 为 null，me 方法用 operatorName 兜底。
 */
@RestController
@RequiredArgsConstructor
public class AuthController {

    private final CurrentUserResolver resolver;

    @GetMapping("/api/auth/me")
    public ResponseEntity<?> me(HttpServletRequest req) {
        CurrentUser c = resolver.resolve(req);
        if (c == null) {
            return ResponseEntity.status(401).body(Map.of("error", "未登录"));
        }
        // dev 旁路模式 dto 为 null，用 operatorName 兜底 name/realName
        CMSUserDTO dto = c.dto();
        Map<String, Object> body = new LinkedHashMap<>();
        body.put("id", c.operatorId());
        body.put("name", dto != null ? dto.getName() : c.operatorName());
        body.put("realName", dto != null ? dto.getRealName() : c.operatorName());
        body.put("mallId", c.mallId());
        body.put("mallIdList", dto != null ? dto.getMallIdList() : null);
        body.put("avatar", dto != null ? dto.getAvatar() : null);
        return ResponseEntity.ok(body);
    }
}
