package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.storage.document.ToolRateLimit;
import cn.mallcoo.ai.storage.repository.ToolRateLimitRepository;
import org.junit.jupiter.api.Test;

import java.time.Instant;
import java.util.Optional;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.*;

/**
 * CircuitService 单测：覆盖 status/reset 的幂等与回写字段。
 * 不启动 Spring 容器，纯 Mockito mock repository 层。
 */
class CircuitServiceTest {

    private final ToolRateLimitRepository repo = mock(ToolRateLimitRepository.class);

    @Test
    void status_不存在记录时exists为false() {
        when(repo.findByKey("ch1:park:biz_log")).thenReturn(Optional.empty());
        CircuitService svc = new CircuitService(repo, null);

        CircuitService.CircuitStatusResponse status = svc.getStatus("ch1", "park", "biz_log");
        assertFalse(status.exists());
        assertEquals("ch1:park:biz_log", status.key());
    }

    @Test
    void reset_不存在记录时幂等成功() {
        when(repo.findByKey("ch1:park:biz_log")).thenReturn(Optional.empty());
        CircuitService svc = new CircuitService(repo, null);

        CircuitService.CircuitStatusResponse r = svc.reset("ch1", "park", "biz_log", "u1", "张三", "人工恢复");
        assertFalse(r.exists());
        assertTrue(r.message().contains("无熔断记录"));
        verify(repo, never()).save(any());
    }

    @Test
    void reset_存在记录时open到closed并清零() {
        ToolRateLimit existing = ToolRateLimit.builder()
                .key("ch1:park:biz_log")
                .channelId("ch1")
                .businessTag("park")
                .toolType("biz_log")
                .failureCount(12)
                .circuitState(CircuitService.STATE_OPEN)
                .circuitOpenAt(Instant.parse("2026-07-09T12:00:00Z"))
                .lastFailureAt(Instant.parse("2026-07-09T12:00:10Z"))
                .updatedAt(Instant.parse("2026-07-09T12:00:20Z"))
                .build();

        when(repo.findByKey("ch1:park:biz_log")).thenReturn(Optional.of(existing));
        when(repo.save(any())).thenAnswer(inv -> inv.getArgument(0));

        CircuitService svc = new CircuitService(repo, null);
        CircuitService.CircuitStatusResponse r = svc.reset("ch1", "park", "biz_log", "u1", "张三", "人工恢复");

        assertTrue(r.exists());
        assertEquals(CircuitService.STATE_CLOSED, r.circuitState());
        assertEquals(0, r.failureCount());
        assertNull(r.circuitOpenAt());
    }
}

