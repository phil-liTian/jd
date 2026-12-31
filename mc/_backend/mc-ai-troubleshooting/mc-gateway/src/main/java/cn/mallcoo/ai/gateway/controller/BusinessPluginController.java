package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.config.service.BusinessPluginService;
import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.storage.document.BusinessPlugin;
import jakarta.servlet.http.HttpServletRequest;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.Instant;
import java.util.List;
import java.util.Map;

@RestController
@RequestMapping("/api/plugins")
@RequiredArgsConstructor
public class BusinessPluginController {

    private final BusinessPluginService pluginService;
    private final CurrentUserResolver currentUserResolver;

    @GetMapping
    public ResponseEntity<Map<String, Object>> listAll() {
        List<BusinessPlugin> all = pluginService.findAll();
        return ResponseEntity.ok(Map.of("total", all.size(), "items", all));
    }

    @PostMapping
    public ResponseEntity<?> create(@RequestBody BusinessPlugin plugin, HttpServletRequest req) {
        CurrentUser user = currentUserResolver.resolve(req);
        if (user == null) return ResponseEntity.status(401).body(Map.of("error", "未登录"));
        if (plugin.getPluginCode() == null || plugin.getPluginCode().isBlank()) {
            return ResponseEntity.badRequest().body(Map.of("error", "pluginCode 不能为空"));
        }
        if (pluginService.findByCode(plugin.getPluginCode()).isPresent()) {
            return ResponseEntity.status(HttpStatus.CONFLICT)
                    .body(Map.of("error", "插件已存在: " + plugin.getPluginCode()));
        }
        plugin.setEnabled(true);
        plugin.setCreatorId(user.operatorId());
        plugin.setCreatorName(user.operatorName());
        plugin.setUpdaterId(user.operatorId());
        plugin.setUpdaterName(user.operatorName());
        plugin.setCreatedAt(Instant.now());
        plugin.setUpdatedAt(Instant.now());
        return ResponseEntity.status(HttpStatus.CREATED).body(pluginService.save(plugin));
    }

    @PutMapping("/{code}")
    public ResponseEntity<?> update(@PathVariable String code,
                                    @RequestBody BusinessPlugin patch,
                                    HttpServletRequest req) {
        CurrentUser user = currentUserResolver.resolve(req);
        if (user == null) return ResponseEntity.status(401).body(Map.of("error", "未登录"));
        return pluginService.findByCode(code).map(existing -> {
            if (patch.getPluginName() != null)            existing.setPluginName(patch.getPluginName());
            if (patch.getDescription() != null)          existing.setDescription(patch.getDescription());
            if (patch.getBusinessTag() != null)          existing.setBusinessTag(patch.getBusinessTag());
            if (patch.getUrl() != null)                  existing.setUrl(patch.getUrl());
            if (patch.getMethod() != null)               existing.setMethod(patch.getMethod());
            if (patch.getAuthType() != null)             existing.setAuthType(patch.getAuthType());
            if (patch.getBearerToken() != null)          existing.setBearerToken(patch.getBearerToken());
            if (patch.getContentType() != null)          existing.setContentType(patch.getContentType());
            if (patch.getRequestTemplate() != null)      existing.setRequestTemplate(patch.getRequestTemplate());
            if (patch.getTimeoutSeconds() > 0)           existing.setTimeoutSeconds(patch.getTimeoutSeconds());
            if (patch.getResponseSpec() != null)         existing.setResponseSpec(patch.getResponseSpec());
            if (patch.getParams() != null)               existing.setParams(patch.getParams());
            if (patch.getRawSchema() != null)            existing.setRawSchema(patch.getRawSchema());
            existing.setEnabled(patch.isEnabled());
            // 仅更新修改人，不覆盖创建人
            existing.setUpdaterId(user.operatorId());
            existing.setUpdaterName(user.operatorName());
            existing.setUpdatedAt(Instant.now());
            return ResponseEntity.ok(pluginService.save(existing));
        }).orElse(ResponseEntity.notFound().build());
    }

    @DeleteMapping("/{code}")
    public ResponseEntity<?> delete(@PathVariable String code) {
        if (pluginService.findByCode(code).isEmpty()) {
            return ResponseEntity.notFound().build();
        }
        pluginService.delete(code);
        return ResponseEntity.ok(Map.of("success", true));
    }
}
