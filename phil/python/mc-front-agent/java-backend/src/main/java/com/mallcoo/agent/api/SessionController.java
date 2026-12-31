package com.mallcoo.agent.api;

import com.mallcoo.agent.service.MallcooClient;
import com.mallcoo.agent.service.SessionService;
import jakarta.servlet.http.HttpServletRequest;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/api/sessions")
public class SessionController {
    private final SessionService sessions;
    private final MallcooClient mallcoo;

    public SessionController(SessionService sessions, MallcooClient mallcoo) {
        this.sessions = sessions;
        this.mallcoo = mallcoo;
    }

    @PostMapping
    public ApiDtos.SessionCreateResponse create(HttpServletRequest request) {
        return sessions.create(mallcoo.requireUserId(request));
    }

    @GetMapping
    public Object listOrDetail(
            @RequestParam(required = false) String id,
            @RequestParam(defaultValue = "1") int page,
            @RequestParam(name = "page_size", defaultValue = "20") int pageSize,
            HttpServletRequest request
    ) {
        String userId = mallcoo.requireUserId(request);
        if (id != null) return sessions.detail(id, userId);
        int safePage = Math.max(1, page);
        int safePageSize = Math.max(1, Math.min(100, pageSize));
        return sessions.list(userId, safePage, safePageSize);
    }

    @DeleteMapping("/{sessionId}")
    public ResponseEntity<Void> delete(@PathVariable String sessionId, HttpServletRequest request) {
        sessions.delete(sessionId, mallcoo.requireUserId(request));
        return ResponseEntity.noContent().build();
    }
}
