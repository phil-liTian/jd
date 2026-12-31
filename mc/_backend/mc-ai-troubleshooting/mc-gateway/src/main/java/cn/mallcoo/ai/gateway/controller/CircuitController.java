package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.config.service.CircuitService;
import cn.mallcoo.ai.config.service.CircuitService.CircuitStatusResponse;
import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import jakarta.servlet.http.HttpServletRequest;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.Map;

@RestController
@RequestMapping("/api/system/circuit")
@RequiredArgsConstructor
public class CircuitController {

    private static final String MSG_PARAM_EMPTY = "参数不能为空";

    private final CircuitService circuitService;
    private final CurrentUserResolver resolver;

    @GetMapping("/status")
    public ResponseEntity<?> status(@RequestParam(required = false) String channelId,
                                    @RequestParam(required = false) String businessTag,
                                    @RequestParam(required = false) String toolType) {
        if (isBlank(channelId) || isBlank(businessTag) || isBlank(toolType)) {
            return ResponseEntity.badRequest().body(Map.of("message", MSG_PARAM_EMPTY));
        }
        CircuitStatusResponse resp = circuitService.getStatus(channelId.trim(), businessTag.trim(), toolType.trim());
        return ResponseEntity.ok(resp);
    }

    public record ResetRequest(String channelId, String businessTag, String toolType, String reason) {
    }

    @PostMapping("/reset")
    public ResponseEntity<?> reset(@RequestBody(required = false) ResetRequest req, HttpServletRequest httpReq) {
        if (req == null || isBlank(req.channelId) || isBlank(req.businessTag) || isBlank(req.toolType)) {
            return ResponseEntity.badRequest().body(Map.of("message", MSG_PARAM_EMPTY));
        }
        CurrentUser u = resolver.resolve(httpReq);
        if (u == null) {
            return ResponseEntity.status(401).build();
        }
        CircuitStatusResponse resp = circuitService.reset(
                req.channelId.trim(),
                req.businessTag.trim(),
                req.toolType.trim(),
                u.operatorId(),
                u.operatorName(),
                req.reason
        );
        return ResponseEntity.ok(resp);
    }

    private static boolean isBlank(String s) {
        return s == null || s.isBlank();
    }
}

