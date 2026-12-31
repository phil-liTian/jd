package com.mallcoo.agent.service;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.springframework.web.servlet.mvc.method.annotation.SseEmitter;

import java.io.IOException;
import java.util.Map;
import java.util.concurrent.atomic.AtomicBoolean;

public class SseSink {
    private final SseEmitter emitter;
    private final ObjectMapper mapper;
    private final AtomicBoolean closed = new AtomicBoolean(false);

    public SseSink(SseEmitter emitter, ObjectMapper mapper) {
        this.emitter = emitter;
        this.mapper = mapper;
        emitter.onCompletion(() -> closed.set(true));
        emitter.onTimeout(() -> closed.set(true));
        emitter.onError(error -> closed.set(true));
    }

    public synchronized void text(String delta) {
        send(delta);
    }

    public synchronized void event(String name, Map<String, ?> data) {
        try {
            send(name + mapper.writeValueAsString(data));
        } catch (JsonProcessingException exception) {
            error("serialization_error", exception.getMessage());
        }
    }

    public synchronized void error(String code, String message) {
        if (!closed.get()) {
            try {
                send("__ERROR__" + mapper.writeValueAsString(Map.of(
                        "code", code,
                        "message", message == null ? "unknown error" : message
                )));
            } catch (JsonProcessingException ignored) {
                complete();
            }
        }
    }

    public synchronized void done() {
        send("[DONE]");
        complete();
    }

    public synchronized void complete() {
        if (closed.compareAndSet(false, true)) {
            emitter.complete();
        }
    }

    private void send(String data) {
        if (closed.get()) return;
        try {
            emitter.send(SseEmitter.event().data(data));
        } catch (IOException | IllegalStateException exception) {
            closed.set(true);
            emitter.completeWithError(exception);
        }
    }
}
