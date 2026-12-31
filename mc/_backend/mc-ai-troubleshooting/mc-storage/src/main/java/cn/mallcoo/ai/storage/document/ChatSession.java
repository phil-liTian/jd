package cn.mallcoo.ai.storage.document;

import lombok.*;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;

/** 会话表：一行 = 一次排障对话（主流 AI 应用设计） */
@Data @Builder @NoArgsConstructor @AllArgsConstructor
@Document("mc_chat_session")
public class ChatSession {

    @Id
    private String id;            // = taskId = requestId

    private String title;         // 会话标题（首条问题截断 50 字，可重命名）

    @Indexed
    private String operatorId;

    /** 运营人员姓名（CMSUserDTO.realName/name） */
    private String operatorName;

    private Long mallId;

    private FaultCategory faultCategory;
    private Integer confidenceScore;

    private String agentFeedback;   // good / bad
    private String feedbackReason;

    /** ongoing = 排障中；concluded = 已出结论 */
    private String status;

    private Instant createdAt;
    private Instant updatedAt;
}
