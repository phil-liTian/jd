package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.gateway.service.UserPreferenceService;
import cn.mallcoo.ai.storage.document.UserPreference;
import jakarta.servlet.http.HttpServletRequest;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.Map;

/**
 * 运营人员个人偏好 REST，按当前登录用户 operatorId 隔离。
 *
 * <p>未登录返回 401；偏好缺失时 get 返回默认对象，前端据此初始化主题。
 */
@RestController
@RequestMapping("/api/user")
@RequiredArgsConstructor
public class UserPreferenceController {

    private final UserPreferenceService preferenceService;
    private final CurrentUserResolver resolver;

    @GetMapping("/preferences")
    public ResponseEntity<UserPreference> get(HttpServletRequest req) {
        CurrentUser u = resolver.resolve(req);
        if (u == null) {
            return ResponseEntity.status(401).build();
        }
        return ResponseEntity.ok(preferenceService.get(u.operatorId()));
    }

    /**
     * 部分更新：body 可只带 themeMode 或 notificationEnabled 之一，null 字段不覆盖。
     * notificationEnabled 经由 Map 取值再 parse，避免 Jackson 将 boolean 装箱差异。
     */
    @PutMapping("/preferences")
    public ResponseEntity<UserPreference> update(@RequestBody Map<String, Object> body, HttpServletRequest req) {
        CurrentUser u = resolver.resolve(req);
        if (u == null) {
            return ResponseEntity.status(401).build();
        }
        String themeMode = (String) body.get("themeMode");
        Object notifRaw = body.get("notificationEnabled");
        Boolean notif = notifRaw == null ? null : Boolean.valueOf(notifRaw.toString());
        return ResponseEntity.ok(preferenceService.save(u.operatorId(), themeMode, notif));
    }
}
