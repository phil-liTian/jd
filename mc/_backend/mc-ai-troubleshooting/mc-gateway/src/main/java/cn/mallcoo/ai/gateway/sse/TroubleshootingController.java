package cn.mallcoo.ai.gateway.sse;

import cn.mallcoo.ai.agent.master.MasterAgent;
import cn.mallcoo.ai.agent.master.TroubleshootingEvent;
import cn.mallcoo.ai.agent.model.TroubleshootingSession;
import cn.mallcoo.ai.agent.session.AskUserBroker;
import cn.mallcoo.ai.agent.session.SessionFactory;
import cn.mallcoo.ai.agent.session.SinkManager;
import cn.mallcoo.ai.gateway.service.MediaUploadService;
import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.storage.document.BizOperationRecord;
import cn.mallcoo.ai.storage.document.ChatMessage;
import cn.mallcoo.ai.storage.document.ChatSession;
import cn.mallcoo.ai.storage.redis.IdempotencyService;
import cn.mallcoo.ai.storage.redis.SessionLockService;
import cn.mallcoo.ai.storage.repository.BizOperationRecordRepository;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;
import org.springframework.web.servlet.mvc.method.annotation.SseEmitter;

import jakarta.servlet.http.Cookie;
import jakarta.servlet.http.HttpServletRequest;
import java.time.Instant;
import java.util.*;
import java.util.concurrent.ScheduledFuture;
import java.util.concurrent.atomic.AtomicReference;

/**
 * SSE 多轮对话 HTTP 接口控制器。
 *
 * POST /api/troubleshoot/start        → 创建会话，返回 taskId + SSE 地址
 * GET  /api/troubleshoot/events/{id}  → SSE 长连接（结论后不断开，等待追问）
 * POST /api/troubleshoot/answer       → ask_user 补充回答 或 多轮追问（含图片 URL）
 * POST /api/troubleshoot/stop         → 用户主动停止当前 ReAct Loop（可继续追问）
 * POST /api/troubleshoot/upload       → 图片上传 OSS，返回图片 URL
 * POST /api/troubleshoot/feedback     → 👍/👎 反馈
 */
@Slf4j
@RestController
@RequestMapping("/api/troubleshoot")
@RequiredArgsConstructor
public class TroubleshootingController {

    private final MasterAgent masterAgent;
    private final SessionFactory sessionFactory;
    private final SessionLockService lockService;
    private final IdempotencyService idempotencyService;
    private final AskUserBroker askUserBroker;
    private final SinkManager sinkManager;
    private final MediaUploadService mediaUploadService;
    private final BizOperationRecordRepository operationRecordRepository;
    private final MongoTemplate mongoTemplate;
    private final ObjectMapper objectMapper;
    private final cn.mallcoo.ai.gateway.service.ChatPersistenceService chatPersistenceService;
    private final CurrentUserResolver currentUserResolver;
    private final SseHeartbeatScheduler heartbeatScheduler;

    // -----------------------------------------------------------------------
    // POST /start — 创建会话，返回 sseUrl
    // -----------------------------------------------------------------------

    @PostMapping("/start")
    public ResponseEntity<Map<String, String>> start(
            @RequestBody Map<String, Object> body,
            HttpServletRequest httpRequest) {

        String question    = (String) body.get("question");
        String sessionId   = body.getOrDefault("sessionId", UUID.randomUUID().toString()).toString();
        // 运营人员信息来自 mpuser 鉴权（LoginInterceptor 已注入 ThreadLocal），不再从 body/header 取
        CurrentUser user   = currentUserResolver.resolve(httpRequest);
        if (user == null) {
            return ResponseEntity.status(401).body(Map.of("error", "未登录"));
        }
        String operatorId  = user.operatorId();
        String operatorName= user.operatorName();
        String channelId   = body.getOrDefault("channelId", "sse").toString();
        String requestId   = body.getOrDefault("requestId", UUID.randomUUID().toString()).toString();
        String modelName   = body.getOrDefault("modelName", "").toString();
        // 续聊历史会话时传入，消息写入该会话而非新建
        String parentSessionId = body.getOrDefault("parentSessionId", null) == null
                ? null : body.get("parentSessionId").toString();
        String mpSession   = extractMpSession(httpRequest);
        Long mallId      = user.mallId();
        // SSO 接入后无独立 mallToken，工具鉴权统一用 mp_session cookie
        String mallToken   = "";
        // 首轮问题附带的图片 OSS URL 列表
        List<String> images = parseImages(body.get("images"));

        if (question == null || question.isBlank()) {
            return ResponseEntity.badRequest().body(Map.of("error", "question 不能为空"));
        }

        if (!idempotencyService.markIfAbsent(requestId)) {
            return ResponseEntity.ok(Map.of(
                    "taskId", requestId, "status", "duplicate",
                    "message", "该请求已处理"));
        }

        String fullSessionId = channelId + ":" + sessionId;
        if (lockService.isLocked(fullSessionId)) {
            return ResponseEntity.ok(Map.of(
                    "taskId", requestId, "status", "busy",
                    "message", "当前渠道有排障正在进行中，请等待完成或刷新"));
        }

        sessionFactory.createSession(channelId, sessionId, operatorId, operatorName, requestId,
                question, mpSession, modelName, mallId, mallToken, images);

        // 设置 chatSessionId 并立即持久化回 Redis（修复：之前只改了内存副本）
        String chatSessionId = (parentSessionId != null && !parentSessionId.isBlank())
                ? parentSessionId : requestId;
        sessionFactory.load(channelId, sessionId).ifPresent(s -> {
            s.setChatSessionId(chatSessionId);
            sessionFactory.persist(s);   // ← 关键：写回 Redis，后续 /answer 可读到
        });

        // 立即保存会话和第一条用户消息（含图片 URL）
        if (parentSessionId != null && !parentSessionId.isBlank()) {
            chatPersistenceService.touchSession(parentSessionId);
            // 续聊的第一条用户消息：以 chatSessionId（=parentSessionId）写入
            chatPersistenceService.saveUserMessage(parentSessionId, question, images);
        } else {
            chatPersistenceService.createSessionWithFirstMessage(requestId, operatorId, operatorName, mallId, question, images);
        }

        return ResponseEntity.ok(Map.of(
                "taskId", requestId,
                "sessionId", sessionId,
                "status", "started",
                "message", "排障已启动，请通过 SSE 获取进度",
                "sseUrl", "/api/troubleshoot/events/" + requestId
                        + "?sessionId=" + sessionId + "&channelId=" + channelId));
    }

    // -----------------------------------------------------------------------
    // GET /events/{taskId} — SSE 长连接，结论后不断开
    // -----------------------------------------------------------------------

    @GetMapping(value = "/events/{taskId}", produces = MediaType.TEXT_EVENT_STREAM_VALUE)
    public SseEmitter events(@PathVariable String taskId,
                              @RequestParam String sessionId,
                              @RequestParam(defaultValue = "sse") String channelId) {

        SseEmitter emitter = new SseEmitter(0L); // 0 = 无超时，由客户端或服务端主动关闭

        Optional<TroubleshootingSession> sessionOpt = sessionFactory.load(channelId, sessionId);
        if (sessionOpt.isEmpty()) {
            try {
                emitter.send(SseEmitter.event().name("ERROR")
                        .data("{\"message\":\"会话不存在或已过期\"}"));
                emitter.complete();
            } catch (Exception ignored) {}
            return emitter;
        }

        TroubleshootingSession session = sessionOpt.get();
        String lockKey = channelId + ":" + sessionId;
        lockService.tryLock(lockKey, taskId);

        // 判断是否需要启动新 Loop：
        //   首次连接（会话历史为空）→ 启动
        //   断线重连（会话历史非空）→ 不启动，等待下一次 /answer 触发
        boolean shouldStartLoop = session.getConversationHistory().isEmpty()
                && !sinkManager.exists(taskId);

        // getOrCreate：首次创建或重连时复用已有 sink（可能由 /answer 先创建）
        var sink = sinkManager.getOrCreate(taskId);

        // 订阅 sink，转发事件到 SseEmitter
        // 用 AtomicReference 持有订阅句柄，emitter 死亡时主动取消，防止反复向已关闭的 emitter 发送
        AtomicReference<reactor.core.Disposable> subRef = new AtomicReference<>();
        // 心跳句柄：订阅成功后启动，emitter 结束回调里停止，刷新 LB 60s 读超时避免 504
        AtomicReference<ScheduledFuture<?>> hbRef = new AtomicReference<>();
        reactor.core.Disposable sub = sink.asFlux().subscribe(
                event -> {
                    try {
                        String data = objectMapper.writeValueAsString(Map.of(
                                "eventType", event.getType().name(),
                                "message", event.getMessage() != null ? event.getMessage() : "",
                                "payload", event.getPayload() != null ? event.getPayload() : Map.of()
                        ));
                        emitter.send(SseEmitter.event().name(event.getType().name()).data(data));
                    } catch (Exception e) {
                        // emitter 已关闭（Broken pipe / already completed）— 取消订阅，不再尝试转发
                        log.debug("SSE emitter closed for taskId={}, disposing subscription", taskId);
                        reactor.core.Disposable d = subRef.get();
                        if (d != null) d.dispose();
                    }
                },
                e -> {
                    log.error("SSE sink error for taskId={}", taskId, e);
                    heartbeatScheduler.stop(hbRef.get());
                    lockService.unlock(lockKey, taskId);
                    sinkManager.release(taskId);
                    try { emitter.completeWithError(e); } catch (Exception ignored) {}
                },
                () -> {
                    // sink 自然完成（通常不发生，Agent 不主动 complete sink）
                    heartbeatScheduler.stop(hbRef.get());
                    lockService.unlock(lockKey, taskId);
                    sessionFactory.persist(session);
                    sinkManager.release(taskId);
                    try { emitter.complete(); } catch (Exception ignored) {}
                }
        );
        subRef.set(sub);

        // 启动周期心跳：IDLE 后 SSE 空闲期间持续发注释帧，避免 LB 60s 读超时返回 504
        hbRef.set(heartbeatScheduler.start(emitter));

        // 客户端断开：取消订阅 + 停止心跳 + 释放锁，但保留 sink 供 Agent 继续写入 & 重连复用
        emitter.onCompletion(() -> {
            heartbeatScheduler.stop(hbRef.get());
            lockService.unlock(lockKey, taskId);
            reactor.core.Disposable d = subRef.get();
            if (d != null) d.dispose();
        });
        emitter.onTimeout(() -> {
            heartbeatScheduler.stop(hbRef.get());
            lockService.unlock(lockKey, taskId);
            reactor.core.Disposable d = subRef.get();
            if (d != null) d.dispose();
        });

        // 仅首次连接触发第一轮 ReAct Loop
        if (shouldStartLoop) {
            masterAgent.startLoop(session, sink);
        }

        return emitter;
    }

    // -----------------------------------------------------------------------
    // POST /answer — ask_user 唤醒 或 多轮追问
    // -----------------------------------------------------------------------

    @PostMapping("/answer")
    public ResponseEntity<Map<String, Object>> answer(
            @RequestBody Map<String, Object> body) {

        String taskId    = (String) body.get("taskId");
        String sessionId = (String) body.get("sessionId");
        String answer    = (String) body.get("answer");
        String channelId = body.getOrDefault("channelId", "sse").toString();
        // 续聊时切换模型：前端传入则更新 session.modelName，下轮 startLoop 用新模型重建 agent
        String modelName = body.get("modelName") == null ? null : body.get("modelName").toString();

        // 解析图片 URL 列表
        List<String> images = parseImages(body.get("images"));

        if (taskId == null || answer == null) {
            return ResponseEntity.badRequest().body(Map.of("error", "taskId 和 answer 不能为空"));
        }

        // ask_user 等待中 → 唤醒（参数收集场景，不带图片进多轮）
        if (askUserBroker.isWaiting(taskId)) {
            boolean ok = askUserBroker.provideAnswer(taskId, answer);
            return ResponseEntity.ok(Map.of("success", ok,
                    "message", ok ? "回答已提交，Agent 将继续推理" : "提交失败，Agent 可能已超时"));
        }

        // 非 ask_user 等待 → 多轮追问，触发新一轮 ReAct Loop
        if (sessionId != null) {
            Optional<TroubleshootingSession> sessionOpt = sessionFactory.load(channelId, sessionId);
            if (sessionOpt.isPresent()) {
                TroubleshootingSession session = sessionOpt.get();

                // 立即保存用户追问消息（Redis session 此时已有正确 chatSessionId）
                String chatSid = session.getChatSessionId() != null
                        ? session.getChatSessionId() : taskId;
                chatPersistenceService.saveUserMessage(chatSid, answer, images);

                // 追加用户追问到对话历史
                session.getConversationHistory().add(
                        TroubleshootingSession.ConversationTurn.builder()
                                .role("user").text(answer).images(images).build());

                // 续聊切换模型：写回 session.modelName 并 persist，resolveAgent 下轮按新模型重建
                if (modelName != null && !modelName.isBlank()) {
                    session.setModelName(modelName);
                    sessionFactory.persist(session);
                }

                // 从 SinkManager 取 sink 续写事件流；若 SSE 已断开则创建新 sink
                // （EventSource 重连后 GET /events 会复用该 sink，无需再启动 Loop）
                var sink = sinkManager.getOrCreate(taskId);
                masterAgent.startLoop(session, sink);
                return ResponseEntity.ok(Map.of("success", true,
                        "message", "追问已提交，正在处理"));
            }
        }

        return ResponseEntity.ok(Map.of("success", false, "message", "未找到对应会话"));
    }

    // -----------------------------------------------------------------------
    // POST /stop — 用户主动停止当前 ReAct Loop
    // -----------------------------------------------------------------------

    @PostMapping("/stop")
    public ResponseEntity<Map<String, Object>> stop(@RequestBody Map<String, Object> body) {
        String taskId    = body.get("taskId") == null ? null : body.get("taskId").toString();
        String sessionId = body.get("sessionId") == null ? null : body.get("sessionId").toString();
        String channelId = body.getOrDefault("channelId", "sse").toString();

        if (taskId == null || taskId.isBlank()) {
            return ResponseEntity.badRequest().body(Map.of("error", "taskId 不能为空"));
        }

        // 卡在 ask_user 时先用哨兵唤醒，避免 Agent 线程继续阻塞
        askUserBroker.cancelWaiting(taskId);

        boolean accepted = masterAgent.cancelLoop(taskId);

        // 释放会话锁，避免「busy」阻塞下一次 /start
        if (sessionId != null && !sessionId.isBlank()) {
            String lockKey = channelId + ":" + sessionId;
            lockService.unlock(lockKey, taskId);
        }

        return ResponseEntity.ok(Map.of(
                "success", true,
                "cancelled", accepted,
                "message", "已请求停止"));
    }

    // -----------------------------------------------------------------------
    // POST /upload — 图片上传 OSS
    // -----------------------------------------------------------------------

    @PostMapping("/upload")
    public ResponseEntity<Map<String, Object>> upload(
            @RequestParam("file") MultipartFile file) {
        if (file.isEmpty()) {
            return ResponseEntity.badRequest().body(Map.of("error", "文件不能为空"));
        }
        try {
            String url = mediaUploadService.uploadToOss(file);
            return ResponseEntity.ok(Map.of("success", true, "url", url));
        } catch (Exception e) {
            log.error("OSS upload failed", e);
            return ResponseEntity.internalServerError()
                    .body(Map.of("success", false, "error", "上传失败: " + e.getMessage()));
        }
    }

    // -----------------------------------------------------------------------
    // POST /feedback — 👍/👎 反馈
    // -----------------------------------------------------------------------

    @PostMapping("/feedback")
    public ResponseEntity<Map<String, Object>> feedback(
            @RequestBody Map<String, String> body) {

        String operationRecordId = body.get("operationRecordId");
        String isPositiveStr     = body.get("isPositive");
        String reason            = body.get("reason");

        if (operationRecordId == null || isPositiveStr == null) {
            return ResponseEntity.badRequest()
                    .body(Map.of("error", "operationRecordId 和 isPositive 不能为空"));
        }

        boolean isPositive = Boolean.parseBoolean(isPositiveStr);
        String feedbackVal = isPositive ? "good" : "bad";

        mongoTemplate.updateFirst(
                Query.query(Criteria.where("_id").is(operationRecordId)),
                Update.update("agentFeedback", feedbackVal)
                        .set("feedbackReason", reason != null ? reason : "")
                        .set("updatedAt", Instant.now()),
                BizOperationRecord.class);

        // 同步更新 ChatSession.agentFeedback：
        // operationRecordId → ChatMessage.sessionId → ChatSession
        ChatMessage cm = mongoTemplate.findOne(
                Query.query(Criteria.where("operationRecordId").is(operationRecordId)),
                ChatMessage.class);
        if (cm != null && cm.getSessionId() != null) {
            mongoTemplate.updateFirst(
                    Query.query(Criteria.where("_id").is(cm.getSessionId())),
                    Update.update("agentFeedback", feedbackVal).set("updatedAt", Instant.now()),
                    ChatSession.class);
        }

        return ResponseEntity.ok(Map.of("success", true));
    }

    // -----------------------------------------------------------------------
    // 工具方法
    // -----------------------------------------------------------------------

    @SuppressWarnings("unchecked")
    private List<String> parseImages(Object raw) {
        if (raw == null) return new ArrayList<>();
        if (raw instanceof List<?> list) {
            List<String> result = new ArrayList<>();
            for (Object item : list) {
                if (item instanceof String s && !s.isBlank()) result.add(s);
            }
            return result;
        }
        if (raw instanceof String s && !s.isBlank()) {
            return Arrays.stream(s.split(","))
                    .map(String::trim).filter(x -> !x.isEmpty()).toList();
        }
        return new ArrayList<>();
    }

    private String extractMpSession(HttpServletRequest request) {
        String headerVal = request.getHeader("X-Mp-Session");
        if (headerVal != null && !headerVal.isBlank()) return headerVal;
        if (request.getCookies() == null) return null;
        return Arrays.stream(request.getCookies())
                .filter(c -> "mp_session".equals(c.getName()))
                .map(Cookie::getValue)
                .findFirst().orElse(null);
    }
}
