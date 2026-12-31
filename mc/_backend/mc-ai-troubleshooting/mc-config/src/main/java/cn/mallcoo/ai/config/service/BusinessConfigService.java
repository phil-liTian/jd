package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.config.pubsub.ConfigChangePubSub;
import cn.mallcoo.ai.storage.document.BusinessConfig;
import cn.mallcoo.ai.storage.redis.ConfigCacheService;
import cn.mallcoo.ai.storage.repository.BusinessConfigRepository;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Service;

import java.time.Instant;
import java.util.*;
import java.util.concurrent.ConcurrentHashMap;

/**
 * 业务配置读取服务：优先 Redis 缓存 → MongoDB → 本地 YAML fallback。
 * 每次写入/更新配置时同步广播版本变更（通过 ConfigChangePubSub）。
 */
@Slf4j
@Service
@RequiredArgsConstructor
public class BusinessConfigService {

    private final BusinessConfigRepository repository;
    private final ConfigCacheService cacheService;
    private final ConfigChangePubSub pubSub;

    /** 本地内存快照（热加载时更新，用于极端 Redis 不可用场景） */
    private final Map<String, BusinessConfig> localSnapshot = new ConcurrentHashMap<>();

    public Optional<BusinessConfig> getByCode(String businessCode) {
        // 1. Redis 缓存
        Optional<BusinessConfig> cached = cacheService.getOneCached(businessCode);
        if (cached.isPresent()) return cached;

        // 2. MongoDB
        Optional<BusinessConfig> fromDb = repository.findByBusinessCode(businessCode);
        fromDb.ifPresent(c -> {
            cacheService.cacheOne(c);
            localSnapshot.put(businessCode, c);
        });
        return fromDb;
    }

    public List<BusinessConfig> getAllEnabled() {
        Optional<List<BusinessConfig>> cached = cacheService.getAllCached();
        if (cached.isPresent()) return cached.get();

        List<BusinessConfig> all = repository.findAllEnabled();
        cacheService.cacheAll(all);
        all.forEach(c -> localSnapshot.put(c.getBusinessCode(), c));
        return all;
    }

    /** 返回所有业务配置（含已禁用），供配置页面管理；detect 排障仍用 getAllEnabled */
    public List<BusinessConfig> getAll() {
        return repository.findAll();
    }

    /**
     * 根据运营提问内容自动识别涉及的业务 tag 列表。
     * 遍历所有业务的 keywords，做关键词包含匹配。
     */
    public List<String> detectBusinessTags(String question) {
        List<BusinessConfig> configs = getAllEnabled();
        Set<String> matched = new LinkedHashSet<>();
        String lower = question.toLowerCase();
        for (BusinessConfig cfg : configs) {
            if (cfg.getKeywords() == null) continue;
            for (String kw : cfg.getKeywords()) {
                if (lower.contains(kw.toLowerCase())) {
                    matched.add(cfg.getBusinessCode());
                    break;
                }
            }
        }
        return new ArrayList<>(matched);
    }

    public BusinessConfig save(BusinessConfig config) {
        Instant now = Instant.now();
        if (config.getId() == null) {
            config.setCreatedAt(now);
            config.setConfigVersion(1);
        } else {
            config.setConfigVersion(
                    config.getConfigVersion() == null ? 1 : config.getConfigVersion() + 1);
        }
        config.setUpdatedAt(now);
        BusinessConfig saved = repository.save(config);
        cacheService.evict(saved.getBusinessCode());
        pubSub.publishChange(saved.getBusinessCode(), saved.getConfigVersion());
        return saved;
    }

    public void delete(String businessCode) {
        repository.findByBusinessCode(businessCode).ifPresent(c -> {
            repository.delete(c);
            cacheService.evict(businessCode);
            localSnapshot.remove(businessCode);
            pubSub.publishChange(businessCode, -1);
        });
    }

    /** Redis 不可用时的极端兜底：使用内存快照 */
    public Optional<BusinessConfig> getFromLocalSnapshot(String businessCode) {
        return Optional.ofNullable(localSnapshot.get(businessCode));
    }
}
