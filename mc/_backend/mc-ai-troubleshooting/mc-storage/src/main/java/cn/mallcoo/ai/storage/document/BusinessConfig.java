package cn.mallcoo.ai.storage.document;

import lombok.Data;
import lombok.Builder;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.index.CompoundIndex;
import org.springframework.data.mongodb.core.index.CompoundIndexes;
import org.springframework.data.mongodb.core.index.Indexed;

import java.time.Instant;
import java.util.List;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document(collection = "mc_business_config")
@CompoundIndexes({
    @CompoundIndex(name = "idx_enabled_code", def = "{'isEnabled':1,'businessCode':1}"),
    @CompoundIndex(name = "idx_version",      def = "{'configVersion':1}")
})
public class BusinessConfig {

    @Id
    private String id;

    @Indexed(unique = true)
    private String businessCode;

    private String businessName;

    private String businessDescription;

    /** 业务规则 md 内容，按 [BUSINESS:xxx] 分段，注入 Master */
    private String businessRulesMd;

    private List<String> keywords;

    /** Dify 知识库 ID（可选） */
    private String difyDatasetId;

    /** 业务日志专属配置（bizName + indexPattern），URL 全局固定不存此处 */
    private BizLogConfig bizLogConfig;

    /** 链路追踪标准插件配置（开关 + 该业务涉及的系统列表） */
    private TraceConfig traceConfig;

    /** 集中式日志（ELK）标准插件配置（开关 + 该业务涉及的 appName 列表） */
    private CentralLogConfig centralLogConfig;

    /** 人工操作日志标准插件配置（开关 + 业务ID）；为 null 表示未配置，默认关闭 */
    private OperateLogConfig operateLogConfig;

    /** 提示词页面可配置覆盖 */
    private PromptOverrides promptOverrides;

    @Builder.Default
    private Boolean isEnabled = true;

    @Builder.Default
    private Integer configVersion = 1;

    /** 创建人 ID（CMSUserDTO.id） */
    private String creatorId;
    private String creatorName;
    /** 最近修改人 ID */
    private String updaterId;
    private String updaterName;

    private Instant createdAt;
    private Instant updatedAt;

    @Data
    @Builder
    @NoArgsConstructor
    @AllArgsConstructor
    public static class BizLogConfig {
        /** 业务日志标准插件总开关，默认关闭；置 true 才允许 dispatch 调用 biz_log */
        @Builder.Default
        private Boolean enabled = false;
        /** ES 业务名，如 "coupon" / "paycenter" / "消费积分"（标准接口使用） */
        private String bizName;
        /** ES 索引模式，如 "prod-biz-log-*coupon*"（标准接口使用） */
        private String indexPattern;
    }

    @Data
    @Builder
    @NoArgsConstructor
    @AllArgsConstructor
    public static class TraceConfig {
        /** 链路追踪标准插件总开关，默认关闭；置 true 才允许 dispatch 调用 trace */
        @Builder.Default
        private Boolean enabled = false;
        /** 该业务涉及的链路系统列表（供 trace 查询按 systemId 过滤） */
        private List<ServiceInfo> services;
    }

    @Data
    @Builder
    @NoArgsConstructor
    @AllArgsConstructor
    public static class ServiceInfo {
        /** 系统ID，用于链路追踪过滤，如 "park.service.mallcoo.cn" */
        private String systemId;
        /** 系统职责说明，供 LLM 理解应在何种场景下关注该系统 */
        private String description;
    }

    @Data
    @Builder
    @NoArgsConstructor
    @AllArgsConstructor
    public static class CentralLogService {
        /** ELK 中的 appName（日志配置名称），如 "coupon-service" */
        private String appName;
        /** 系统职责说明，供 LLM 理解应在何种场景下关注该系统 */
        private String description;
    }

    /** 集中式日志（ELK）标准插件配置 */
    @Data
    @Builder
    @NoArgsConstructor
    @AllArgsConstructor
    public static class CentralLogConfig {
        /** ELK 日志标准插件总开关，默认关闭；置 true 才允许 dispatch 调用 central_log */
        @Builder.Default
        private Boolean enabled = false;
        /** 该业务涉及的系统 appName 列表（供 AI 检索日志时指定来源） */
        private List<CentralLogService> services;
    }

    /** 人工操作日志标准插件配置 */
    @Data
    @Builder
    @NoArgsConstructor
    @AllArgsConstructor
    public static class OperateLogConfig {
        /** 操作日志标准插件总开关，默认关闭；置 true 才允许 dispatch 调用 operate_log */
        @Builder.Default
        private Boolean enabled = false;
        /** 操作日志接口的业务标识（module 参数）；为 null 则回退使用 businessCode */
        private String bizId;
    }

    @Data
    @Builder
    @NoArgsConstructor
    @AllArgsConstructor
    public static class PromptOverrides {
        /** 追加到 Master System Prompt 的业务专属指令 */
        private String systemPromptSuffix;
    }
}
