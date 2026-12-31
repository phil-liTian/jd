package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.storage.document.QueryAudit;
import cn.mallcoo.ai.storage.repository.QueryAuditRepository;
import jakarta.servlet.http.HttpServletRequest;
import lombok.RequiredArgsConstructor;
import org.springframework.data.domain.*;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.Instant;
import java.util.Map;

@RestController
@RequestMapping("/api/audit")
@RequiredArgsConstructor
public class AuditController {

    private final QueryAuditRepository auditRepository;
    private final MongoTemplate mongoTemplate;
    private final CurrentUserResolver currentUserResolver;

    @GetMapping
    public ResponseEntity<Map<String, Object>> list(
            HttpServletRequest req,
            @RequestParam(required = false) String sessionId,
            @RequestParam(required = false) String requestId,
            @RequestParam(required = false) String channelId,
            @RequestParam(required = false) String toolType,
            @RequestParam(required = false) String statusCode,
            @RequestParam(required = false) String businessTag,
            @RequestParam(required = false) String startDate,
            @RequestParam(required = false) String endDate,
            @RequestParam(defaultValue = "0") int page,
            @RequestParam(defaultValue = "20") int size) {

        // 仅校验登录；审计为团队共享全量视图，不按当前 mp_session 派生的 operatorId/mallId 隔离
        if (currentUserResolver.resolve(req) == null) {
            return ResponseEntity.status(401).body(Map.of("error", "未登录"));
        }

        Query q = new Query();
        if (sessionId != null)   q.addCriteria(Criteria.where("sessionId").is(sessionId));
        if (requestId != null)   q.addCriteria(Criteria.where("requestId").is(requestId));
        if (channelId != null)   q.addCriteria(Criteria.where("channelId").is(channelId));
        if (toolType != null)    q.addCriteria(Criteria.where("toolType").is(toolType));
        if (statusCode != null)  q.addCriteria(Criteria.where("statusCode").is(statusCode));
        if (businessTag != null) q.addCriteria(Criteria.where("businessTag").is(businessTag));
        if (startDate != null || endDate != null) {
            Criteria timeCriteria = Criteria.where("createdAt");
            if (startDate != null) timeCriteria = timeCriteria.gte(Instant.parse(startDate));
            if (endDate != null)   timeCriteria = timeCriteria.lte(Instant.parse(endDate));
            q.addCriteria(timeCriteria);
        }

        long total = mongoTemplate.count(q, QueryAudit.class);
        q.with(PageRequest.of(page, size, Sort.by(Sort.Direction.DESC, "createdAt")));
        var items = mongoTemplate.find(q, QueryAudit.class);
        return ResponseEntity.ok(Map.of("total", total, "page", page, "size", size, "items", items));
    }
}
