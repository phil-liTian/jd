package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.storage.document.FaultCategory;
import cn.mallcoo.ai.storage.document.FaultHistory;
import cn.mallcoo.ai.storage.repository.FaultHistoryRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.data.domain.*;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.TextCriteria;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.Instant;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/faults")
@RequiredArgsConstructor
public class FaultController {

    private final FaultHistoryRepository faultHistoryRepository;
    private final MongoTemplate mongoTemplate;

    @GetMapping
    public ResponseEntity<Map<String, Object>> search(
            @RequestParam(required = false) String keyword,
            @RequestParam(required = false) String businessTag,
            @RequestParam(required = false) String faultCategory,
            @RequestParam(defaultValue = "false") boolean includeDeprecated,
            @RequestParam(defaultValue = "0") int page,
            @RequestParam(defaultValue = "20") int size) {

        Query q = new Query();
        if (!includeDeprecated) q.addCriteria(Criteria.where("isDeprecated").is(false));
        if (businessTag != null)   q.addCriteria(Criteria.where("businessTags").in(businessTag));
        // 前端传中文 label，转枚举再取 label 入参查询，与 Mongo 持久化值一致
        if (faultCategory != null && !faultCategory.isBlank()) {
            q.addCriteria(Criteria.where("faultCategory")
                    .is(FaultCategory.fromLabel(faultCategory).getLabel()));
        }
        if (keyword != null && !keyword.isBlank()) {
            q.addCriteria(TextCriteria.forDefaultLanguage().matchingAny(keyword.split("\\s+")));
        }

        long total = mongoTemplate.count(q, FaultHistory.class);
        q.with(PageRequest.of(page, size, Sort.by(Sort.Direction.DESC, "confidenceScore", "createdAt")));
        var items = mongoTemplate.find(q, FaultHistory.class);
        return ResponseEntity.ok(Map.of("total", total, "page", page, "size", size, "items", items));
    }

    @PatchMapping("/{id}/deprecate")
    public ResponseEntity<Map<String, Object>> deprecate(@PathVariable String id) {
        Optional<FaultHistory> opt = faultHistoryRepository.findById(id);
        if (opt.isEmpty()) return ResponseEntity.notFound().build();

        mongoTemplate.updateFirst(
                Query.query(Criteria.where("_id").is(id)),
                Update.update("isDeprecated", true).set("deprecatedAt", Instant.now()),
                FaultHistory.class);
        return ResponseEntity.ok(Map.of("success", true, "id", id));
    }
}
