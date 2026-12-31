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
@Document(collection = "mc_biz_operation_record")
@CompoundIndexes({
    @CompoundIndex(name = "idx_operator_time", def = "{'operatorId':1,'createdAt':-1}"),
    @CompoundIndex(name = "idx_biz_time",      def = "{'businessTags':1,'createdAt':-1}"),
    @CompoundIndex(name = "idx_category_time", def = "{'faultCategory':1,'createdAt':-1}"),
    @CompoundIndex(name = "idx_channel_time",  def = "{'channelId':1,'createdAt':-1}"),
    @CompoundIndex(name = "idx_status_conf",   def = "{'resolveStatus':1,'confidenceScore':-1}")
})
public class BizOperationRecord {

    @Id
    private String id;

    @Indexed
    private String sessionId;

    private String channelId;
    private String operatorId;
    /** 运营人员姓名（CMSUserDTO.realName/name），来源追溯 */
    private String operatorName;
    /** 租户商场 ID，来源追溯 */
    private Long mallId;

    @Indexed(unique = true)
    private String requestId;

    private String question;
    private List<String> businessTags;
    private Integer loopRounds;
    private Integer confidenceScore;

    /** 故障分类，见 {@link FaultCategory} */
    private FaultCategory faultCategory;

    private String conclusionText;

    /** 完整多轮对话历史，每条 {role, text, images?} */
    private List<java.util.Map<String, Object>> conversationHistory;

    /** pending / resolved / no_fault / manual_required */
    private String resolveStatus;

    /** good / bad / null */
    private String agentFeedback;
    private String feedbackReason;

    private Instant createdAt;
    private Instant updatedAt;
}
