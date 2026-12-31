package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.agent.config.ModelProviderProperties;
import cn.mallcoo.ai.config.service.SystemSettingService;
import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.storage.document.SystemSetting;
import jakarta.servlet.http.HttpServletRequest;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * 全局系统设置 REST（任何运营可改，写 mc_setting_audit 审计）。
 *
 * <p>get 同时返回 Mongo 设置值与 yml 配置的可用供应商/模型清单，供前端下拉选择。
 */
@RestController
@RequestMapping("/api/system")
@RequiredArgsConstructor
public class SystemSettingController {

    private final SystemSettingService settingService;
    private final ModelProviderProperties providerProps;
    private final CurrentUserResolver resolver;

    @GetMapping("/settings")
    public ResponseEntity<Map<String, Object>> get() {
        SystemSetting s = settingService.get();
        Map<String, Object> body = new LinkedHashMap<>();
        body.put("defaultModel", s.getDefaultModel());
        body.put("temperature", s.getTemperature());
        body.put("maxLoopRounds", s.getMaxLoopRounds());
        body.put("queryTimeoutSec", s.getQueryTimeoutSec());
        body.put("providers", buildProviders(providerProps.getProviders()));
        return ResponseEntity.ok(body);
    }

    /**
     * 将供应商列表序列化为前端可消费的精简结构。
     * name 可能为 null（yml 未配），用 code 兜底以避免 Map.of 拒绝 null value。
     */
    private static List<Map<String, Object>> buildProviders(List<ModelProviderProperties.Provider> providers) {
        return providers.stream().map(p -> {
            Map<String, Object> m = new LinkedHashMap<>();
            m.put("code", p.getCode());
            m.put("name", p.getName() != null ? p.getName() : p.getCode());
            m.put("models", p.getModels());
            return m;
        }).toList();
    }

    @PutMapping("/settings")
    public ResponseEntity<SystemSetting> update(@RequestBody SystemSetting patch, HttpServletRequest req) {
        CurrentUser u = resolver.resolve(req);
        if (u == null) {
            return ResponseEntity.status(401).build();
        }
        // 审计由 SystemSettingService 内部按字段级 diff 写入
        return ResponseEntity.ok(settingService.save(patch, u.operatorId(), u.operatorName()));
    }
}
