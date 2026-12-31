package com.mallcoo.agent.api;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.mallcoo.agent.model.DiagnosisSession;
import com.mallcoo.agent.service.AgentService;
import com.mallcoo.agent.service.MallcooClient;
import com.mallcoo.agent.service.SessionService;
import com.mallcoo.agent.service.SseSink;
import com.mallcoo.agent.service.ToolBridge;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.validation.Valid;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;
import org.springframework.web.servlet.mvc.method.annotation.SseEmitter;

import java.util.Map;

@RestController
@RequestMapping("/api")
public class AgentController {
    private final AgentService agents;
    private final MallcooClient mallcoo;
    private final SessionService sessions;
    private final ToolBridge tools;
    private final ObjectMapper mapper;

    public AgentController(AgentService agents, MallcooClient mallcoo, SessionService sessions,
                           ToolBridge tools, ObjectMapper mapper) {
        this.agents = agents;
        this.mallcoo = mallcoo;
        this.sessions = sessions;
        this.tools = tools;
        this.mapper = mapper;
    }

    @PostMapping(value = "/analyze", produces = MediaType.TEXT_EVENT_STREAM_VALUE)
    public ResponseEntity<SseEmitter> analyze(@Valid @RequestBody ApiDtos.AnalyzeRequest request,
                                               HttpServletRequest servletRequest) {
        String userId = mallcoo.requireUserId(servletRequest);
        SseEmitter emitter = new SseEmitter(0L);
        agents.analyze(request, userId, new SseSink(emitter, mapper));
        return sse(emitter);
    }

    @PostMapping(value = "/chat", produces = MediaType.TEXT_EVENT_STREAM_VALUE)
    public ResponseEntity<SseEmitter> chat(@Valid @RequestBody ApiDtos.ChatRequest request,
                                            HttpServletRequest servletRequest) {
        String userId = mallcoo.requireUserId(servletRequest);
        DiagnosisSession session = sessions.require(request.sessionId(), userId);
        SseEmitter emitter = new SseEmitter(0L);
        agents.chat(session, request.message(), new SseSink(emitter, mapper));
        return sse(emitter);
    }

    @PostMapping("/tool_result")
    public Map<String, Boolean> toolResult(@Valid @RequestBody ApiDtos.ToolResultRequest request) {
        if (!tools.submit(request.sessionId(), request.callId(), request.result())) {
            throw new ApiException(HttpStatus.CONFLICT, "no pending tool call for this call_id");
        }
        return Map.of("ok", true);
    }

    private ResponseEntity<SseEmitter> sse(SseEmitter emitter) {
        return ResponseEntity.ok()
                .header(HttpHeaders.CACHE_CONTROL, "no-cache")
                .header("X-Accel-Buffering", "no")
                .contentType(MediaType.TEXT_EVENT_STREAM)
                .body(emitter);
    }
}
