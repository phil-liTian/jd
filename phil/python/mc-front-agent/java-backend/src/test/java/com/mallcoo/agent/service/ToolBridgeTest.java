package com.mallcoo.agent.service;

import org.junit.jupiter.api.Test;

import java.util.Map;

import static org.junit.jupiter.api.Assertions.assertFalse;

class ToolBridgeTest {
    @Test
    void unknownCallIdIsRejected() {
        ToolBridge bridge = new ToolBridge(new ReplayRequestTool(org.springframework.web.reactive.function.client.WebClient.builder()));
        assertFalse(bridge.submit("session", "missing", Map.of("status", "ok")));
    }
}
