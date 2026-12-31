package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.storage.document.SettingAudit;
import cn.mallcoo.ai.storage.document.SystemSetting;
import cn.mallcoo.ai.storage.repository.SettingAuditRepository;
import cn.mallcoo.ai.storage.repository.SystemSettingRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.time.Instant;
import java.util.Objects;

/**
 * 全局系统设置读写。
 * - get(): Mongo 缺文档/缺字段时退回 @Value 默认
 * - save(): 字段级 before/after diff，仅变更字段写 mc_setting_audit
 *
 * 单文档约束：id 固定 "global"，不允许多份文档，故 save 时强制覆写 id。
 */
@Slf4j
@Service
public class SystemSettingService {

    /** 单文档 id：全局设置唯一文档 */
    private static final String SETTING_ID = "global";
    /** 审计流水 scope 标识，区分系统设置变更与提示词变更 */
    private static final String AUDIT_SCOPE = "system_setting";
    /** 审计字段值最大长度，防止超长 JSON 撑爆文档 */
    private static final int AUDIT_VALUE_MAX_LEN = 4000;

    private final SystemSettingRepository repo;
    private final SettingAuditRepository auditRepo;
    private final String defaultModelName;
    private final int defaultMaxLoopRounds;
    private final int defaultQueryTimeoutSec;

    public SystemSettingService(SystemSettingRepository repo, SettingAuditRepository auditRepo,
                                @Value("${mallcoo.agent.model-name:}") String defaultModelName,
                                @Value("${mallcoo.agent.max-loop-rounds:8}") int defaultMaxLoopRounds,
                                @Value("${mallcoo.tools.query-timeout-sec:30}") int defaultQueryTimeoutSec) {
        this.repo = repo;
        this.auditRepo = auditRepo;
        this.defaultModelName = defaultModelName;
        this.defaultMaxLoopRounds = defaultMaxLoopRounds;
        this.defaultQueryTimeoutSec = defaultQueryTimeoutSec;
    }

    /**
     * 取当前设置；Mongo 缺失/字段空时用 properties 兜底，temperature 除外（可空=走供应商默认）。
     * 不写回文档——兜底仅作用于返回值，避免无操作人的隐式写入。
     */
    public SystemSetting get() {
        SystemSetting s = repo.findById(SETTING_ID).orElseGet(SystemSetting::new);
        if (s.getDefaultModel() == null) s.setDefaultModel(defaultModelName);
        if (s.getMaxLoopRounds() == null) s.setMaxLoopRounds(defaultMaxLoopRounds);
        if (s.getQueryTimeoutSec() == null) s.setQueryTimeoutSec(defaultQueryTimeoutSec);
        return s;
    }

    /**
     * 保存 patch：所有字段均参与覆盖（null 视为「显式清除」，落库后 get() 会退回 properties 默认）。
     * 字段级 before/after diff，仅变更字段写 mc_setting_audit。返回落库后的最新文档。
     *
     * 注意：调用方须发送完整字段——未发送的字段反序列化为 null，会被当作清除。
     * 当前唯一调用方 SystemSettingController 总是发送全部 4 个字段，语义安全。
     */
    public SystemSetting save(SystemSetting patch, String operatorId, String operatorName) {
        // 缺文档时以 id=global 起步，避免首次保存丢 id
        SystemSetting current = repo.findById(SETTING_ID)
                .orElseGet(() -> SystemSetting.builder().id(SETTING_ID).build());
        Instant now = Instant.now();

        // 先 diff 再覆盖：before 取旧值，after 取 patch 新值（含 null=清除）
        diffAndAudit("defaultModel", current.getDefaultModel(), patch.getDefaultModel(), operatorId, operatorName, now);
        diffAndAudit("temperature", current.getTemperature(), patch.getTemperature(), operatorId, operatorName, now);
        diffAndAudit("maxLoopRounds", current.getMaxLoopRounds(), patch.getMaxLoopRounds(), operatorId, operatorName, now);
        diffAndAudit("queryTimeoutSec", current.getQueryTimeoutSec(), patch.getQueryTimeoutSec(), operatorId, operatorName, now);

        // 全字段覆写（null 也写入=清除，让 get() 退回 properties 默认）
        current.setDefaultModel(patch.getDefaultModel());
        current.setTemperature(patch.getTemperature());
        current.setMaxLoopRounds(patch.getMaxLoopRounds());
        current.setQueryTimeoutSec(patch.getQueryTimeoutSec());

        current.setId(SETTING_ID);
        current.setUpdatedAt(now);
        current.setUpdatedBy(operatorId);
        return repo.save(current);
    }

    /** 单字段 diff：值未变（含 null==null）跳过；否则写一条审计流水。null 与非 null 互转视为变更 */
    private void diffAndAudit(String key, Object before, Object after, String operatorId, String operatorName, Instant now) {
        if (Objects.equals(before, after)) return;       // 未变更（含双 null）
        auditRepo.save(SettingAudit.builder()
                .scope(AUDIT_SCOPE)
                .key(key)
                .before(truncate(before == null ? null : String.valueOf(before)))
                .after(truncate(after == null ? null : String.valueOf(after)))
                .operatorId(operatorId)
                .operatorName(operatorName)
                .at(now)
                .build());
    }

    /** 审计值超长截断，防止撑爆 mc_setting_audit 文档 */
    private static String truncate(String s) {
        if (s == null) return null;
        return s.length() > AUDIT_VALUE_MAX_LEN ? s.substring(0, AUDIT_VALUE_MAX_LEN) : s;
    }
}
