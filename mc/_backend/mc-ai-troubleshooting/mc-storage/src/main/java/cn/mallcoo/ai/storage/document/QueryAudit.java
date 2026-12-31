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
@Document(collection = "mc_query_audit")
@CompoundIndexes({
    @CompoundIndex(name = "idx_session_time",       def = "{'sessionId':1,'createdAt':-1}"),
    @CompoundIndex(name = "idx_channel_tool_time",  def = "{'channelId':1,'toolType':1,'createdAt':-1}"),
    @CompoundIndex(name = "idx_biz_tool_time",      def = "{'businessTag':1,'toolType':1,'createdAt':-1}"),
    @CompoundIndex(name = "idx_status_time",        def = "{'statusCode':1,'createdAt':-1}")
})
public class QueryAudit {

    @Id
    private String id;

    @Indexed
    private String requestId;

    private String sessionId;
    private String channelId;

    /** biz_log / trace / operate_log / server_log / central_log / dify_doc */
    private String toolType;

    private String businessTag;
    private List<String> serviceNames;
    private Instant timeWindowStart;
    private Instant timeWindowEnd;

    /** 调用方 mallId（来自登录 session） */
    private Long mallId;
    /** 发起排障的运营人员 ID（CMSUserDTO.id） */
    private String operatorId;
    /** 运营人员姓名 */
    private String operatorName;
    /** 查询参数：用户 ID */
    private String userId;
    /** 查询参数：手机号（已脱敏存储） */
    private String mobile;

    /** 入参快照（JSON），记录 userId/mobile/timeWindow 等关键查询条件 */
    private String requestParams;

    /** 出参快照（JSON），记录前几条结果条目或错误摘要，供审计回溯 */
    private String responseSnapshot;

    /** success / no_data / blocked / timeout / circuit_open / error */
    private String statusCode;

    private String blockReason;
    private Integer resultCount;
    private Boolean hasMore;
    private Long durationMs;
    private String errorMessage;

    /** TTL: 90 天后自动删除 */
    @Indexed(expireAfterSeconds = 7776000)
    private Instant createdAt;
}
