package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.config.service.BusinessConfigService;
import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.storage.document.BusinessConfig;
import cn.mallcoo.ai.storage.repository.BusinessConfigRepository;
import jakarta.servlet.http.HttpServletRequest;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.Instant;
import java.util.List;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/config/business")
@RequiredArgsConstructor
public class BusinessConfigController {

    private final BusinessConfigService configService;
    private final BusinessConfigRepository configRepository;
    private final CurrentUserResolver currentUserResolver;

    @GetMapping
    public ResponseEntity<Map<String, Object>> listAll() {
        // 返回所有业务（含已禁用），供配置页面管理；detect 排障仍用 getAllEnabled
        List<BusinessConfig> all = configService.getAll();
        return ResponseEntity.ok(Map.of("total", all.size(), "items", all));
    }

    /**
     * 轻量列表：只返回已启用（isEnabled=true）业务的 {businessCode, businessName}，
     * 供前端业务下拉选择器使用，避免把完整配置（含子配置/规则原文）下发到选择器。
     */
    @GetMapping("/enabled")
    public ResponseEntity<List<Map<String, String>>> listEnabled() {
        List<Map<String, String>> items = configService.getAllEnabled().stream()
                .map(c -> {
                    java.util.Map<String, String> m = new java.util.LinkedHashMap<>();
                    m.put("businessCode", c.getBusinessCode());
                    m.put("businessName", c.getBusinessName() != null ? c.getBusinessName() : c.getBusinessCode());
                    return m;
                })
                .toList();
        return ResponseEntity.ok(items);
    }

    @PostMapping
    public ResponseEntity<?> create(@RequestBody BusinessConfig config, HttpServletRequest req) {
        CurrentUser user = currentUserResolver.resolve(req);
        if (user == null) return ResponseEntity.status(401).body(Map.of("error", "未登录"));
        if (config.getBusinessCode() == null || config.getBusinessCode().isBlank()) {
            return ResponseEntity.badRequest().body(Map.of("error", "businessCode 不能为空"));
        }
        if (configRepository.findByBusinessCode(config.getBusinessCode()).isPresent()) {
            return ResponseEntity.status(HttpStatus.CONFLICT)
                    .body(Map.of("error", "业务配置已存在: " + config.getBusinessCode()));
        }
        // 开启标准插件时校验必填配置
        String pluginError = validatePlugins(config);
        if (pluginError != null) return ResponseEntity.badRequest().body(Map.of("error", pluginError));
        // 写入创建人/修改人（新建时两者相同）
        config.setCreatorId(user.operatorId());
        config.setCreatorName(user.operatorName());
        config.setUpdaterId(user.operatorId());
        config.setUpdaterName(user.operatorName());
        config.setCreatedAt(Instant.now());
        config.setUpdatedAt(Instant.now());
        BusinessConfig saved = configService.save(config);
        return ResponseEntity.status(HttpStatus.CREATED).body(saved);
    }

    @PutMapping("/{businessTag}")
    public ResponseEntity<?> update(@PathVariable String businessTag,
                                    @RequestBody BusinessConfig patch,
                                    HttpServletRequest req) {
        CurrentUser user = currentUserResolver.resolve(req);
        if (user == null) return ResponseEntity.status(401).body(Map.of("error", "未登录"));
        Optional<BusinessConfig> existing = configRepository.findByBusinessCode(businessTag);
        if (existing.isEmpty()) return ResponseEntity.notFound().build();

        BusinessConfig current = existing.get();
        // Merge: only overwrite non-null fields from patch
        if (patch.getBusinessName() != null)        current.setBusinessName(patch.getBusinessName());
        if (patch.getBusinessDescription() != null) current.setBusinessDescription(patch.getBusinessDescription());
        if (patch.getKeywords() != null)            current.setKeywords(patch.getKeywords());
        if (patch.getBizLogConfig() != null)        current.setBizLogConfig(patch.getBizLogConfig());
        if (patch.getTraceConfig() != null)         current.setTraceConfig(patch.getTraceConfig());
        if (patch.getCentralLogConfig() != null)    current.setCentralLogConfig(patch.getCentralLogConfig());
        if (patch.getOperateLogConfig() != null)    current.setOperateLogConfig(patch.getOperateLogConfig());
        if (patch.getBusinessRulesMd() != null)     current.setBusinessRulesMd(patch.getBusinessRulesMd());
        if (patch.getDifyDatasetId() != null)       current.setDifyDatasetId(patch.getDifyDatasetId());
        if (patch.getPromptOverrides() != null)     current.setPromptOverrides(patch.getPromptOverrides());
        if (patch.getIsEnabled() != null)           current.setIsEnabled(patch.getIsEnabled());
        // 仅更新修改人，不覆盖创建人
        current.setUpdaterId(user.operatorId());
        current.setUpdaterName(user.operatorName());
        current.setUpdatedAt(Instant.now());

        // 开启标准插件时校验必填配置（merge 后基于 current 整体校验，防止 patch 只传开关未传依赖配置）
        String pluginError = validatePlugins(current);
        if (pluginError != null) return ResponseEntity.badRequest().body(Map.of("error", pluginError));

        BusinessConfig saved = configService.save(current);
        return ResponseEntity.ok(saved);
    }

    @DeleteMapping("/{businessTag}")
    public ResponseEntity<Map<String, Object>> disable(@PathVariable String businessTag, HttpServletRequest req) {
        CurrentUser user = currentUserResolver.resolve(req);
        if (user == null) return ResponseEntity.status(401).body(Map.of("error", "未登录"));
        Optional<BusinessConfig> existing = configRepository.findByBusinessCode(businessTag);
        if (existing.isEmpty()) return ResponseEntity.notFound().build();

        BusinessConfig config = existing.get();
        config.setIsEnabled(false);
        config.setUpdaterId(user.operatorId());
        config.setUpdaterName(user.operatorName());
        config.setUpdatedAt(Instant.now());
        configService.save(config);
        return ResponseEntity.ok(Map.of("success", true, "businessTag", businessTag, "enabled", false));
    }

    /**
     * 开启标准插件时校验必填配置；返回 null 表示通过，非 null 为错误信息。
     * 各插件开启时必须补全其赖以工作的核心配置，否则调度层拦截后查不到数据。
     */
    private String validatePlugins(BusinessConfig c) {
        if (c.getBizLogConfig() != null && Boolean.TRUE.equals(c.getBizLogConfig().getEnabled())) {
            if (isBlank(c.getBizLogConfig().getBizName()) || isBlank(c.getBizLogConfig().getIndexPattern())) {
                return "启用业务日志时必须填写 bizName 和 indexPattern";
            }
        }
        if (c.getTraceConfig() != null && Boolean.TRUE.equals(c.getTraceConfig().getEnabled())) {
            if (c.getTraceConfig().getServices() == null || c.getTraceConfig().getServices().isEmpty()) {
                return "启用链路追踪时必须至少配置一个链路服务系统（traceConfig.services）";
            }
        }
        if (c.getCentralLogConfig() != null && Boolean.TRUE.equals(c.getCentralLogConfig().getEnabled())) {
            if (c.getCentralLogConfig().getServices() == null || c.getCentralLogConfig().getServices().isEmpty()) {
                return "启用集中式日志时必须至少配置一个 appName 系统（centralLogConfig.services）";
            }
        }
        if (c.getOperateLogConfig() != null && Boolean.TRUE.equals(c.getOperateLogConfig().getEnabled())) {
            String bizId = c.getOperateLogConfig().getBizId();
            if (isBlank(bizId)) {
                return "启用操作日志时必须填写业务ID（bizId）";
            }
            // 下游契约 GetLatestAndAdjacentLogRequest.bzTypeId 为 Integer，
            // 非数字值（如误填业务名 "user"）会导致下游反序列化失败，保存时直接拒绝
            if (!bizId.matches("\\d+")) {
                return "操作日志业务ID（bizId）必须为数字（操作日志平台分配的业务ID），当前值: " + bizId;
            }
        }
        return null;
    }

    private boolean isBlank(String s) { return s == null || s.isBlank(); }

    @PostMapping("/detect")
    public ResponseEntity<Map<String, Object>> detect(@RequestBody Map<String, String> body) {
        String question = body.get("question");
        if (question == null || question.isBlank()) {
            return ResponseEntity.badRequest().body(Map.of("error", "question 不能为空"));
        }
        List<String> tags = configService.detectBusinessTags(question);

        // Build matched keywords per tag
        java.util.Map<String, List<String>> matchedKeywords = new java.util.LinkedHashMap<>();
        List<BusinessConfig> configs = configService.getAllEnabled();
        String lower = question.toLowerCase();
        for (BusinessConfig cfg : configs) {
            if (!tags.contains(cfg.getBusinessCode())) continue;
            List<String> matched = cfg.getKeywords().stream()
                    .filter(kw -> lower.contains(kw.toLowerCase()))
                    .toList();
            matchedKeywords.put(cfg.getBusinessCode(), matched);
        }
        return ResponseEntity.ok(Map.of(
                "question", question,
                "detectedTags", tags,
                "matchedKeywords", matchedKeywords));
    }
}
