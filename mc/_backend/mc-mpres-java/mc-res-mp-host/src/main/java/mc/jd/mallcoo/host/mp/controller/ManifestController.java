package mc.jd.mallcoo.host.mp.controller;

import mc.jd.mallcoo.common.annotation.IgnoreResponseBodyAdvice;
import mc.jd.mallcoo.mp.core.service.CdnManifestStore;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * CDN 公共资源清单接口。
 *
 * <p>对外完整路径（经网关）：GET /api/mpres/manifest 公开读；
 * /api/mpres/admin.html 与 /api/mpres/admin/** 走 mp 登录态拦截器。
 */
@RestController
public class ManifestController {

    private final CdnManifestStore manifestStore;

    public ManifestController(CdnManifestStore manifestStore) {
        this.manifestStore = manifestStore;
    }

    @IgnoreResponseBodyAdvice
    @GetMapping("/manifest")
    public Map<String, Object> getManifest() {
        return manifestStore.getManifest();
    }

    @IgnoreResponseBodyAdvice
    @PostMapping("/admin/manifest")
    public ResponseEntity<?> updateManifest(@RequestBody Map<String, List<String>> resources) {
        manifestStore.updateManifest(resources);
        return ResponseEntity.ok(ok("配置已更新，立即生效", manifestStore.getManifest()));
    }

    @IgnoreResponseBodyAdvice
    @PostMapping("/admin/rollback")
    public ResponseEntity<?> rollback(@RequestBody(required = false) Map<String, String> payload) {
        try {
            Map<String, String> body = payload == null ? Map.of() : payload;
            if (body.containsKey("timestamp") && body.containsKey("category")) {
                String category = body.get("category");
                String match = body.getOrDefault("resourceKey", body.getOrDefault("urlContains", ""));
                manifestStore.rollbackResource(category, match, body.get("timestamp"));
            } else {
                manifestStore.rollbackAll();
            }
            return ResponseEntity.ok(ok("已回滚，立即生效", manifestStore.getManifest()));
        } catch (IllegalArgumentException | IllegalStateException e) {
            return ResponseEntity.badRequest().body(Map.of("code", 1, "message", e.getMessage()));
        }
    }

    @IgnoreResponseBodyAdvice
    @GetMapping("/admin/history")
    public ResponseEntity<?> history() {
        Map<String, Object> body = new LinkedHashMap<>();
        body.put("code", 0);
        body.put("storageFile", manifestStore.getStorageFile());
        body.put("persisted", manifestStore.getPersistError() == null);
        body.put("current", manifestStore.getResources());
        body.put("history", manifestStore.historySnapshot());
        return ResponseEntity.ok(body);
    }

    private Map<String, Object> ok(String message, Map<String, Object> manifest) {
        String error = manifestStore.getPersistError();
        Map<String, Object> body = new LinkedHashMap<>();
        body.put("code", 0);
        body.put("message", message);
        body.put("persisted", error == null);
        if (error != null) {
            body.put("persistError", error);
        }
        body.put("manifest", manifest);
        return body;
    }
}
