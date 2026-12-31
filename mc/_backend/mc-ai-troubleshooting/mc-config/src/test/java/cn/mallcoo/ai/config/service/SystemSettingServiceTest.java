package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.storage.document.SettingAudit;
import cn.mallcoo.ai.storage.document.SystemSetting;
import cn.mallcoo.ai.storage.repository.SettingAuditRepository;
import cn.mallcoo.ai.storage.repository.SystemSettingRepository;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;

import java.util.Optional;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

/**
 * SystemSettingService 单测：覆盖 properties 兜底与字段级 diff 审计。
 * 不启动 Spring 容器，纯 Mockito mock repository 层。
 */
class SystemSettingServiceTest {

    private final SystemSettingRepository repo = mock(SystemSettingRepository.class);
    private final SettingAuditRepository audit = mock(SettingAuditRepository.class);
    private final SystemSettingService svc = new SystemSettingService(repo, audit,
            "deepseek:deepseek-chat", 8, 30);

    @Test
    void get_文档不存在时退回properties默认() {
        when(repo.findById("global")).thenReturn(Optional.empty());
        SystemSetting s = svc.get();
        assertEquals("deepseek:deepseek-chat", s.getDefaultModel());
        assertEquals(8, s.getMaxLoopRounds());
        assertEquals(30, s.getQueryTimeoutSec());
        assertNull(s.getTemperature());
    }

    @Test
    void save_仅变更字段写审计() {
        SystemSetting existing = SystemSetting.builder().id("global")
                .defaultModel("deepseek:deepseek-chat").maxLoopRounds(8).queryTimeoutSec(30)
                .temperature(null).build();
        when(repo.findById("global")).thenReturn(Optional.of(existing));

        SystemSetting patch = SystemSetting.builder()
                .defaultModel("deepseek:deepseek-chat")   // 未变
                .temperature(0.7)                          // 变更
                .maxLoopRounds(8)                          // 未变
                .queryTimeoutSec(60)                       // 变更
                .build();
        svc.save(patch, "u1", "张三");

        ArgumentCaptor<SettingAudit> cap = ArgumentCaptor.forClass(SettingAudit.class);
        verify(audit, times(2)).save(cap.capture());
        assertTrue(cap.getAllValues().stream().anyMatch(a -> "temperature".equals(a.getKey())));
        assertTrue(cap.getAllValues().stream().anyMatch(a -> "queryTimeoutSec".equals(a.getKey())));
    }

    @Test
    void save_null字段清除旧值并写审计() {
        // 旧值非空，patch 显式传 null → 应清除（写 null）并记一条审计
        SystemSetting existing = SystemSetting.builder().id("global")
                .defaultModel("deepseek:deepseek-chat").temperature(0.7)
                .maxLoopRounds(8).queryTimeoutSec(30).build();
        when(repo.findById("global")).thenReturn(Optional.of(existing));
        when(repo.save(any())).thenAnswer(inv -> inv.getArgument(0));

        SystemSetting patch = SystemSetting.builder()
                .defaultModel(null)      // 清除模型 → 退回 properties 默认
                .temperature(null)       // 清除温度 → 走供应商默认
                .maxLoopRounds(8)
                .queryTimeoutSec(30)
                .build();
        SystemSetting saved = svc.save(patch, "u1", "张三");

        // 两个字段被清除为 null
        assertNull(saved.getDefaultModel());
        assertNull(saved.getTemperature());
        // 两条审计（非 null → null 视为变更）
        verify(audit, times(2)).save(any());
    }
}
