package com.mallcoo.agent.service;

import org.springframework.stereotype.Service;

import java.util.LinkedHashMap;
import java.util.Map;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.TimeUnit;

@Service
public class ToolBridge {
    private final ConcurrentHashMap<Key, CompletableFuture<Map<String, Object>>> pending = new ConcurrentHashMap<>();
    private final ReplayRequestTool replayRequestTool;

    public ToolBridge(ReplayRequestTool replayRequestTool) {
        this.replayRequestTool = replayRequestTool;
    }

    public Map<String, Object> callPlugin(String sessionId, String callId, String toolName,
                                          Map<String, Object> args, SseSink sink) {
        Map<String, Object> first = callOnce(sessionId, callId, toolName, args, sink, false);
        if ("ok".equals(first.get("status"))) return first;
        Map<String, Object> retry = callOnce(sessionId, callId + "_retry", toolName, args, sink, true);
        if ("ok".equals(retry.get("status"))) return retry;
        return result("error", null, "tool timeout after retry");
    }

    private Map<String, Object> callOnce(String sessionId, String callId, String toolName,
                                         Map<String, Object> args, SseSink sink, boolean retry) {
        Key key = new Key(sessionId, callId);
        CompletableFuture<Map<String, Object>> future = new CompletableFuture<>();
        pending.put(key, future);
        sink.event("__TOOL_CALL__", Map.of(
                "call_id", callId,
                "tool_name", toolName,
                "args", args,
                "retry", retry
        ));
        try {
            return future.get(30, TimeUnit.SECONDS);
        } catch (Exception exception) {
            return result("error", null, "tool timeout");
        } finally {
            pending.remove(key);
        }
    }

    public boolean submit(String sessionId, String callId, Map<String, Object> result) {
        CompletableFuture<Map<String, Object>> future = pending.get(new Key(sessionId, callId));
        return future != null && !future.isDone() && future.complete(result);
    }

    public Map<String, Object> callLocal(String toolName, Map<String, Object> args, ToolContext context) {
        if ("replay_request".equals(toolName)) return replayRequestTool.run(args, context);
        return result("error", null, "tool " + toolName + " is not local-executable");
    }

    private Map<String, Object> result(String status, Object value, String error) {
        Map<String, Object> result = new LinkedHashMap<>();
        result.put("status", status);
        result.put("result", value);
        result.put("error", error);
        return result;
    }

    private record Key(String sessionId, String callId) {}
}
