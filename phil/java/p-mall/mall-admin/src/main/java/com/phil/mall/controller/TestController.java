package com.phil.mall.controller;

import com.phil.mall.common.api.CommonResult;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.HashMap;
import java.util.Map;
import java.util.UUID;
import java.util.concurrent.ConcurrentHashMap;

@RestController
@RequestMapping("/test")
public class TestController {

    private static final Logger LOGGER = LoggerFactory.getLogger(TestController.class);

    private static final long TOKEN_TTL_MS = 60_000L;

    private static final class TokenEntry {
        final long expireAt;
        final String businessKey;
        Map<String, Object> result;
        boolean consumed;

        TokenEntry(long expireAt, String businessKey) {
            this.expireAt = expireAt;
            this.businessKey = businessKey;
        }
    }

    private final ConcurrentHashMap<String, TokenEntry> tokenStore = new ConcurrentHashMap<>();
    private final ConcurrentHashMap<String, Map<String, Object>> businessKeyStore = new ConcurrentHashMap<>();

    @GetMapping("/concurrent")
    public CommonResult<Map<String, Object>> concurrent(
            @RequestParam("id") String id,
            @RequestParam(value = "delay", defaultValue = "1000") int delay) {
        long startMs = System.currentTimeMillis();
        String thread = Thread.currentThread().getName();
        try {
            if (delay > 0) {
                Thread.sleep(delay);
            }
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
        }
        long endMs = System.currentTimeMillis();
        Map<String, Object> data = new HashMap<>();
        data.put("id", id);
        data.put("thread", thread);
        data.put("startMs", startMs);
        data.put("endMs", endMs);
        data.put("elapsedMs", endMs - startMs);
        data.put("delay", delay);
        LOGGER.info("concurrent test: id={}, thread={}, elapsedMs={}", id, thread, endMs - startMs);
        return CommonResult.success(data);
    }

    @PostMapping("/order/no-idempotent")
    public CommonResult<Map<String, Object>> createOrderNoIdempotent(
            @RequestParam(value = "businessKey", required = false) String businessKey) {
        Map<String, Object> data = new HashMap<>();
        data.put("orderId", "ORD-" + UUID.randomUUID().toString().substring(0, 8));
        data.put("businessKey", businessKey);
        data.put("created", true);
        data.put("first", true);
        LOGGER.warn("无幂等创建订单: orderId={}, businessKey={}", data.get("orderId"), businessKey);
        return CommonResult.success(data);
    }

    @PostMapping("/order/apply-token")
    public CommonResult<Map<String, Object>> applyToken(
            @RequestParam(value = "businessKey", required = false) String businessKey) {
        cleanupExpiredTokens();
        String token = UUID.randomUUID().toString().replace("-", "");
        long expireAt = System.currentTimeMillis() + TOKEN_TTL_MS;
        tokenStore.put(token, new TokenEntry(expireAt, businessKey));
        Map<String, Object> data = new HashMap<>();
        data.put("token", token);
        data.put("expireAt", expireAt);
        data.put("ttlMs", TOKEN_TTL_MS);
        LOGGER.info("发放幂等 token: token={}, businessKey={}", token, businessKey);
        return CommonResult.success(data);
    }

    @PostMapping("/order/submit")
    public CommonResult<Map<String, Object>> submitOrder(
            @RequestHeader("X-Idempotency-Token") String token,
            @RequestBody(required = false) Map<String, Object> body) {
        if (token == null || token.isEmpty()) {
            return CommonResult.validateFailed("缺少 X-Idempotency-Token header");
        }
        TokenEntry entry = tokenStore.get(token);
        if (entry == null) {
            return CommonResult.validateFailed("token 不存在或已过期");
        }
        if (System.currentTimeMillis() > entry.expireAt) {
            tokenStore.remove(token);
            return CommonResult.validateFailed("token 已过期");
        }
        String businessKey = entry.businessKey;
        if (businessKey == null && body != null) {
            Object bk = body.get("businessKey");
            businessKey = bk == null ? null : bk.toString();
        }
        synchronized (entry) {
            if (entry.consumed) {
                Map<String, Object> data = new HashMap<>(entry.result);
                data.put("first", false);
                data.put("reason", "duplicate token");
                LOGGER.info("重复提交，返回上次结果: token={}, orderId={}", token, entry.result.get("orderId"));
                return CommonResult.success(data);
            }
            if (businessKey != null) {
                Map<String, Object> existing = businessKeyStore.get(businessKey);
                if (existing != null) {
                    entry.consumed = true;
                    entry.result = existing;
                    Map<String, Object> data = new HashMap<>(existing);
                    data.put("first", false);
                    data.put("reason", "duplicate businessKey");
                    LOGGER.info("业务键重复，返回已有订单: token={}, businessKey={}", token, businessKey);
                    return CommonResult.success(data);
                }
            }
            try {
                Thread.sleep(200);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
            }
            Map<String, Object> data = new HashMap<>();
            data.put("orderId", "ORD-" + UUID.randomUUID().toString().substring(0, 8));
            data.put("businessKey", businessKey);
            data.put("created", true);
            data.put("first", true);
            data.put("token", token);
            entry.consumed = true;
            entry.result = data;
            if (businessKey != null) {
                businessKeyStore.put(businessKey, data);
            }
            LOGGER.info("首次提交，创建订单: token={}, orderId={}, businessKey={}", token, data.get("orderId"), businessKey);
            return CommonResult.success(data);
        }
    }

    @GetMapping("/order/reset")
    public CommonResult<Void> resetOrders() {
        tokenStore.clear();
        businessKeyStore.clear();
        LOGGER.info("清空幂等 token 和业务键存储");
        return CommonResult.success(null);
    }

    private void cleanupExpiredTokens() {
        long now = System.currentTimeMillis();
        tokenStore.entrySet().removeIf(e -> e.getValue().expireAt < now);
    }
}

