package com.mallcoo.agent.api;

import jakarta.validation.Valid;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;

import java.util.List;
import java.util.Map;

public final class ApiDtos {
    private ApiDtos() {}

    public record RequestSnapshot(
            @NotBlank String url,
            @NotBlank String method,
            int status,
            Object responseBody
    ) {}

    public record AnalyzeRequest(
            @NotBlank String pageUrl,
            String description,
            @NotEmpty List<@Valid RequestSnapshot> requests
    ) {}

    public record ChatRequest(@NotBlank String sessionId, @NotBlank String message) {}

    public record ToolResultRequest(
            @NotBlank String sessionId,
            @NotBlank String callId,
            @NotNull Map<String, Object> result
    ) {}

    public record LoginRequest(@NotBlank String username, @NotBlank String password) {}
    public record LoginResponse(String accessToken, String tokenType, String username, String role) {}
    public record MeResponse(String id, String username, String role, boolean isActive) {}

    public record SessionCreateResponse(String id, String createdAt) {}
    public record SessionListItem(String id, String description, String createdAt) {}
    public record SessionListResponse(List<SessionListItem> items, long total, int page, int pageSize) {}
    public record ChatMessageOut(String id, String role, String content, String createdAt) {}
    public record SessionDetail(String id, String description, String createdAt, List<ChatMessageOut> messages) {}
}
