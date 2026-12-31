package cn.mallcoo.ai.storage.document;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;

/**
 * 全局系统设置（单文档，id 固定 "global"）；字段空表示退回 properties 默认
 * Collection: mc_system_setting
 */
@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document("mc_system_setting")
public class SystemSetting {

    @Id
    private String id;                 // 固定 "global"

    /** "providerCode:modelName"，空退回 mallcoo.agent.model-name */
    private String defaultModel;

    /** 空=走供应商默认 temperature */
    private Double temperature;

    /** 空=退回 8 */
    private Integer maxLoopRounds;

    /** 空=退回 30（ParallelQueryDispatcher 超时秒） */
    private Integer queryTimeoutSec;

    private Instant updatedAt;

    private String updatedBy;
}
