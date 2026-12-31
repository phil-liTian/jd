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

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document(collection = "mc_tool_rate_limit")
@CompoundIndexes({
    @CompoundIndex(name = "idx_circuit_open", def = "{'circuitState':1,'circuitOpenAt':1}")
})
public class ToolRateLimit {

    @Id
    private String id;

    /** "channelId:businessTag:toolType" */
    @Indexed(unique = true)
    private String key;

    private String channelId;
    private String businessTag;
    private String toolType;

    @Builder.Default
    private Integer failureCount = 0;

    /** CLOSED / OPEN / HALF_OPEN */
    @Builder.Default
    private String circuitState = "CLOSED";

    private Instant circuitOpenAt;
    private Instant lastFailureAt;

    /** TTL: 1 小时后自动清理 */
    @Indexed(expireAfterSeconds = 3600)
    private Instant updatedAt;
}
