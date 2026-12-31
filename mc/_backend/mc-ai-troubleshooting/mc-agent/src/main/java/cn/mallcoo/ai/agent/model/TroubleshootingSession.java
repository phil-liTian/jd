package cn.mallcoo.ai.agent.model;

import lombok.Builder;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/** 排障会话上下文，在 Redis 中持久化 */
@Data
@Builder
public class TroubleshootingSession {

    private String sessionId;
    private String channelId;
    private String operatorId;
    /** 运营人员姓名（CMSUserDTO.realName/name），来源追溯与持久化透传 */
    private String operatorName;
    private String requestId;

    private String originalQuestion;
    private List<String> businessTags;

    /** 首轮问题附带的图片 OSS URL（DB 存 URL，发送 LLM 时由后端下载转 Base64）*/
    @Builder.Default
    private List<String> firstImages = new ArrayList<>();

    /** 各子 Agent 已返回的观测数据（按 agentName:businessTag 为 key） */
    private Map<String, AgentObservation> observations;

    /** 运营补充回答（ask_user 参数收集用，不含多轮追问） */
    private List<UserSupplementAnswer> userAnswers;

    /** 多轮对话历史（user/assistant 交替），用于构建多轮 Msg 列表 */
    @Builder.Default
    private List<ConversationTurn> conversationHistory = new ArrayList<>();

    private int loopRound;
    private int maxLoopRounds;

    private String mpSession;
    private String modelName;
    /** 项目ID，运营登录时填写，自动注入所有工具请求 */
    private Long mallId;
    /** 临时授权 Token（如有独立接口 Token） */
    private String mallToken;
    /**
     * 持久化目标 ChatSession 的 id。
     * 默认 = requestId（新建对话）；续聊历史时 = 历史 ChatSession.id，
     * 消息和元数据写入该会话而非新建。
     */
    private String chatSessionId;

    @Data
    @Builder
    public static class UserSupplementAnswer {
        private String question;
        private String answer;
        private int round;
    }

    @Data
    @Builder
    public static class ConversationTurn {
        private String role;          // "user" | "assistant"
        private String text;
        @Builder.Default
        private List<String> images = new ArrayList<>();  // OSS URLs，可为空
    }
}
