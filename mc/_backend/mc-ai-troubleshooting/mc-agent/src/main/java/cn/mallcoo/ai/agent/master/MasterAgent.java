package cn.mallcoo.ai.agent.master;

import cn.mallcoo.ai.agent.AgentAutoConfiguration;
import cn.mallcoo.ai.agent.hook.PromptMiddleware;
import cn.mallcoo.ai.agent.hook.TroubleshootingHook;
import cn.mallcoo.ai.agent.model.CrossVerifyResult;
import cn.mallcoo.ai.agent.model.TroubleshootingContext;
import cn.mallcoo.ai.agent.model.TroubleshootingSession;
import cn.mallcoo.ai.agent.session.LoopTaskManager;
import cn.mallcoo.ai.agent.session.SessionFactory;
import cn.mallcoo.ai.agent.session.SinkManager;
import cn.mallcoo.ai.config.service.BusinessConfigService;
import cn.mallcoo.ai.storage.document.BizOperationRecord;
import cn.mallcoo.ai.storage.document.FaultCategory;
import cn.mallcoo.ai.storage.document.FaultHistory;
import cn.mallcoo.ai.storage.repository.BizOperationRecordRepository;
import cn.mallcoo.ai.storage.repository.FaultHistoryRepository;
import cn.mallcoo.ai.tools.impl.DifyDocQueryTool;
import cn.mallcoo.ai.tools.model.ToolRequest;
import io.agentscope.core.ReActAgent;
import io.agentscope.core.agent.RuntimeContext;
import io.agentscope.core.message.*;
import io.agentscope.core.model.*;
import io.agentscope.core.tool.Toolkit;
import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Component;
import reactor.core.publisher.Sinks;

import java.time.Instant;
import java.util.ArrayList;
import java.util.Base64;
import java.util.List;
import java.util.Optional;
import java.util.concurrent.CompletableFuture;
import java.net.URI;

/**
 * MasterAgent：将排障问题委托给 AgentScope ReActAgent 执行 ReAct Loop。
 * AgentScope 框架负责：Thought → Tool选择/调用 → Observation 循环。
 * 通过 TroubleshootingHook 监听每步事件并推送到 Flux。
 *
 * 多轮对话模式：结论输出后发送 IDLE 事件，SSE 保持连接；
 * 用户追问时由 Controller 再次调用 startLoop()，传入同一 sink 续写事件流。
 */
@Slf4j
@Component
public class MasterAgent {

    // Token 裁剪阈值
    private static final int DIFY_CHUNK_MAX_CHARS = 1000;
    private static final int DIFY_TOTAL_MAX_CHARS = 3000;
    private static final int FAULT_CASE_MAX_CHARS = 500;
    private static final int BUSINESS_RULES_MAX_CHARS = 2000;
    /** 置信度低于此阈值时，结论后兜底查 Dify 知识库（与 fault_history 沉淀阈值对齐，意为「不够高置信」） */
    private static final int DIFY_FALLBACK_CONFIDENCE_THRESHOLD = 80;
    /** 送给 LLM 的最大历史轮次（超出时截断最旧的，保留最近 N 条），参考主流做法取 10 轮 */
    private static final int MAX_CONTEXT_TURNS = 10;

    /** 下载 OSS 图片转 Base64 用的单例 HTTP 客户端 */
    private static final java.net.http.HttpClient HTTP_CLIENT =
            java.net.http.HttpClient.newBuilder()
                    .connectTimeout(java.time.Duration.ofSeconds(5))
                    .build();

    private final ReActAgent reactAgent;
    private final TroubleshootingHook hook;
    private final BusinessConfigService configService;
    private final DifyDocQueryTool difyDocQueryTool;
    private final FaultHistoryRepository faultHistoryRepository;
    private final BizOperationRecordRepository operationRecordRepository;
    private final AgentAutoConfiguration agentConfig;
    private final Toolkit toolkit;
    private final PromptMiddleware promptMiddleware;
    private final SessionFactory sessionFactory;
    private final LoopTaskManager loopTaskManager;
    private final SinkManager sinkManager;

    private final ChatPersistenceCallback chatPersistenceCallback;

    /** 用户主动停止时推送给前端的文案 */
    private static final String STOP_MESSAGE = "已停止生成";

    public MasterAgent(ReActAgent reactAgent, TroubleshootingHook hook,
                       BusinessConfigService configService,
                       DifyDocQueryTool difyDocQueryTool,
                       FaultHistoryRepository faultHistoryRepository,
                       BizOperationRecordRepository operationRecordRepository,
                       AgentAutoConfiguration agentConfig,
                       Toolkit toolkit,
                       PromptMiddleware promptMiddleware,
                       SessionFactory sessionFactory,
                       LoopTaskManager loopTaskManager,
                       SinkManager sinkManager,
                       ChatPersistenceCallback chatPersistenceCallback) {
        this.reactAgent = reactAgent;
        this.hook = hook;
        this.configService = configService;
        this.difyDocQueryTool = difyDocQueryTool;
        this.faultHistoryRepository = faultHistoryRepository;
        this.operationRecordRepository = operationRecordRepository;
        this.agentConfig = agentConfig;
        this.toolkit = toolkit;
        this.promptMiddleware = promptMiddleware;
        this.sessionFactory = sessionFactory;
        this.loopTaskManager = loopTaskManager;
        this.sinkManager = sinkManager;
        this.chatPersistenceCallback = chatPersistenceCallback;
    }

    /** 根据 session.modelName 选择合适的 ReActAgent（默认 bean 或动态创建）。 */
    private ReActAgent resolveAgent(TroubleshootingSession session) {
        String model = session.getModelName();
        if (model == null || model.isBlank()) return reactAgent;
        return agentConfig.createReActAgent(toolkit, hook, promptMiddleware, model);
    }

    /**
     * 启动或续写一轮 ReAct Loop。
     * sink 由 SinkManager 持有并外部传入，本方法不负责创建或关闭 sink。
     * 结论输出后发送 IDLE，不调用 sink.tryEmitComplete()。
     * 只有发生系统级异常时才调用 tryEmitComplete() 关闭连接。
     * <p>
     * Future 登记到 {@link LoopTaskManager}，支持 {@link #cancelLoop(String)} 中断。
     */
    public void startLoop(TroubleshootingSession session, Sinks.Many<TroubleshootingEvent> sink) {
        String taskId = session.getRequestId();
        LoopTaskManager.LoopHandle handle = loopTaskManager.begin(taskId);
        // stop 早于本方法：直接结束并通知前端，不启动 Agent
        if (handle.isCancelled()) {
            emitStopped(sink);
            loopTaskManager.finish(taskId, handle);
            return;
        }

        TroubleshootingContext tc = new TroubleshootingContext(
                taskId,
                session.getSessionId(),
                session.getChannelId(),
                taskId,
                session.getMallId(),
                session.getMpSession(),
                session.getOperatorId(),
                session.getOperatorName(),
                session.getBusinessTags(),
                sink);

        RuntimeContext runtimeCtx = RuntimeContext.builder()
                .userId(session.getOperatorId() != null ? session.getOperatorId() : "unknown")
                .sessionId(session.getSessionId())
                .put(TroubleshootingContext.class, tc)
                .build();

        CompletableFuture<?> future = CompletableFuture.runAsync(() -> {
            try {
                runLoopBody(session, sink, tc, runtimeCtx, handle);
            } finally {
                loopTaskManager.finish(taskId, handle);
            }
        });
        loopTaskManager.attach(handle, future);
    }

    /** ReAct Loop 主体；取消后跳过落库与 IDLE（由 cancelLoop 已推送） */
    private void runLoopBody(TroubleshootingSession session,
                             Sinks.Many<TroubleshootingEvent> sink,
                             TroubleshootingContext tc,
                             RuntimeContext runtimeCtx,
                             LoopTaskManager.LoopHandle handle) {
        try {
            if (handle.isCancelled() || Thread.currentThread().isInterrupted()) {
                return;
            }
            String memoryContext = session.getConversationHistory().isEmpty()
                    ? loadMemoryContext(session, sink)
                    : "";
            if (handle.isCancelled()) {
                return;
            }
            if (session.getConversationHistory().isEmpty()) {
                TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.memoryLoad("completed"));
            }

            List<Msg> messages = buildMessages(session, memoryContext);
            Msg result = resolveAgent(session).call(messages, runtimeCtx).block();

            if (handle.isCancelled() || Thread.currentThread().isInterrupted()) {
                return;
            }

            if (result != null) {
                emitConclusionIfNotCancelled(session, result, tc, sink, handle);
            } else {
                TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.error("ReActAgent 未返回结果"));
                sink.tryEmitComplete();
            }
        } catch (Exception e) {
            if (handle.isCancelled() || Thread.currentThread().isInterrupted()
                    || isCancellation(e)) {
                log.info("MasterAgent loop cancelled for session={}", session.getSessionId());
                return;
            }
            log.error("MasterAgent loop error for session={}", session.getSessionId(), e);
            TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.error(friendlyError(e.getMessage())));
        }
    }

    private void emitConclusionIfNotCancelled(TroubleshootingSession session, Msg result,
                                              TroubleshootingContext tc,
                                              Sinks.Many<TroubleshootingEvent> sink,
                                              LoopTaskManager.LoopHandle handle) {
        String conclusionText = result.getTextContent();
        conclusionText = difyFallbackIfNeeded(session, conclusionText, tc, sink);
        if (handle.isCancelled()) {
            return;
        }
        session.getConversationHistory().add(
                TroubleshootingSession.ConversationTurn.builder()
                        .role("assistant").text(conclusionText).build());
        persistAndEmitConclusion(session, conclusionText, sink,
                tc.getSuccessfulDataSourceCount(), tc.getCrossVerifyResult());
        sessionFactory.persist(session);
        TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.idle());
    }

    /**
     * 用户点击停止：取消当前 Loop 并向前端推送 ERROR + IDLE（保持 SSE，可继续追问）。
     * 若 Loop 尚未 begin（竞态窗口），登记 preempt，由 startLoop 短路时自行推送。
     * @return 是否已接受取消请求
     */
    public boolean cancelLoop(String taskId) {
        if (taskId == null || taskId.isBlank()) {
            return false;
        }
        boolean wasActive = loopTaskManager.cancelActive(taskId);
        if (wasActive) {
            sinkManager.get(taskId).ifPresent(this::emitStopped);
        } else {
            // 首轮 /start 后、SSE 尚未触发 startLoop 的窗口
            loopTaskManager.preempt(taskId);
        }
        return true;
    }

    private void emitStopped(Sinks.Many<TroubleshootingEvent> sink) {
        TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.error(STOP_MESSAGE));
        TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.idle());
    }

    /** 识别 Reactor / Future 取消与线程中断引起的异常 */
    private static boolean isCancellation(Throwable e) {
        if (e == null) {
            return false;
        }
        if (e instanceof java.util.concurrent.CancellationException
                || e instanceof InterruptedException) {
            return true;
        }
        String msg = e.getMessage();
        if (msg != null) {
            String lower = msg.toLowerCase();
            if (lower.contains("interrupted") || lower.contains("cancelled")
                    || lower.contains("canceled")) {
                return true;
            }
        }
        return isCancellation(e.getCause());
    }

    // -----------------------------------------------------------------------
    // 消息构建：支持多轮对话历史 + 图片 ImageBlock
    // -----------------------------------------------------------------------

    /**
     * 构建传给 ReActAgent 的消息列表。
     * - 第一轮：系统提示（记忆上下文）+ 用户问题（含图片）
     * - 追问轮：系统提示 + 完整对话历史（交替 user/assistant）+ 当前追问
     */
    private List<Msg> buildMessages(TroubleshootingSession session, String memoryContext) {
        List<Msg> msgs = new ArrayList<>();

        List<TroubleshootingSession.ConversationTurn> history = session.getConversationHistory();

        if (history.isEmpty()) {
            String userContent = buildFirstRoundContent(session, memoryContext);
            msgs.add(buildUserMsg(userContent, session.getFirstImages()));
        } else {
            String ctxContent = buildFirstRoundContent(session, "");
            msgs.add(buildUserMsg(ctxContent, List.of()));

            // 记忆管理：只取最近 MAX_CONTEXT_TURNS 轮，避免超出 LLM context window
            List<TroubleshootingSession.ConversationTurn> limited = history.size() > MAX_CONTEXT_TURNS
                    ? history.subList(history.size() - MAX_CONTEXT_TURNS, history.size())
                    : history;

            for (TroubleshootingSession.ConversationTurn turn : limited) {
                if ("user".equals(turn.getRole())) {
                    msgs.add(buildUserMsg(turn.getText(),
                            turn.getImages() != null ? turn.getImages() : List.of()));
                } else {
                    msgs.add(Msg.builder()
                            .role(MsgRole.ASSISTANT).name("agent")
                            .textContent(turn.getText())
                            .build());
                }
            }
        }

        return msgs;
    }

    /**
     * 构建用户消息，携带可选的图片 ImageBlock。
     * AgentScope 文档推荐 Base64 以获得最佳兼容性（京东云模型网关无法拉取内网 OSS URL），
     * 故此处由后端下载 OSS 图片转 Base64Source；下载失败回退 URLSource（优于直接丢弃）。
     * 模型不支持视觉则自然忽略 ImageBlock。
     */
    private Msg buildUserMsg(String text, List<String> imageUrls) {
        if (imageUrls == null || imageUrls.isEmpty()) {
            return Msg.builder().role(MsgRole.USER).name("operator")
                    .textContent(text).build();
        }
        List<ContentBlock> blocks = new ArrayList<>();
        blocks.add(TextBlock.builder().text(text).build());
        for (String url : imageUrls) {
            blocks.add(ImageBlock.builder()
                    .source(toImageSource(url))
                    .build());
        }
        return Msg.builder().role(MsgRole.USER).name("operator")
                .content(blocks).build();
    }

    /** 下载图片转 Base64Source；失败回退 URLSource。 */
    private Source toImageSource(String url) {
        try {
            java.net.http.HttpRequest req = java.net.http.HttpRequest.newBuilder()
                    .uri(URI.create(url))
                    .timeout(java.time.Duration.ofSeconds(10))
                    .GET().build();
            java.net.http.HttpResponse<byte[]> resp = HTTP_CLIENT.send(
                    req, java.net.http.HttpResponse.BodyHandlers.ofByteArray());
            if (resp.statusCode() / 100 != 2 || resp.body() == null || resp.body().length == 0) {
                throw new IllegalStateException("status=" + resp.statusCode());
            }
            String mediaType = guessMediaType(url, resp.headers().firstValue("Content-Type").orElse(null));
            String base64 = Base64.getEncoder().encodeToString(resp.body());
            return Base64Source.builder().data(base64).mediaType(mediaType).build();
        } catch (Exception e) {
            log.warn("下载图片转 Base64 失败，回退 URLSource: {} ({})", url, e.getMessage());
            return URLSource.builder().url(url).build();
        }
    }

    /** 从 URL 扩展名或 Content-Type 推断 MIME；默认 image/jpeg。 */
    private String guessMediaType(String url, String contentType) {
        if (contentType != null && !contentType.isBlank() && contentType.toLowerCase().startsWith("image/")) {
            return contentType.toLowerCase().split(";")[0].trim();
        }
        String lower = url.toLowerCase();
        if (lower.endsWith(".png")) return "image/png";
        if (lower.endsWith(".gif")) return "image/gif";
        if (lower.endsWith(".webp")) return "image/webp";
        if (lower.endsWith(".jpg") || lower.endsWith(".jpeg")) return "image/jpeg";
        return "image/jpeg";
    }

    private String buildFirstRoundContent(TroubleshootingSession session, String memoryContext) {
        StringBuilder sb = new StringBuilder();
        sb.append("## 故障描述\n").append(session.getOriginalQuestion()).append("\n");
        sb.append("\n## 会话信息\n");
        sb.append("sessionId=").append(session.getSessionId())
          .append(", channelId=").append(session.getChannelId())
          .append(", requestId=").append(session.getRequestId()).append("\n");
        sb.append("businessTags=").append(String.join(",", session.getBusinessTags())).append("\n");

        if (session.getUserAnswers() != null && !session.getUserAnswers().isEmpty()) {
            sb.append("\n## 运营补充信息\n");
            session.getUserAnswers().forEach(ans ->
                    sb.append("A: ").append(ans.getAnswer()).append("\n"));
        }

        if (memoryContext != null && !memoryContext.isBlank()) {
            sb.append("\n## 背景知识\n").append(memoryContext);
        }
        return sb.toString();
    }

    // -----------------------------------------------------------------------
    // Memory loading (token trimming)
    // -----------------------------------------------------------------------

    private String loadMemoryContext(TroubleshootingSession session,
                                     Sinks.Many<TroubleshootingEvent> sink) {
        StringBuilder sb = new StringBuilder();

        // Layer 1: business rules (trim per-segment if too long)
        for (String tag : session.getBusinessTags()) {
            configService.getByCode(tag).ifPresent(cfg -> {
                if (cfg.getBusinessRulesMd() != null) {
                    String rules = trimBusinessRules(cfg.getBusinessRulesMd(),
                            session.getOriginalQuestion());
                    sb.append("\n### [业务:").append(tag).append("] 规则\n")
                      .append(rules).append("\n");
                }
            });
        }

        // Layer 2: Dify semantic retrieval (trim chunks)
        int difyTotalChars = 0;
        for (String tag : session.getBusinessTags()) {
            if (difyTotalChars >= DIFY_TOTAL_MAX_CHARS) break;
            Optional<String> datasetId = configService.getByCode(tag)
                    .flatMap(cfg -> Optional.ofNullable(cfg.getDifyDatasetId()));
            if (datasetId.isEmpty()) continue;

            TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.memoryLoad("dify:" + tag));
            try {
                List<DifyDocQueryTool.DifyDocChunk> chunks = difyDocQueryTool.search(
                        datasetId.get(), session.getOriginalQuestion(), tag,
                        ToolRequest.builder()
                                .requestId(session.getRequestId())
                                .sessionId(session.getSessionId())
                                .channelId(session.getChannelId())
                                .businessTag(tag).serviceNames(List.of()).build());
                if (!chunks.isEmpty()) {
                    sb.append("\n### [业务:").append(tag).append("] 相关文档\n");
                    for (DifyDocQueryTool.DifyDocChunk c : chunks) {
                        if (difyTotalChars >= DIFY_TOTAL_MAX_CHARS) break;
                        String trimmed = c.content() != null
                                ? c.content().substring(0, Math.min(c.content().length(), DIFY_CHUNK_MAX_CHARS))
                                : "";
                        sb.append("- ").append(trimmed).append("\n");
                        difyTotalChars += trimmed.length();
                    }
                }
            } catch (Exception e) {
                log.warn("Dify search failed for tag={}: {}", tag, e.getMessage());
            }
        }

        // Layer 3: historical fault cases (Top 3, trimmed)
        faultHistoryRepository.findActiveByBusinessTags(session.getBusinessTags())
                .stream().limit(3).forEach(h -> {
                    String entry = "### 历史故障: " + h.getFaultTitle() +
                            " (" + h.getFaultCategory() + ")\n" +
                            "特征: " + truncate(h.getFaultFeatures() != null
                                    ? String.join("; ", h.getFaultFeatures()) : "", FAULT_CASE_MAX_CHARS / 3) + "\n" +
                            "处置方案: " + truncate(h.getSolutionPlan(), FAULT_CASE_MAX_CHARS / 2) + "\n";
                    sb.append("\n").append(entry);
                });

        return sb.toString();
    }

    private String trimBusinessRules(String md, String question) {
        if (md.length() <= BUSINESS_RULES_MAX_CHARS) return md;
        String lower = question.toLowerCase();
        String[] sections = md.split("(?m)^##");
        StringBuilder kept = new StringBuilder();
        for (String section : sections) {
            if (section.isBlank()) continue;
            if (section.toLowerCase().contains(lower.substring(0, Math.min(lower.length(), 10)))
                    || kept.length() == 0) {
                kept.append("##").append(section);
            }
            if (kept.length() >= BUSINESS_RULES_MAX_CHARS) break;
        }
        return kept.length() > 0 ? kept.toString() : md.substring(0, BUSINESS_RULES_MAX_CHARS);
    }

    /**
     * 结论后兜底：当 LLM 给出的结论置信度低于 {@link #DIFY_FALLBACK_CONFIDENCE_THRESHOLD}
     * （工具未查到有力证据、分类不明等「不够高置信」场景），按原始问题语义检索 Dify 知识库，
     * 把匹配片段 + 原始问题喂底层 Model 单次生成，用基于知识库的新结论替换原结论。
     * 本方法用底层 Model 直接生成、不再走 ReAct，无二次兜底的死循环风险；任何 Dify/LLM
     * 异常仅记日志，回退原结论不阻断主流程。
     */
    private String difyFallbackIfNeeded(TroubleshootingSession session,
                                         String conclusionText,
                                         TroubleshootingContext tc,
                                         Sinks.Many<TroubleshootingEvent> sink) {
        FaultCategory faultCategory = FaultCategory.detect(conclusionText);
        int confidence = calcConfidence(conclusionText, faultCategory,
                tc.getSuccessfulDataSourceCount(), tc.getCrossVerifyResult());
        if (confidence >= DIFY_FALLBACK_CONFIDENCE_THRESHOLD) return conclusionText;

        // 1. 检索 Dify 知识库片段；无匹配则不兜底
        String kb = searchDifyChunks(session, sink);
        if (kb.isBlank()) return conclusionText;

        // 2. 片段 + 原始问题 + 初步结论喂底层 Model 单次重答
        TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.subAgentRunning("dify", "kb-answer"));
        try {
            String prompt = "你是购物中心运营排障助手。此前基于日志/链路工具的初步结论置信度不足，" +
                    "现已检索到知识库相关文档，请基于知识库内容回答用户原始问题，给出明确处置结论；" +
                    "若知识库不足以定论，请说明并给出建议排查方向。\n\n" +
                    "## 用户原始问题\n" + session.getOriginalQuestion() + "\n\n" +
                    "## 知识库参考\n" + kb + "\n" +
                    "## 初步结论（仅供参考，可能有误）\n" +
                    (conclusionText != null ? conclusionText : "") + "\n\n" +
                    "请直接给出最终结论，不要复述原始问题和知识库片段。";
            Msg userMsg = Msg.builder()
                    .role(MsgRole.USER).name("system")
                    .textContent(prompt)
                    .build();
            Model model = agentConfig.createModel(session.getModelName());
            ChatResponse resp = model.stream(List.of(userMsg), List.of(),
                    GenerateOptions.builder().build()).blockLast();
            String reply = extractText(resp);
            if (reply.isBlank()) {
                TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.subAgentComplete(
                        "dify", "no_data", "知识库重答为空"));
                return conclusionText;
            }
            TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.observationText("dify",
                    "基于知识库重新生成结论（" + reply.length() + " 字）"));
            TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.subAgentComplete(
                    "dify", "ok", reply.length() + " chars"));
            return reply;
        } catch (Exception e) {
            log.warn("Dify fallback LLM re-answer failed for session={}: {}",
                    session.getSessionId(), e.getMessage());
            TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.subAgentComplete(
                    "dify", "error", e.getMessage()));
            return conclusionText;
        }
    }

    /**
     * 按原始问题语义检索各 businessTag 的 Dify 知识库，拼接片段文本（每段裁到
     * {@link #DIFY_CHUNK_MAX_CHARS}，累计上限 {@link #DIFY_TOTAL_MAX_CHARS}）。空串则无匹配。
     */
    private String searchDifyChunks(TroubleshootingSession session,
                                    Sinks.Many<TroubleshootingEvent> sink) {
        StringBuilder kb = new StringBuilder();
        int totalChars = 0;
        for (String tag : session.getBusinessTags()) {
            if (totalChars >= DIFY_TOTAL_MAX_CHARS) break;
            Optional<String> datasetId = configService.getByCode(tag)
                    .flatMap(cfg -> Optional.ofNullable(cfg.getDifyDatasetId()));
            if (datasetId.isEmpty()) continue;
            try {
                List<DifyDocQueryTool.DifyDocChunk> chunks = difyDocQueryTool.search(
                        datasetId.get(), session.getOriginalQuestion(), tag,
                        ToolRequest.builder()
                                .requestId(session.getRequestId())
                                .sessionId(session.getSessionId())
                                .channelId(session.getChannelId())
                                .businessTag(tag).serviceNames(List.of()).build());
                for (DifyDocQueryTool.DifyDocChunk c : chunks) {
                    if (totalChars >= DIFY_TOTAL_MAX_CHARS) break;
                    String trimmed = c.content() != null
                            ? c.content().substring(0, Math.min(c.content().length(), DIFY_CHUNK_MAX_CHARS))
                            : "";
                    if (trimmed.isBlank()) continue;
                    kb.append("- ").append(trimmed).append("\n");
                    totalChars += trimmed.length();
                }
            } catch (Exception e) {
                log.warn("Dify search failed for tag={}: {}", tag, e.getMessage());
            }
        }
        return kb.toString();
    }

    /** 从 ChatResponse 提取纯文本（拼接所有 TextBlock） */
    private String extractText(ChatResponse resp) {
        if (resp == null || resp.getContent() == null || resp.getContent().isEmpty()) return "";
        return resp.getContent().stream()
                .filter(b -> b instanceof TextBlock)
                .map(b -> ((TextBlock) b).getText())
                .reduce("", String::concat);
    }

    private void persistAndEmitConclusion(TroubleshootingSession session,
                                           String conclusionText,
                                           Sinks.Many<TroubleshootingEvent> sink,
                                           int successfulDataSourceCount,
                                           CrossVerifyResult crossVerify) {
        FaultCategory faultCategory = FaultCategory.detect(conclusionText);
        int confidence = calcConfidence(conclusionText, faultCategory, successfulDataSourceCount, crossVerify);
        String recordId = null;

        // 1. 先落 BizOperationRecord 拿 recordId（失败则 recordId=null，不阻断后续落库与事件）
        try {
            BizOperationRecord record = BizOperationRecord.builder()
                    .sessionId(session.getSessionId()).channelId(session.getChannelId())
                    .operatorId(session.getOperatorId()).operatorName(session.getOperatorName())
                    .mallId(session.getMallId()).requestId(session.getRequestId())
                    .question(session.getOriginalQuestion()).businessTags(session.getBusinessTags())
                    .loopRounds(session.getLoopRound()).confidenceScore(confidence)
                    .faultCategory(faultCategory).conclusionText(conclusionText)
                    .conversationHistory(session.getConversationHistory().stream()
                            .map(t -> {
                                java.util.Map<String, Object> m = new java.util.LinkedHashMap<>();
                                m.put("role", t.getRole());
                                m.put("text", t.getText() != null ? t.getText() : "");
                                if (t.getImages() != null && !t.getImages().isEmpty()) {
                                    m.put("images", t.getImages());
                                }
                                return m;
                            }).toList())
                    .resolveStatus("pending").createdAt(Instant.now()).updatedAt(Instant.now())
                    .build();
            record = operationRecordRepository.save(record);
            recordId = record.getId();
        } catch (Exception e) {
            log.error("Failed to save operation record for session={}: {}", session.getSessionId(), e.getMessage(), e);
        }

        // 2. 立即写 AI 消息 + 会话元数据（必须在 CONCLUSION 事件之前，前端收到 CONCLUSION 刷新历史时立即可见）
        if (chatPersistenceCallback != null) {
            String chatSid = session.getChatSessionId() != null
                    ? session.getChatSessionId() : session.getRequestId();
            chatPersistenceCallback.saveAIMessage(chatSid, conclusionText, faultCategory, confidence, recordId);
            chatPersistenceCallback.updateSession(chatSid, faultCategory, confidence, "concluded");
        } else {
            log.error("[MasterAgent] chatPersistenceCallback 未注入，AI 消息未落库 sessionId={}", session.getSessionId());
        }

        // 3. 发 CONCLUSION 事件（此时 ChatMessage/ChatSession 已落库）
        TroubleshootingContext.emitSafe(sink, TroubleshootingEvent.conclusion(conclusionText, faultCategory, confidence, recordId));

        // 4. 高置信度案例沉淀到故障知识库（失败不影响主流程）
        if (confidence >= 80) {
            try {
                String title = conclusionText != null
                        ? conclusionText.substring(0, Math.min(50, conclusionText.length())) : "故障案例";
                faultHistoryRepository.save(FaultHistory.builder()
                        .operationRecordId(recordId)
                        .operatorId(session.getOperatorId()).mallId(session.getMallId())
                        .businessTags(session.getBusinessTags())
                        .faultCategory(faultCategory).faultTitle(title)
                        .faultFeatures(session.getBusinessTags())
                        .solutionPlan(conclusionText).confidenceScore(confidence)
                        .channelId(session.getChannelId())
                        .createdAt(Instant.now()).updatedAt(Instant.now()).build());
            } catch (Exception e) {
                log.warn("Failed to save fault history for session={}: {}", session.getSessionId(), e.getMessage());
            }
        }
    }

    /**
     * 基于实际证据质量计算可信度（0-100）：
     *   基础 50 分（有结论文本）
     *   +30   ≥1 个数据源成功取到有效数据
     *   +10   故障分类明确（非 {@link FaultCategory#UNKNOWN}）
     *   +10   结论文本详细（≥200字）
     *   交叉验证调整：
     *   +10   跨源 traceId 关联（强佐证，链路可串联）
     *   +5    多源有数据但无 traceId 关联（弱佐证，corroboratingSources≥2）
     *   -5    存在数据源结果冲突
     */
    private int calcConfidence(String conclusionText, FaultCategory faultCategory,
                               int successfulDataSourceCount, CrossVerifyResult cv) {
        int score = 50;
        if (successfulDataSourceCount >= 1) score += 30;
        if (faultCategory != FaultCategory.UNKNOWN) score += 10;
        if (conclusionText != null && conclusionText.length() >= 200) score += 10;
        if (cv != null) {
            if (cv.hasTraceIdLink()) {
                score += 10;
            } else if (cv.corroboratingSources() >= 2) {
                score += 5;
            }
            if (cv.conflicts() != null && !cv.conflicts().isEmpty()) score -= 5;
        }
        return Math.max(0, Math.min(score, 100));
    }

    private String truncate(String text, int maxLen) {
        if (text == null) return "";
        return text.length() <= maxLen ? text : text.substring(0, maxLen) + "...";
    }

    /** 将技术性异常信息转换为用户友好的中文提示 */
    private String friendlyError(String msg) {
        if (msg == null) return "AI 服务出现异常，请稍后重试";
        String lower = msg.toLowerCase();
        if (lower.contains("retries exhausted") || lower.contains("retry")) return "AI 服务暂时繁忙，请稍后重试";
        if (lower.contains("rate limit") || lower.contains("429"))          return "请求过于频繁，请稍后重试";
        if (lower.contains("timeout") || lower.contains("timed out"))       return "AI 响应超时，请稍后重试";
        if (lower.contains("connection") || lower.contains("connect"))      return "网络连接异常，请稍后重试";
        if (lower.contains("context length") || lower.contains("token"))    return "对话内容过长，请新建对话后重试";
        return "AI 推理过程出现异常，请稍后重试";
    }
}
