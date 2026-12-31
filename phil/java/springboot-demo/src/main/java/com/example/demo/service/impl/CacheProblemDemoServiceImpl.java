package com.example.demo.service.impl;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.CacheProblemDemoService;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Service;

import java.util.*;
import java.util.concurrent.*;

@Service
public class CacheProblemDemoServiceImpl implements CacheProblemDemoService {

    @Autowired
    private StringRedisTemplate redis;

    @Autowired
    private ProductMapper productMapper;

    @Autowired
    private ObjectMapper objectMapper;

    private final ExecutorService executor = Executors.newFixedThreadPool(4);

    private String toJson(Object obj) {
        try {
            return objectMapper.writeValueAsString(obj);
        } catch (Exception e) {
            throw new RuntimeException("JSON 序列化失败", e);
        }
    }

    private Product parseProduct(String json) {
        try {
            return objectMapper.readValue(json, Product.class);
        } catch (Exception e) {
            throw new RuntimeException("JSON 反序列化失败", e);
        }
    }

    private Map<String, Object> parseWrapper(String json) {
        try {
            return objectMapper.readValue(json, new TypeReference<Map<String, Object>>() {});
        } catch (Exception e) {
            throw new RuntimeException("JSON 反序列化失败", e);
        }
    }

    // ===== 缓存穿透 =====

    /**
     * 【穿透 Bad】不存在的 key 每次都查 DB。
     * 验证：用不存在的 id 多次调用，观察 MyBatis 日志每次都打印 SELECT SQL。
     */
    @Override
    public Product penetrationBad(Long id) {
        String key = "demo:pen:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            redis.opsForValue().set(key, toJson(product), 30, TimeUnit.SECONDS);
        }
        return product;
    }

    /**
     * 【穿透 Good】空值缓存：DB 不存在时缓存 "NULL" 标记（TTL 2分钟）。
     * 验证：用不存在的 id 调用两次，第二次 MyBatis 日志不再打印 SELECT SQL。
     */
    @Override
    public Product penetrationGood(Long id) {
        String nullKey = "demo:pen:null:" + id;
        if (Boolean.TRUE.equals(redis.hasKey(nullKey))) {
            return null;
        }
        String key = "demo:pen:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            redis.opsForValue().set(key, toJson(product), 30, TimeUnit.SECONDS);
        } else {
            redis.opsForValue().set(nullKey, "NULL", 2, TimeUnit.MINUTES);
        }
        return product;
    }

    // ===== 缓存击穿（待实现）=====

    /**
     * 【击穿 Bad】热点 key 过期后，并发请求全部穿透到 DB。
     * 验证：调用 /breakdown/bad?id=1，等 30 秒 key 过期后并发调用，
     *       MyBatis 日志出现多条 SELECT SQL。
     */
    @Override
    public Product breakdownBad(Long id) {
        String key = "demo:bd:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            redis.opsForValue().set(key, toJson(product), 30, TimeUnit.SECONDS);
        }
        return product;
    }

    /**
     * 【击穿 Good - 互斥锁】SETNX 抢锁，只有一个线程重建缓存，其余线程等待重试。
     * 验证：key 过期后并发调用，MyBatis 日志只出现一条 SELECT SQL。
     */
    @Override
    public Product breakdownMutex(Long id) {
        String key = "demo:bd:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        String lockKey = "demo:bd:lock:" + id;
        for (int i = 0; i < 3; i++) {
            Boolean locked = redis.opsForValue().setIfAbsent(lockKey, "1", 10, TimeUnit.SECONDS);
            if (Boolean.TRUE.equals(locked)) {
                try {
                    Product product = productMapper.findById(id).orElse(null);
                    if (product != null) {
                        redis.opsForValue().set(key, toJson(product), 30, TimeUnit.SECONDS);
                    }
                    return product;
                } finally {
                    redis.delete(lockKey);
                }
            }
            try {
                Thread.sleep(50);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
            }
            json = redis.opsForValue().get(key);
            if (json != null) {
                return parseProduct(json);
            }
        }
        return null;
    }

    /**
     * 【击穿 Good - 逻辑过期】缓存 key 永不过期，value 内嵌 expireTime 字段。
     * 过期后异步重建，当前请求直接返回旧值（不阻塞）。
     * 使用前需先调用 /preload 预热数据。
     * 验证：preload 后等 30 秒，再调用此接口，立即返回旧值，后台日志打印"异步重建"。
     */
    @Override
    public Product breakdownLogicalExpire(Long id) {
        String key = "demo:bd:le:" + id;
        String json = redis.opsForValue().get(key);
        if (json == null) {
            return productMapper.findById(id).orElse(null);
        }
        Map<String, Object> wrapper = parseWrapper(json);
        long expireTime = ((Number) wrapper.get("expireTime")).longValue();
        Product staleData = objectMapper.convertValue(wrapper.get("data"), Product.class);

        if (System.currentTimeMillis() < expireTime) {
            return staleData;
        }

        String lockKey = "demo:bd:le:lock:" + id;
        Boolean locked = redis.opsForValue().setIfAbsent(lockKey, "1", 10, TimeUnit.SECONDS);
        if (Boolean.TRUE.equals(locked)) {
            executor.submit(() -> {
                try {
                    System.out.println("【逻辑过期】异步重建 product:" + id);
                    Product fresh = productMapper.findById(id).orElse(null);
                    if (fresh != null) {
                        Map<String, Object> newWrapper = new HashMap<>();
                        newWrapper.put("data", fresh);
                        newWrapper.put("expireTime", System.currentTimeMillis() + 30_000L);
                        redis.opsForValue().set(key, toJson(newWrapper));
                    }
                } finally {
                    redis.delete(lockKey);
                }
            });
        }
        return staleData;
    }

    // ===== 缓存雪崩（待实现）=====

    /**
     * 【雪崩 Bad】固定 TTL 30 秒，批量写入的 key 同时过期，同时打 DB。
     * 验证：preload 后 30 秒，批量调用此接口，DB 瞬间压力剧增。
     */
    @Override
    public Product avalancheBad(Long id) {
        String key = "demo:ava:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            redis.opsForValue().set(key, toJson(product), 30, TimeUnit.SECONDS);
        }
        return product;
    }

    /**
     * 【雪崩 Good】随机 TTL = 30s + random(0, 10s)，错开过期时间。
     * 验证：调用 /stats，观察各 key 的 TTL 分布不同。
     */
    @Override
    public Product avalancheGood(Long id) {
        String key = "demo:ava:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            long ttl = 30 + new Random().nextInt(11);
            redis.opsForValue().set(key, toJson(product), ttl, TimeUnit.SECONDS);
        }
        return product;
    }

    /**
     * 批量预热：将所有 Product 以逻辑过期格式写入 Redis（不设 TTL，expireTime = now + 30s）。
     * 供 breakdownLogicalExpire 和雪崩演示使用。
     * 返回预热的商品数量。
     */
    @Override
    public int preload() {
        List<Product> products = productMapper.findAll();
        for (Product p : products) {
            String key = "demo:bd:le:" + p.getId();
            Map<String, Object> wrapper = new HashMap<>();
            wrapper.put("data", p);
            wrapper.put("expireTime", System.currentTimeMillis() + 30_000L);
            redis.opsForValue().set(key, toJson(wrapper));
        }
        System.out.println("【预热完成】共写入 " + products.size() + " 个商品到 Redis");
        return products.size();
    }

    /**
     * 查看 Redis 中所有 cache:product:* key 的状态（key 名、TTL、value 摘要）。
     */
    @Override
    public List<Map<String, Object>> stats() {
        // 演示专用：KEYS 命令会阻塞 Redis，生产环境应使用 SCAN 命令
        Set<String> keys = redis.keys("demo:*");
        List<Map<String, Object>> result = new ArrayList<>();
        if (keys != null) {
            for (String key : keys) {
                Map<String, Object> info = new LinkedHashMap<>();
                info.put("key", key);
                info.put("ttl_seconds", redis.getExpire(key, TimeUnit.SECONDS));
                String val = redis.opsForValue().get(key);
                info.put("value_preview", val != null && val.length() > 100 ? val.substring(0, 100) + "..." : val);
                result.add(info);
            }
        }
        result.sort(Comparator.comparing(m -> (String) m.get("key")));
        return result;
    }
}
