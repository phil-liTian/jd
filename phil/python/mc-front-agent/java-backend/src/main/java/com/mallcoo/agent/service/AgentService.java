package com.mallcoo.agent.service;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.mallcoo.agent.api.ApiDtos;
import com.mallcoo.agent.model.ChatMessage;
import com.mallcoo.agent.model.DiagnosisSession;
import com.mallcoo.agent.repository.ChatMessageRepository;
import com.mallcoo.agent.repository.DiagnosisSessionRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.Executor;

@Service
public class AgentService {
    private static final Logger log = LoggerFactory.getLogger(AgentService.class);
    private static final int MAX_ROUNDS = 3;

    private final DiagnosisSessionRepository sessions;
    private final ChatMessageRepository messages;
    private final DifyKnowledgeService knowledge;
    private final OpenAiCompatibleClient llm;
    private final ToolBridge tools;
    private final ObjectMapper mapper;
    private final Executor executor;

    public AgentService(DiagnosisSessionRepository sessions, ChatMessageRepository messages,
                        DifyKnowledgeService knowledge, OpenAiCompatibleClient llm,
                        ToolBridge tools, ObjectMapper mapper,
                        @Qualifier("agentExecutor") Executor executor) {
        this.sessions = sessions;
        this.messages = messages;
        this.knowledge = knowledge;
        this.llm = llm;
        this.tools = tools;
        this.mapper = mapper;
        this.executor = executor;
    }

    public void analyze(ApiDtos.AnalyzeRequest request, String userId, SseSink sink) {
        executor.execute(() -> {
            try {
                DiagnosisSession session = new DiagnosisSession();
                session.setUserId(userId);
                session.setDescription(blankToNull(request.description()));
                sessions.save(session);
                sink.event("__SESSION__", Map.of("session_id", session.getId()));

                List<Map<String, Object>> snapshots = request.requests().stream().map(this::snapshotMap).toList();
                List<Map<String, Object>> matched = knowledge.search(
                        request.description() == null || request.description().isBlank() ? request.pageUrl() : request.description());
                String userContent = "页面:" + request.pageUrl() + "\n"
                        + (request.description() == null || request.description().isBlank() ? "" : "描述:" + request.description() + "\n")
                        + "\n接口请求快照:\n" + mapper.writerWithDefaultPrettyPrinter().writeValueAsString(snapshots)
                        + kbContext(matched);
                List<Map<String, Object>> conversation = new ArrayList<>();
                conversation.add(message("system", Prompts.ANALYZE));
                conversation.add(message("user", userContent));
                runLoop(conversation, toolContext(session.getId(), snapshots), sink);
                sink.done();
            } catch (Exception exception) {
                log.error("Analyze stream failed", exception);
                sink.error("agent_error", exception.getMessage());
                sink.done();
            }
        });
    }

    public void chat(DiagnosisSession session, String input, SseSink sink) {
        executor.execute(() -> {
            try {
                List<ChatMessage> history = messages.findBySessionIdOrderByCreatedAtAsc(session.getId());
                List<Map<String, Object>> conversation = new ArrayList<>();
                String system = Prompts.CHAT + kbContext(knowledge.search(input));
                conversation.add(message("system", system));
                history.forEach(item -> conversation.add(message(item.getRole(), item.getContent())));
                conversation.add(message("user", input));

                ChatMessage userMessage = new ChatMessage();
                userMessage.setSessionId(session.getId());
                userMessage.setRole("user");
                userMessage.setContent(input);
                messages.save(userMessage);
                if (session.getDescription() == null) {
                    session.setDescription(input.substring(0, Math.min(input.length(), 30)));
                    sessions.save(session);
                }

                String response = runLoop(conversation, toolContext(session.getId(), List.of()), sink);
                ChatMessage assistant = new ChatMessage();
                assistant.setSessionId(session.getId());
                assistant.setRole("assistant");
                assistant.setContent(response);
                messages.save(assistant);
                sink.done();
            } catch (Exception exception) {
                log.error("Chat stream failed", exception);
                sink.error("agent_error", exception.getMessage());
                sink.done();
            }
        });
    }

    private String runLoop(List<Map<String, Object>> conversation, ToolContext context, SseSink sink)
            throws JsonProcessingException {
        StringBuilder fullResponse = new StringBuilder();
        int round = 0;
        while (true) {
            boolean enableTools = round < MAX_ROUNDS;
            if (!enableTools) {
                conversation.add(message("user", "已达到工具调用上限,请基于现有信息给出最终诊断。"));
            }
            OpenAiCompatibleClient.ChatTurn turn = llm.stream(conversation, enableTools, delta -> {
                fullResponse.append(delta);
                sink.text(delta);
            });
            round++;

            Map<String, Object> assistant = message("assistant", turn.content());
            if (!turn.toolCalls().isEmpty()) {
                assistant.put("tool_calls", turn.toolCalls().stream().map(OpenAiCompatibleClient.ToolCall::asOpenAi).toList());
            }
            conversation.add(assistant);
            if (turn.toolCalls().isEmpty() || round > MAX_ROUNDS) break;

            for (OpenAiCompatibleClient.ToolCall call : turn.toolCalls()) {
                long start = System.nanoTime();
                Map<String, Object> result = ToolDefinitions.REMOTE.contains(call.name())
                        ? tools.callPlugin(context.sessionId(), call.id(), call.name(), call.arguments(), sink)
                        : tools.callLocal(call.name(), call.arguments(), context);
                long duration = (System.nanoTime() - start) / 1_000_000;
                Map<String, Object> event = new LinkedHashMap<>();
                event.put("call_id", call.id());
                event.put("tool_name", call.name());
                event.put("status", result.getOrDefault("status", "error"));
                event.put("result", result.get("result"));
                event.put("error", result.get("error"));
                event.put("duration_ms", duration);
                sink.event("__TOOL_RESULT__", event);

                Map<String, Object> toolMessage = message("tool", mapper.writeValueAsString(result));
                toolMessage.put("tool_call_id", call.id());
                conversation.add(toolMessage);
            }
        }
        return fullResponse.toString();
    }

    private Map<String, Object> snapshotMap(ApiDtos.RequestSnapshot snapshot) {
        Map<String, Object> value = new LinkedHashMap<>();
        value.put("url", snapshot.url());
        value.put("method", snapshot.method());
        value.put("status", snapshot.status());
        value.put("response_body", snapshot.responseBody());
        return value;
    }

    private ToolContext toolContext(String sessionId, List<Map<String, Object>> snapshots) {
        Set<String> urls = new LinkedHashSet<>();
        Map<String, Map<String, Object>> byUrl = new LinkedHashMap<>();
        for (Map<String, Object> item : snapshots) {
            String url = String.valueOf(item.getOrDefault("url", ""));
            if (!url.isBlank()) {
                urls.add(url);
                byUrl.put(url, item);
            }
        }
        return new ToolContext(sessionId, urls, byUrl);
    }

    private String kbContext(List<Map<String, Object>> matched) {
        if (matched.isEmpty()) return "";
        StringBuilder text = new StringBuilder("\n\n【知识库相关经验】\n");
        for (Map<String, Object> item : matched) {
            text.append("- 来源:").append(item.getOrDefault("document_name", "知识库")).append('\n');
            text.append("  片段:").append(item.getOrDefault("content", "")).append('\n');
        }
        return text.toString();
    }

    private Map<String, Object> message(String role, String content) {
        Map<String, Object> value = new LinkedHashMap<>();
        value.put("role", role);
        value.put("content", content == null ? "" : content);
        return value;
    }

    private String blankToNull(String value) {
        return value == null || value.isBlank() ? null : value;
    }
}
