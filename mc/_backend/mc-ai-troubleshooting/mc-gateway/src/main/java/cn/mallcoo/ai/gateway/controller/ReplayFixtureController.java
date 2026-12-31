package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.agent.replay.FixtureImportRequest;
import cn.mallcoo.ai.agent.replay.FixtureImportResult;
import cn.mallcoo.ai.agent.replay.FixtureImporter;
import cn.mallcoo.ai.agent.replay.ReplayResult;
import cn.mallcoo.ai.agent.replay.ReplaySemiExecutor;
import cn.mallcoo.ai.gateway.dto.replay.FixtureImportFromRecordDto;
import cn.mallcoo.ai.gateway.dto.replay.FixtureImportRequestDto;
import cn.mallcoo.ai.gateway.dto.replay.FixtureUpdateRequestDto;
import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.storage.document.BizOperationRecord;
import cn.mallcoo.ai.storage.document.FaultCategory;
import cn.mallcoo.ai.storage.document.ReplayFixture;
import cn.mallcoo.ai.storage.repository.ReplayFixtureRepository;
import cn.mallcoo.ai.storage.replay.FixtureSource;
import cn.mallcoo.ai.storage.replay.FixtureStatus;
import com.fasterxml.jackson.databind.ObjectMapper;
import jakarta.servlet.http.HttpServletRequest;
import lombok.RequiredArgsConstructor;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.Instant;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/replay")
@RequiredArgsConstructor
public class ReplayFixtureController {

    private static final String REASON_BAD_FEEDBACK = "bad_feedback";
    private static final String REASON_LOW_CONFIDENCE = "low_confidence";
    private static final String REASON_UNKNOWN_CATEGORY = "unknown_category";
    private static final String AGENT_FEEDBACK_BAD = "bad";
    private static final int LOW_CONFIDENCE_THRESHOLD = 80;

    private final ReplayFixtureRepository replayFixtureRepository;
    private final FixtureImporter fixtureImporter;
    private final ReplaySemiExecutor replaySemiExecutor;
    private final MongoTemplate mongoTemplate;
    private final CurrentUserResolver currentUserResolver;
    private final ObjectMapper objectMapper;

    // ---- 用例库（团队共享，不按 operatorId 过滤）----

    @GetMapping("/fixtures")
    public ResponseEntity<?> listFixtures(
            HttpServletRequest req,
            @RequestParam(required = false) String status,
            @RequestParam(required = false) String businessTag,
            @RequestParam(required = false) String tag,
            @RequestParam(required = false) String keyword,
            @RequestParam(defaultValue = "0") int page,
            @RequestParam(defaultValue = "20") int size) {

        CurrentUser user = requireUser(req);
        if (user == null) {
            return unauthorized();
        }

        Query q;
        try {
            q = buildFixtureListQuery(status, businessTag, tag, keyword);
        } catch (IllegalArgumentException e) {
            return badRequest(e.getMessage());
        }
        long total = mongoTemplate.count(q, ReplayFixture.class);
        q.with(PageRequest.of(page, size, Sort.by(Sort.Direction.DESC, "updatedAt")));
        List<ReplayFixture> items = mongoTemplate.find(q, ReplayFixture.class);
        return ResponseEntity.ok(Map.of("total", total, "page", page, "size", size, "items", items));
    }

    @GetMapping("/fixtures/{id}")
    public ResponseEntity<?> getFixture(@PathVariable String id, HttpServletRequest req) {
        CurrentUser user = requireUser(req);
        if (user == null) {
            return unauthorized();
        }
        return replayFixtureRepository.findById(id)
                .<ResponseEntity<?>>map(ResponseEntity::ok)
                .orElseGet(() -> ResponseEntity.notFound().build());
    }

    @PostMapping("/fixtures/import")
    public ResponseEntity<?> importFromSession(
            @RequestBody FixtureImportRequestDto body, HttpServletRequest req) {

        CurrentUser user = requireUser(req);
        if (user == null) {
            return unauthorized();
        }
        if (body.getSessionId() == null || body.getSessionId().isBlank()) {
            return badRequest("sessionId 不能为空");
        }
        try {
            FixtureImportRequest importReq = toImportRequest(body);
            importReq.setSource(FixtureSource.IMPORT_SESSION);
            FixtureImportResult result = fixtureImporter.importFromSession(
                    importReq, user.operatorId(), user.operatorName());
            return ResponseEntity.ok(result);
        } catch (IllegalArgumentException e) {
            return badRequest(e.getMessage());
        }
    }

    @PostMapping("/fixtures/import-from-record")
    public ResponseEntity<?> importFromRecord(
            @RequestBody FixtureImportFromRecordDto body, HttpServletRequest req) {

        CurrentUser user = requireUser(req);
        if (user == null) {
            return unauthorized();
        }
        if (body.getOperationRecordId() == null || body.getOperationRecordId().isBlank()) {
            return badRequest("operationRecordId 不能为空");
        }
        try {
            FixtureImportRequest importReq = toImportRequest(body);
            FixtureImportResult result = fixtureImporter.importFromRecord(
                    body.getOperationRecordId(), importReq,
                    user.operatorId(), user.operatorName());
            return ResponseEntity.ok(result);
        } catch (IllegalArgumentException e) {
            return badRequest(e.getMessage());
        }
    }

    @PutMapping("/fixtures/{id}")
    public ResponseEntity<?> updateFixture(
            @PathVariable String id,
            @RequestBody FixtureUpdateRequestDto body,
            HttpServletRequest req) {

        CurrentUser user = requireUser(req);
        if (user == null) {
            return unauthorized();
        }
        Optional<ReplayFixture> opt = replayFixtureRepository.findById(id);
        if (opt.isEmpty()) {
            return ResponseEntity.notFound().build();
        }
        ReplayFixture fixture = opt.get();
        fixture.setTitle(body.getTitle());
        fixture.setDescription(body.getDescription());
        fixture.setTags(body.getTags());
        fixture.setExpectation(body.getExpectation());
        fixture.setUpdatedAt(Instant.now());
        replayFixtureRepository.save(fixture);
        return ResponseEntity.ok(fixture);
    }

    @PatchMapping("/fixtures/{id}/status")
    public ResponseEntity<?> patchStatus(
            @PathVariable String id,
            @RequestBody Map<String, String> body,
            HttpServletRequest req) {

        CurrentUser user = requireUser(req);
        if (user == null) {
            return unauthorized();
        }
        String statusStr = body.get("status");
        if (statusStr == null || statusStr.isBlank()) {
            return badRequest("status 不能为空");
        }
        FixtureStatus newStatus;
        try {
            newStatus = FixtureStatus.valueOf(statusStr.trim().toUpperCase());
        } catch (IllegalArgumentException e) {
            return badRequest("无效的状态: " + statusStr);
        }
        Optional<ReplayFixture> opt = replayFixtureRepository.findById(id);
        if (opt.isEmpty()) {
            return ResponseEntity.notFound().build();
        }
        ReplayFixture fixture = opt.get();
        fixture.setStatus(newStatus);
        fixture.setUpdatedAt(Instant.now());
        replayFixtureRepository.save(fixture);
        return ResponseEntity.ok(fixture);
    }

    @DeleteMapping("/fixtures/{id}")
    public ResponseEntity<?> deleteFixture(@PathVariable String id, HttpServletRequest req) {
        CurrentUser user = requireUser(req);
        if (user == null) {
            return unauthorized();
        }
        Optional<ReplayFixture> opt = replayFixtureRepository.findById(id);
        if (opt.isEmpty()) {
            return ResponseEntity.notFound().build();
        }
        ReplayFixture fixture = opt.get();
        if (fixture.getStatus() != FixtureStatus.DRAFT) {
            return forbidden("仅 DRAFT 状态的用例可删除");
        }
        if (!user.operatorId().equals(fixture.getCreatedBy())) {
            return forbidden("仅创建者可删除该用例");
        }
        replayFixtureRepository.delete(fixture);
        return ResponseEntity.ok(Map.of("deleted", true));
    }

    @GetMapping("/fixtures/{id}/export")
    public ResponseEntity<?> exportFixture(@PathVariable String id, HttpServletRequest req) {
        CurrentUser user = requireUser(req);
        if (user == null) {
            return unauthorized();
        }
        Optional<ReplayFixture> opt = replayFixtureRepository.findById(id);
        if (opt.isEmpty()) {
            return ResponseEntity.notFound().build();
        }
        try {
            byte[] json = objectMapper.writeValueAsBytes(opt.get());
            return ResponseEntity.ok()
                    .header(HttpHeaders.CONTENT_DISPOSITION,
                            "attachment; filename=\"fixture-" + id + ".json\"")
                    .contentType(MediaType.APPLICATION_JSON)
                    .body(json);
        } catch (Exception e) {
            return badRequest("导出失败: " + e.getMessage());
        }
    }

    @PostMapping("/fixtures/{id}/replay")
    public ResponseEntity<?> replayFixture(@PathVariable String id, HttpServletRequest req) {
        CurrentUser user = requireUser(req);
        if (user == null) {
            return unauthorized();
        }
        Optional<ReplayFixture> opt = replayFixtureRepository.findById(id);
        if (opt.isEmpty()) {
            return ResponseEntity.notFound().build();
        }
        ReplayResult result = replaySemiExecutor.execute(opt.get());
        return ResponseEntity.ok(result);
    }

    // ---- 导入候选（仅当前用户的排障记录）----

    @GetMapping("/import-candidates")
    public ResponseEntity<?> importCandidates(
            HttpServletRequest req,
            @RequestParam(required = false) String reason,
            @RequestParam(defaultValue = "0") int page,
            @RequestParam(defaultValue = "20") int size) {

        CurrentUser user = requireUser(req);
        if (user == null) {
            return unauthorized();
        }
        if (reason == null || reason.isBlank()) {
            return badRequest("reason 不能为空");
        }
        if (!isValidReason(reason)) {
            return badRequest("无效的 reason: " + reason);
        }

        Query q = buildCandidateQuery(user.operatorId(), reason);
        long total = mongoTemplate.count(q, BizOperationRecord.class);
        q.with(PageRequest.of(page, size, Sort.by(Sort.Direction.DESC, "createdAt")));
        List<BizOperationRecord> records = mongoTemplate.find(q, BizOperationRecord.class);
        List<Map<String, Object>> items = records.stream()
                .map(this::toCandidateItem)
                .toList();
        return ResponseEntity.ok(Map.of("total", total, "page", page, "size", size, "items", items));
    }

    // ---- 内部实现 ----

    private Query buildFixtureListQuery(String status, String businessTag, String tag, String keyword) {
        Query q = new Query();
        if (status != null && !status.isBlank()) {
            try {
                q.addCriteria(Criteria.where("status").is(
                        FixtureStatus.valueOf(status.trim().toUpperCase())));
            } catch (IllegalArgumentException e) {
                throw new IllegalArgumentException("无效的状态: " + status);
            }
        }
        if (businessTag != null && !businessTag.isBlank()) {
            q.addCriteria(Criteria.where("businessTags").is(businessTag));
        }
        if (tag != null && !tag.isBlank()) {
            q.addCriteria(Criteria.where("tags").is(tag));
        }
        if (keyword != null && !keyword.isBlank()) {
            // title / question 正则匹配，便于运营按关键词检索
            q.addCriteria(new Criteria().orOperator(
                    Criteria.where("title").regex(keyword, "i"),
                    Criteria.where("question").regex(keyword, "i")));
        }
        return q;
    }

    private Query buildCandidateQuery(String operatorId, String reason) {
        Query q = new Query();
        q.addCriteria(Criteria.where("operatorId").is(operatorId));
        switch (reason) {
            case REASON_BAD_FEEDBACK ->
                    q.addCriteria(Criteria.where("agentFeedback").is(AGENT_FEEDBACK_BAD));
            case REASON_LOW_CONFIDENCE ->
                    q.addCriteria(Criteria.where("confidenceScore").lt(LOW_CONFIDENCE_THRESHOLD));
            case REASON_UNKNOWN_CATEGORY ->
                    q.addCriteria(Criteria.where("faultCategory").is(FaultCategory.UNKNOWN));
            default -> { /* isValidReason 已拦截 */ }
        }
        return q;
    }

    private Map<String, Object> toCandidateItem(BizOperationRecord record) {
        boolean alreadyImported = replayFixtureRepository
                .findFirstBySourceSessionId(record.getSessionId())
                .isPresent();
        Map<String, Object> item = new LinkedHashMap<>();
        item.put("sessionId", record.getSessionId());
        item.put("operationRecordId", record.getId());
        item.put("question", record.getQuestion());
        item.put("agentFeedback", record.getAgentFeedback());
        item.put("feedbackReason", record.getFeedbackReason());
        item.put("confidenceScore", record.getConfidenceScore());
        item.put("faultCategory", record.getFaultCategory());
        item.put("alreadyImported", alreadyImported);
        return item;
    }

    private static FixtureImportRequest toImportRequest(FixtureImportRequestDto dto) {
        return FixtureImportRequest.builder()
                .sessionId(dto.getSessionId())
                .title(dto.getTitle())
                .description(dto.getDescription())
                .tags(dto.getTags())
                .autoGenerateExpectation(dto.isAutoGenerateExpectation())
                .includeEnvironmentSnapshot(dto.isIncludeEnvironmentSnapshot())
                .build();
    }

    private static FixtureImportRequest toImportRequest(FixtureImportFromRecordDto dto) {
        return FixtureImportRequest.builder()
                .title(dto.getTitle())
                .description(dto.getDescription())
                .tags(dto.getTags())
                .autoGenerateExpectation(dto.isAutoGenerateExpectation())
                .includeEnvironmentSnapshot(dto.isIncludeEnvironmentSnapshot())
                .build();
    }

    private static boolean isValidReason(String reason) {
        return REASON_BAD_FEEDBACK.equals(reason)
                || REASON_LOW_CONFIDENCE.equals(reason)
                || REASON_UNKNOWN_CATEGORY.equals(reason);
    }

    private CurrentUser requireUser(HttpServletRequest req) {
        return currentUserResolver.resolve(req);
    }

    private static ResponseEntity<Map<String, String>> unauthorized() {
        return ResponseEntity.status(401).body(Map.of("error", "未登录"));
    }

    private static ResponseEntity<Map<String, String>> badRequest(String message) {
        return ResponseEntity.badRequest().body(Map.of("error", message));
    }

    private static ResponseEntity<Map<String, String>> forbidden(String message) {
        return ResponseEntity.status(403).body(Map.of("error", message));
    }
}
