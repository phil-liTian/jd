package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.agent.config.ModelProviderProperties;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;
import java.util.Map;

/**
 * 模型供应商配置接口。
 * 供前端拉取可选模型列表做下拉选择。只暴露 code/name/models，绝不返回 apiKey/baseUrl。
 */
@RestController
@RequestMapping("/api/model-providers")
@RequiredArgsConstructor
public class ModelProviderController {

    private final ModelProviderProperties props;

    @GetMapping
    public ResponseEntity<Map<String, Object>> list() {
        List<Map<String, Object>> items = props.getProviders().stream()
                .map(p -> Map.<String, Object>of(
                        "code", p.getCode(),
                        "name", p.getName(),
                        "models", p.getModels()))
                .toList();
        return ResponseEntity.ok(Map.of(
                "default", props.getModelName(),
                "providers", items));
    }
}
