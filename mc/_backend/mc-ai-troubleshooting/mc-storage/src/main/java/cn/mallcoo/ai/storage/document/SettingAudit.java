package cn.mallcoo.ai.storage.document;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;

/**
 * 系统设置/提示词变更审计流水，只增不删
 * Collection: mc_setting_audit
 */
@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document("mc_setting_audit")
public class SettingAudit {

    @Id
    private String id;

    /** "system_setting" | "prompt" */
    private String scope;

    /** "defaultModel" / "temperature" / "master_system_default" 等 */
    private String key;

    /** JSON 序列化旧值，截断 4000 字符 */
    private String before;

    /** JSON 序列化新值，截断 4000 字符 */
    private String after;

    private String operatorId;

    private String operatorName;

    private Instant at;
}
