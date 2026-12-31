package com.mallcoo.agent.service;

import org.junit.jupiter.api.Test;

import java.util.Map;
import java.util.Set;
import java.util.stream.Collectors;

import static org.junit.jupiter.api.Assertions.assertEquals;

class ToolDefinitionsTest {
    @Test
    @SuppressWarnings("unchecked")
    void exposesCompatibleToolNames() {
        Set<String> names = ToolDefinitions.specs().stream()
                .map(spec -> (Map<String, Object>) spec.get("function"))
                .map(function -> String.valueOf(function.get("name")))
                .collect(Collectors.toSet());
        assertEquals(Set.of("capture_console", "capture_network", "read_dom", "replay_request"), names);
        assertEquals(Set.of("capture_console", "capture_network", "read_dom"), ToolDefinitions.REMOTE);
    }
}
