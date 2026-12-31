package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.storage.document.ChatMessage;
import cn.mallcoo.ai.storage.document.ChatSession;
import cn.mallcoo.ai.storage.repository.ChatMessageRepository;
import cn.mallcoo.ai.storage.repository.ChatSessionRepository;
import jakarta.servlet.http.HttpServletRequest;
import lombok.RequiredArgsConstructor;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.Instant;
import java.util.List;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/chat")
@RequiredArgsConstructor
public class ChatController {

    private final ChatSessionRepository sessionRepo;
    private final ChatMessageRepository messageRepo;
    private final MongoTemplate mongoTemplate;
    private final CurrentUserResolver currentUserResolver;

    /** 获取当前用户的会话列表，支持置信度区间筛选 */
    @GetMapping("/sessions")
    public ResponseEntity<Map<String, Object>> sessions(
            HttpServletRequest req,
            @RequestParam(defaultValue = "0")   int page,
            @RequestParam(defaultValue = "50")  int size,
            @RequestParam(required = false) Integer confidenceMin,
            @RequestParam(required = false) Integer confidenceMax,
            @RequestParam(required = false) String agentFeedback) {

        CurrentUser user = currentUserResolver.resolve(req);
        if (user == null) return ResponseEntity.status(401).body(Map.of("error", "未登录"));

        Query q = new Query();
        // 强制按当前登录运营人员过滤
        q.addCriteria(Criteria.where("operatorId").is(user.operatorId()));
        if (user.mallId() != null) {
            q.addCriteria(Criteria.where("mallId").is(user.mallId()));
        }
        if (confidenceMin != null || confidenceMax != null) {
            Criteria cc = Criteria.where("confidenceScore");
            if (confidenceMin != null) cc = cc.gte(confidenceMin);
            if (confidenceMax != null) cc = cc.lte(confidenceMax);
            q.addCriteria(cc);
        }
        if (agentFeedback != null && !agentFeedback.isBlank()) {
            q.addCriteria(Criteria.where("agentFeedback").is(agentFeedback));
        }

        long total = mongoTemplate.count(q, ChatSession.class);

        q.with(Sort.by(Sort.Direction.DESC, "updatedAt"))
         .skip((long) page * size).limit(size);

        List<ChatSession> items = mongoTemplate.find(q, ChatSession.class);
        return ResponseEntity.ok(Map.of("items", items, "total", total));
    }

    /** 获取指定会话的所有消息（按 seq 升序）；先校验会话归属，非本人返回 403 */
    @GetMapping("/sessions/{id}/messages")
    public ResponseEntity<?> messages(@PathVariable String id, HttpServletRequest req) {
        CurrentUser user = currentUserResolver.resolve(req);
        if (user == null) return ResponseEntity.status(401).body(Map.of("error", "未登录"));
        Optional<ChatSession> opt = sessionRepo.findById(id);
        if (opt.isEmpty()) return ResponseEntity.notFound().build();
        if (!user.operatorId().equals(opt.get().getOperatorId())) {
            return ResponseEntity.status(403).body(Map.of("error", "无权访问该会话"));
        }
        return ResponseEntity.ok(messageRepo.findBySessionIdOrderBySeqAsc(id));
    }

    /** 重命名会话 */
    @PatchMapping("/sessions/{id}")
    public ResponseEntity<Void> rename(@PathVariable String id, HttpServletRequest req,
                                        @RequestBody Map<String, String> body) {
        CurrentUser user = currentUserResolver.resolve(req);
        if (user == null) return ResponseEntity.status(401).build();
        Optional<ChatSession> opt = sessionRepo.findById(id);
        if (opt.isEmpty()) return ResponseEntity.notFound().build();
        if (!user.operatorId().equals(opt.get().getOperatorId())) {
            return ResponseEntity.status(403).build();
        }
        String title = body.get("title");
        if (title != null && !title.isBlank()) {
            ChatSession s = opt.get();
            s.setTitle(title.length() > 80 ? title.substring(0, 80) : title);
            s.setUpdatedAt(Instant.now());
            sessionRepo.save(s);
        }
        return ResponseEntity.noContent().build();
    }

    /** 删除会话及其所有消息 */
    @DeleteMapping("/sessions/{id}")
    public ResponseEntity<Void> delete(@PathVariable String id, HttpServletRequest req) {
        CurrentUser user = currentUserResolver.resolve(req);
        if (user == null) return ResponseEntity.status(401).build();
        Optional<ChatSession> opt = sessionRepo.findById(id);
        if (opt.isEmpty()) return ResponseEntity.notFound().build();
        if (!user.operatorId().equals(opt.get().getOperatorId())) {
            return ResponseEntity.status(403).build();
        }
        messageRepo.deleteBySessionId(id);
        sessionRepo.deleteById(id);
        return ResponseEntity.noContent().build();
    }

    /** 删除单条消息（用于前端删除/刷新功能） */
    @DeleteMapping("/messages/{id}")
    public ResponseEntity<Void> deleteMessage(@PathVariable String id, HttpServletRequest req) {
        CurrentUser user = currentUserResolver.resolve(req);
        if (user == null) return ResponseEntity.status(401).build();
        Optional<ChatMessage> opt = messageRepo.findById(id);
        if (opt.isEmpty()) return ResponseEntity.notFound().build();
        ChatMessage msg = opt.get();
        // 校验消息所属会话的归属
        Optional<ChatSession> sess = sessionRepo.findById(msg.getSessionId());
        if (sess.isPresent() && !user.operatorId().equals(sess.get().getOperatorId())) {
            return ResponseEntity.status(403).build();
        }
        messageRepo.deleteById(id);
        return ResponseEntity.noContent().build();
    }
}
