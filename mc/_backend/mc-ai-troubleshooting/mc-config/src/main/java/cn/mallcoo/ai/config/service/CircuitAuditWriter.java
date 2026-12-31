package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.storage.document.SettingAudit;
import cn.mallcoo.ai.storage.repository.SettingAuditRepository;
import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.springframework.stereotype.Component;

import java.time.Instant;
import java.util.LinkedHashMap;
import java.util.Map;

@Component
public class CircuitAuditWriter {

    private static final int AUDIT_VALUE_MAX_LEN = 4000;

    private final SettingAuditRepository auditRepository;
    private final ObjectMapper objectMapper;

    public CircuitAuditWriter(SettingAuditRepository auditRepository, ObjectMapper objectMapper) {
        this.auditRepository = auditRepository;
        this.objectMapper = objectMapper;
    }

    public void writeReset(String operatorId, String operatorName, String limitKey, String reason,
                           CircuitService.CircuitStatusResponse before,
                           CircuitService.CircuitStatusResponse after) {
        Instant now = Instant.now();
        auditRepository.save(SettingAudit.builder()
                .scope(CircuitService.CIRCUIT_SCOPE)
                .key(limitKey)
                .before(truncate(toJson(buildSnapshot(before, reason))))
                .after(truncate(toJson(buildSnapshot(after, reason))))
                .operatorId(operatorId)
                .operatorName(operatorName)
                .at(now)
                .build());
    }

    private Map<String, Object> buildSnapshot(CircuitService.CircuitStatusResponse status, String reason) {
        Map<String, Object> snap = new LinkedHashMap<>();
        snap.put("key", status.key());
        snap.put("channelId", status.channelId());
        snap.put("businessTag", status.businessTag());
        snap.put("toolType", status.toolType());
        snap.put("circuitState", status.circuitState());
        snap.put("failureCount", status.failureCount());
        snap.put("circuitOpenAt", status.circuitOpenAt());
        snap.put("lastFailureAt", status.lastFailureAt());
        snap.put("updatedAt", status.updatedAt());
        snap.put("reason", reason);
        return snap;
    }

    private String toJson(Object obj) {
        try {
            return objectMapper.writeValueAsString(obj);
        } catch (JsonProcessingException e) {
            return String.valueOf(obj);
        }
    }

    private static String truncate(String s) {
        if (s == null || s.length() <= AUDIT_VALUE_MAX_LEN) return s;
        return s.substring(0, AUDIT_VALUE_MAX_LEN);
    }
}

