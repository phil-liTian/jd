package cn.mallcoo.ai.storage.document;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.*;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;
import java.util.List;

/** 消息表：一行 = 一条消息（主流 AI 应用设计） */
@Data @Builder @NoArgsConstructor @AllArgsConstructor
@Document("mc_chat_message")
public class ChatMessage {

    @Id
    private String id;

    @Indexed
    private String sessionId;   // 关联 mc_chat_session._id

    /** 归属运营人员 ID（CMSUserDTO.id），冗余写入便于审计与隔离 */
    private String operatorId;
    private String operatorName;
    private Long mallId;

    /** user | assistant */
    private String role;

    private String text;

    private List<String> images;

    /** 消息序号，用于排序（从 0 开始） */
    private Integer seq;

    /** 是否是结论性消息（assistant 结论时为 true） */
    @JsonProperty("isConclusion")
    private boolean isConclusion;
    private FaultCategory faultCategory;
    private Integer confidenceScore;
    /** BizOperationRecord._id，用于历史消息的反馈功能 */
    private String operationRecordId;

    private Instant createdAt;
}
