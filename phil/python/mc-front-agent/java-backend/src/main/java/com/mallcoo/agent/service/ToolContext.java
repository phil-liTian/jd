package com.mallcoo.agent.service;

import java.util.Map;
import java.util.Set;

public record ToolContext(
        String sessionId,
        Set<String> requestUrls,
        Map<String, Map<String, Object>> requestsByUrl
) {}
