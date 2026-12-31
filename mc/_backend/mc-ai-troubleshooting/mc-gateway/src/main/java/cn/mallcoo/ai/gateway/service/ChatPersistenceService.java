package cn.mallcoo.ai.gateway.service;

import cn.mallcoo.ai.agent.master.ChatPersistenceCallback;
import cn.mallcoo.ai.storage.document.ChatMessage;
import cn.mallcoo.ai.storage.document.ChatSession;
import cn.mallcoo.ai.storage.document.FaultCategory;
import cn.mallcoo.ai.storage.repository.ChatMessageRepository;
import cn.mallcoo.ai.storage.repository.ChatSessionRepository;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Service;

import java.time.Instant;
import java.util.List;

/**
 * 聊天会话与消息持久化服务（主流 AI 应用设计）。
 *
 * 原则：
 *   1. 消息立即写入，不批量落库 —— 崩溃/断线不会丢消息
 *   2. seq 自动续号（count+1），天然幂等追加
 *   3. 每次写消息都更新 ChatSession.updatedAt，保证排序正确
 */
@Slf4j
@Service
@RequiredArgsConstructor
public class ChatPersistenceService implements ChatPersistenceCallback {

    private final ChatSessionRepository sessionRepo;
    private final ChatMessageRepository messageRepo;

    // ─── 会话管理 ────────────────────────────────────────────

    /** POST /start 时调用：创建会话记录，并立即保存第一条用户消息 */
    public void createSessionWithFirstMessage(String chatSessionId, String operatorId,
                                               String operatorName, Long mallId,
                                               String question, List<String> images) {
        try {
            String title = question != null && question.length() > 50
                    ? question.substring(0, 50) : question;
            sessionRepo.save(ChatSession.builder()
                    .id(chatSessionId).title(title)
                    .operatorId(operatorId).operatorName(operatorName).mallId(mallId)
                    .status("ongoing")
                    .createdAt(Instant.now()).updatedAt(Instant.now())
                    .build());
            // 立即写入第一条用户消息（seq=0），归属字段随会话一并写入
            messageRepo.save(ChatMessage.builder()
                    .sessionId(chatSessionId).role("user").text(question)
                    .images(images)
                    .operatorId(operatorId).operatorName(operatorName).mallId(mallId)
                    .seq(0).createdAt(Instant.now()).build());
        } catch (Exception e) {
            log.error("Failed to create session {} : {}", chatSessionId, e.getMessage(), e);
        }
    }

    /** 续聊历史时调用：更新 updatedAt 使其浮到"今天" */
    public void touchSession(String sessionId) {
        try {
            sessionRepo.findById(sessionId).ifPresent(s -> {
                s.setUpdatedAt(Instant.now());
                sessionRepo.save(s);
            });
        } catch (Exception e) {
            log.warn("Failed to touch session {}: {}", sessionId, e.getMessage());
        }
    }

    // ─── ChatPersistenceCallback 实现 ────────────────────────

    /** 用户消息立即写入（追问场景：seq 自动续号）；归属字段从 ChatSession 继承 */
    @Override
    public void saveUserMessage(String chatSessionId, String text, List<String> images) {
        if (chatSessionId == null || chatSessionId.isBlank()) return;
        try {
            ChatSession session = sessionRepo.findById(chatSessionId).orElse(null);
            int seq = (int) messageRepo.countBySessionId(chatSessionId);
            ChatMessage.ChatMessageBuilder b = ChatMessage.builder()
                    .sessionId(chatSessionId).role("user").text(text)
                    .images(images != null && !images.isEmpty() ? images : null)
                    .seq(seq).createdAt(Instant.now());
            applyOperator(b, session);
            messageRepo.save(b.build());
            touchLoaded(session);
        } catch (Exception e) {
            log.error("Failed to save user message for session {}: {}", chatSessionId, e.getMessage(), e);
        }
    }

    /** AI 结论立即写入（seq 自动续号，标记 isConclusion）；首条结论同时更新会话标题；归属字段从 ChatSession 继承 */
    @Override
    public void saveAIMessage(String chatSessionId, String text,
                               FaultCategory faultCategory, int confidenceScore, String operationRecordId) {
        if (chatSessionId == null || chatSessionId.isBlank()) return;
        try {
            ChatSession session = sessionRepo.findById(chatSessionId).orElse(null);
            int seq = (int) messageRepo.countBySessionId(chatSessionId);
            ChatMessage.ChatMessageBuilder b = ChatMessage.builder()
                    .sessionId(chatSessionId).role("assistant").text(text)
                    .seq(seq).isConclusion(true)
                    .faultCategory(faultCategory).confidenceScore(confidenceScore)
                    .operationRecordId(operationRecordId)
                    .createdAt(Instant.now());
            applyOperator(b, session);
            messageRepo.save(b.build());
            // 首条 AI 结论（seq=1，前面只有一条用户消息）：从结论提取标题
            if (seq == 1 && session != null) {
                String title = extractTitle(text);
                if (title != null && !title.isBlank()) session.setTitle(title);
            }
            touchLoaded(session);
        } catch (Exception e) {
            log.error("Failed to save AI message for session {}: {}", chatSessionId, e.getMessage(), e);
        }
    }

    /** 把会话归属三字段拷到消息 builder（消息继承会话归属，续聊/追问天然一致） */
    private void applyOperator(ChatMessage.ChatMessageBuilder b, ChatSession session) {
        if (session == null) return;
        b.operatorId(session.getOperatorId())
         .operatorName(session.getOperatorName())
         .mallId(session.getMallId());
    }

    /** 已加载的会话直接续 updatedAt 落库，避免 touchSession 二次查询 */
    private void touchLoaded(ChatSession session) {
        if (session == null) return;
        try {
            session.setUpdatedAt(Instant.now());
            sessionRepo.save(session);
        } catch (Exception e) {
            log.warn("Failed to touch session: {}", e.getMessage());
        }
    }

    /** 从结论文本提取第一句话作为标题（参考主流 AI 产品做法） */
    private String extractTitle(String text) {
        if (text == null || text.isBlank()) return null;
        String clean = text.replaceAll("#+\\s+", "")
                           .replaceAll("[*_`>]", "").trim();
        for (String sep : new String[]{"。", "！", "？", "\n", ". "}) {
            int i = clean.indexOf(sep);
            if (i >= 5 && i <= 28) return clean.substring(0, i + 1).trim();
        }
        return clean.length() > 25 ? clean.substring(0, 25) + "…" : clean;
    }

    /** 更新会话元数据 */
    @Override
    public void updateSession(String chatSessionId, FaultCategory faultCategory,
                               int confidenceScore, String status) {
        if (chatSessionId == null || chatSessionId.isBlank()) return;
        try {
            sessionRepo.findById(chatSessionId).ifPresent(s -> {
                s.setFaultCategory(faultCategory);
                s.setConfidenceScore(confidenceScore);
                s.setStatus(status);
                s.setUpdatedAt(Instant.now());
                sessionRepo.save(s);
            });
        } catch (Exception e) {
            log.error("Failed to update session {}: {}", chatSessionId, e.getMessage(), e);
        }
    }

}
