package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.storage.document.ToolRateLimit;
import cn.mallcoo.ai.storage.repository.ToolRateLimitRepository;
import org.springframework.stereotype.Service;

import java.time.Instant;
import java.util.Optional;

@Service
public class CircuitService {

    public static final String CIRCUIT_SCOPE = "circuit";

    public static final String STATE_CLOSED = "CLOSED";
    public static final String STATE_OPEN = "OPEN";
    public static final String STATE_HALF_OPEN = "HALF_OPEN";

    private final ToolRateLimitRepository toolRateLimitRepository;
    private final CircuitAuditWriter circuitAuditWriter;

    public CircuitService(ToolRateLimitRepository toolRateLimitRepository, CircuitAuditWriter circuitAuditWriter) {
        this.toolRateLimitRepository = toolRateLimitRepository;
        this.circuitAuditWriter = circuitAuditWriter;
    }

    public CircuitStatusResponse getStatus(String channelId, String businessTag, String toolType) {
        String key = buildKey(channelId, businessTag, toolType);
        Optional<ToolRateLimit> opt = toolRateLimitRepository.findByKey(key);
        if (opt.isEmpty()) {
            return CircuitStatusResponse.notExists(key, channelId, businessTag, toolType, null);
        }
        return CircuitStatusResponse.from(opt.get(), null);
    }

    public CircuitStatusResponse reset(String channelId, String businessTag, String toolType,
                                       String operatorId, String operatorName, String reason) {
        String key = buildKey(channelId, businessTag, toolType);
        Optional<ToolRateLimit> opt = toolRateLimitRepository.findByKey(key);
        if (opt.isEmpty()) {
            return CircuitStatusResponse.notExists(key, channelId, businessTag, toolType, "无熔断记录，无需恢复");
        }

        ToolRateLimit beforeEntity = opt.get();
        CircuitStatusResponse before = CircuitStatusResponse.from(beforeEntity, null);

        Instant now = Instant.now();
        beforeEntity.setFailureCount(0);
        beforeEntity.setCircuitState(STATE_CLOSED);
        beforeEntity.setCircuitOpenAt(null);
        beforeEntity.setUpdatedAt(now);

        ToolRateLimit saved = toolRateLimitRepository.save(beforeEntity);
        CircuitStatusResponse after = CircuitStatusResponse.from(saved, "已恢复，可重试");

        if (circuitAuditWriter != null) {
            circuitAuditWriter.writeReset(operatorId, operatorName, key, reason, before, after);
        }
        return after;
    }

    public static String buildKey(String channelId, String businessTag, String toolType) {
        return channelId + ":" + businessTag + ":" + toolType;
    }

    public record CircuitStatusResponse(
            boolean exists,
            String key,
            String channelId,
            String businessTag,
            String toolType,
            String circuitState,
            Integer failureCount,
            Instant circuitOpenAt,
            Instant lastFailureAt,
            Instant updatedAt,
            String message
    ) {
        private static CircuitStatusResponse from(ToolRateLimit e, String message) {
            return new CircuitStatusResponse(
                    true,
                    e.getKey(),
                    e.getChannelId(),
                    e.getBusinessTag(),
                    e.getToolType(),
                    e.getCircuitState(),
                    e.getFailureCount(),
                    e.getCircuitOpenAt(),
                    e.getLastFailureAt(),
                    e.getUpdatedAt(),
                    message
            );
        }

        private static CircuitStatusResponse notExists(
                String key, String channelId, String businessTag, String toolType, String message) {
            return new CircuitStatusResponse(
                    false,
                    key,
                    channelId,
                    businessTag,
                    toolType,
                    STATE_CLOSED,
                    0,
                    null,
                    null,
                    null,
                    message
            );
        }
    }
}
