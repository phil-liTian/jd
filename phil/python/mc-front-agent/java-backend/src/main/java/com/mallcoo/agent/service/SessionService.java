package com.mallcoo.agent.service;

import com.mallcoo.agent.api.ApiDtos;
import com.mallcoo.agent.api.ApiException;
import com.mallcoo.agent.model.ChatMessage;
import com.mallcoo.agent.model.DiagnosisSession;
import com.mallcoo.agent.repository.ChatMessageRepository;
import com.mallcoo.agent.repository.DiagnosisSessionRepository;
import org.springframework.data.domain.Page;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Sort;
import org.springframework.http.HttpStatus;
import org.springframework.stereotype.Service;

import java.time.Instant;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;

@Service
public class SessionService {
    private static final DateTimeFormatter FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")
            .withZone(ZoneId.of("Asia/Shanghai"));
    private final DiagnosisSessionRepository sessions;
    private final ChatMessageRepository messages;

    public SessionService(DiagnosisSessionRepository sessions, ChatMessageRepository messages) {
        this.sessions = sessions;
        this.messages = messages;
    }

    public DiagnosisSession require(String id, String userId) {
        return sessions.findByIdAndUserId(id, userId)
                .orElseThrow(() -> new ApiException(HttpStatus.NOT_FOUND, "Session not found"));
    }

    public ApiDtos.SessionCreateResponse create(String userId) {
        DiagnosisSession session = new DiagnosisSession();
        session.setUserId(userId);
        sessions.save(session);
        return new ApiDtos.SessionCreateResponse(session.getId(), format(session.getCreatedAt()));
    }

    public ApiDtos.SessionListResponse list(String userId, int page, int pageSize) {
        Page<DiagnosisSession> result = sessions.findByUserId(userId, PageRequest.of(
                page - 1, pageSize, Sort.by(Sort.Direction.DESC, "createdAt")));
        return new ApiDtos.SessionListResponse(
                result.getContent().stream().map(item -> new ApiDtos.SessionListItem(
                        item.getId(), item.getDescription(), format(item.getCreatedAt()))).toList(),
                result.getTotalElements(), page, pageSize);
    }

    public ApiDtos.SessionDetail detail(String id, String userId) {
        DiagnosisSession session = require(id, userId);
        return new ApiDtos.SessionDetail(
                session.getId(), session.getDescription(), format(session.getCreatedAt()),
                messages.findBySessionIdOrderByCreatedAtAsc(id).stream().map(this::out).toList());
    }

    public void delete(String id, String userId) {
        DiagnosisSession session = require(id, userId);
        messages.deleteBySessionId(id);
        sessions.delete(session);
    }

    private ApiDtos.ChatMessageOut out(ChatMessage message) {
        return new ApiDtos.ChatMessageOut(message.getId(), message.getRole(), message.getContent(), format(message.getCreatedAt()));
    }

    private String format(Instant value) {
        return FORMATTER.format(value);
    }
}
