package cn.mallcoo.ai.agent.session;

import cn.mallcoo.ai.agent.classifier.BusinessTagClassifier;
import cn.mallcoo.ai.agent.model.TroubleshootingSession;
import cn.mallcoo.ai.storage.redis.SessionLockService;
import cn.mallcoo.ai.storage.redis.IdempotencyService;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Component;

import java.time.Duration;
import java.util.*;

/**
 * 会话工厂：按 channelId:sessionId 创建/恢复 TroubleshootingSession。
 * Session 状态序列化到 Redis，支持 ask_user 挂起后恢复。
 */
@Slf4j
@Component
@RequiredArgsConstructor
public class SessionFactory {

    private static final String SESSION_KEY_PREFIX = "mc:session:data:";
    private static final Duration SESSION_TTL = Duration.ofMinutes(30);

    @Value("${mallcoo.agent.max-loop-rounds:8}")
    private int maxLoopRounds;

    private final BusinessTagClassifier tagClassifier;
    private final SessionLockService lockService;
    private final IdempotencyService idempotencyService;
    private final StringRedisTemplate redisTemplate;
    private final ObjectMapper objectMapper;

    /**
     * 创建新会话（首次问题提交）。
     * 业务 tag 由 LLM 多意图分类，失败时降级为关键词匹配。
     * firstImages 为首轮问题附带的图片 OSS URL，存 session 供首轮构建 LLM 消息时使用。
     */
    public TroubleshootingSession createSession(String channelId, String sessionId,
                                                 String operatorId, String operatorName, String requestId,
                                                 String question, String mpSession,
                                                 String modelName, Long mallId, String mallToken,
                                                 List<String> firstImages) {
        List<String> businessTags = tagClassifier.classify(question);

        TroubleshootingSession session = TroubleshootingSession.builder()
                .sessionId(channelId + ":" + sessionId)
                .channelId(channelId)
                .operatorId(operatorId)
                .operatorName(operatorName)
                .requestId(requestId)
                .originalQuestion(question)
                .firstImages(firstImages != null ? firstImages : new ArrayList<>())
                .businessTags(businessTags)
                .loopRound(0)
                .maxLoopRounds(maxLoopRounds)
                .mpSession(mpSession)
                .modelName(modelName)
                .mallId(mallId)
                .mallToken(mallToken)
                .observations(new LinkedHashMap<>())
                .userAnswers(new ArrayList<>())
                .build();

        persist(session);
        return session;
    }

    public Optional<TroubleshootingSession> load(String channelId, String sessionId) {
        String key = SESSION_KEY_PREFIX + channelId + ":" + sessionId;
        try {
            String json = redisTemplate.opsForValue().get(key);
            if (json == null) return Optional.empty();
            return Optional.of(objectMapper.readValue(json, TroubleshootingSession.class));
        } catch (Exception e) {
            log.warn("Failed to load session {}", key, e);
            return Optional.empty();
        }
    }

    public void persist(TroubleshootingSession session) {
        String key = SESSION_KEY_PREFIX + session.getSessionId();
        try {
            redisTemplate.opsForValue().set(key,
                    objectMapper.writeValueAsString(session), SESSION_TTL);
        } catch (Exception e) {
            log.warn("Failed to persist session {}", session.getSessionId(), e);
        }
    }

    public void remove(String fullSessionId) {
        redisTemplate.delete(SESSION_KEY_PREFIX + fullSessionId);
    }
}
