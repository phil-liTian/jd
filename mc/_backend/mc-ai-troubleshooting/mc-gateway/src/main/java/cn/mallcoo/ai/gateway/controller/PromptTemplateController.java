package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.gateway.init.PromptTemplateInitializer;
import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.storage.document.PromptTemplate;
import cn.mallcoo.ai.storage.document.SettingAudit;
import cn.mallcoo.ai.storage.repository.PromptTemplateRepository;
import cn.mallcoo.ai.storage.repository.SettingAuditRepository;
import jakarta.servlet.http.HttpServletRequest;
import lombok.RequiredArgsConstructor;
import org.springframework.core.io.ClassPathResource;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.nio.charset.StandardCharsets;
import java.time.Instant;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Optional;

/**
 * 系统提示词 REST（多模板）。
 *
 * <p>?key= 指定模板（默认 master_system_default，向后兼容），合法 key 以
 * {@link PromptTemplateInitializer#SEEDS} 登记表为准。
 * 编辑（customized=true）/ 恢复默认（重灌 classpath 种子，customized=false），
 * 每次变更写 mc_setting_audit 流水；PromptMiddleware 后续从 Mongo 加载最新内容。
 */
@RestController
@RequestMapping("/api/system/prompt")
@RequiredArgsConstructor
public class PromptTemplateController {

    /** 审计字段值最大长度，防止超长提示词撑爆 mc_setting_audit 文档 */
    private static final int AUDIT_VALUE_MAX_LEN = 4000;

    private final PromptTemplateRepository repo;
    private final SettingAuditRepository auditRepo;
    private final CurrentUserResolver resolver;

    @GetMapping
    public ResponseEntity<Map<String, Object>> get(
            @RequestParam(name = "key", defaultValue = PromptTemplate.KEY_MASTER) String key) {
        if (invalidKey(key)) return badKey(key);
        PromptTemplate t = load(key);
        Map<String, Object> body = new LinkedHashMap<>();
        body.put("key", key);
        body.put("content", t != null ? t.getContent() : "");
        body.put("customized", t != null && Boolean.TRUE.equals(t.getCustomized()));
        return ResponseEntity.ok(body);
    }

    /** 编辑提示词：置 customized=true，避免下次启动被 Initializer 按 classpath 覆盖。 */
    @PutMapping
    public ResponseEntity<Map<String, Object>> update(
            @RequestParam(name = "key", defaultValue = PromptTemplate.KEY_MASTER) String key,
            @RequestBody Map<String, String> body, HttpServletRequest req) {
        if (invalidKey(key)) return badKey(key);
        CurrentUser u = resolver.resolve(req);
        if (u == null) {
            return ResponseEntity.status(401).build();
        }
        String newContent = body.get("content");
        if (newContent == null || newContent.isBlank()) {
            return ResponseEntity.badRequest().body(Map.of("error", "content 不能为空"));
        }
        PromptTemplate t = loadOrCreate(key);
        String before = t.getContent() == null ? "" : t.getContent();
        t.setContent(newContent);
        t.setCustomized(true);
        t.setUpdatedAt(Instant.now());
        repo.save(t);
        audit(u, key, before, newContent);
        return ResponseEntity.ok(Map.of("key", key, "content", newContent, "customized", true));
    }

    /**
     * 恢复默认：重灌该模板对应的 classpath 种子，customized=false。
     * 此后启动时 Initializer 仍会按 classpath 覆盖，行为与默认一致。
     */
    @PostMapping("/reset")
    public ResponseEntity<Map<String, Object>> reset(
            @RequestParam(name = "key", defaultValue = PromptTemplate.KEY_MASTER) String key,
            HttpServletRequest req) {
        if (invalidKey(key)) return badKey(key);
        CurrentUser u = resolver.resolve(req);
        if (u == null) {
            return ResponseEntity.status(401).build();
        }
        String classpathContent;
        try {
            classpathContent = new ClassPathResource(
                    PromptTemplateInitializer.SEEDS.get(key).classpathResource())
                    .getContentAsString(StandardCharsets.UTF_8);
        } catch (Exception e) {
            // classpath 资源缺失属异常态，不静默吞掉
            return ResponseEntity.internalServerError().body(Map.of("error", "默认提示词资源读取失败"));
        }
        PromptTemplate t = loadOrCreate(key);
        String before = t.getContent() == null ? "" : t.getContent();
        t.setContent(classpathContent);
        t.setCustomized(false);
        t.setUpdatedAt(Instant.now());
        repo.save(t);
        audit(u, key, before, classpathContent);
        return ResponseEntity.ok(Map.of("key", key, "content", classpathContent, "customized", false));
    }

    // ---- 内部实现 ----

    private static boolean invalidKey(String key) {
        return !PromptTemplateInitializer.SEEDS.containsKey(key);
    }

    private static ResponseEntity<Map<String, Object>> badKey(String key) {
        return ResponseEntity.badRequest().body(Map.of("error", "未知模板 key: " + key));
    }

    /** findByTemplateKey 返回 Optional，统一封装为可空引用便于分支处理 */
    private PromptTemplate load(String key) {
        return repo.findByTemplateKey(key).orElse(null);
    }

    private PromptTemplate loadOrCreate(String key) {
        return Optional.ofNullable(load(key))
                .orElseGet(() -> PromptTemplate.builder().templateKey(key).build());
    }

    /** 写审计流水：scope=prompt，key 区分模板，before/after 截断防超长 */
    private void audit(CurrentUser u, String key, String before, String after) {
        auditRepo.save(SettingAudit.builder()
                .scope("prompt")
                .key(key)
                .before(truncate(before))
                .after(truncate(after))
                .operatorId(u.operatorId())
                .operatorName(u.operatorName())
                .at(Instant.now())
                .build());
    }

    private static String truncate(String s) {
        if (s == null) {
            return null;
        }
        return s.length() > AUDIT_VALUE_MAX_LEN ? s.substring(0, AUDIT_VALUE_MAX_LEN) : s;
    }
}
