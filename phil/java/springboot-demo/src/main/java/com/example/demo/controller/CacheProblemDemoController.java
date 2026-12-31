package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.entity.Product;
import com.example.demo.service.CacheProblemDemoService;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Map;

@Tag(name = "redis 穿透、击穿、雪崩")
@RestController
@RequestMapping("/api/cache-demo")
public class CacheProblemDemoController {

    @Autowired
    private CacheProblemDemoService cacheProblemDemoService;

    // ===== 缓存穿透 =====

    /**
     * 【穿透 Bad】用不存在的 id 多次调用，观察 MyBatis 日志每次打印 SQL。
     * 示例：GET /api/cache-demo/penetration/bad?id=999
     */
    @GetMapping("/penetration/bad")
    public Result<Product> penetrationBad(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.penetrationBad(id));
    }

    /**
     * 【穿透 Good】空值缓存。第二次调用后 SQL 日志不再打印。
     * 示例：GET /api/cache-demo/penetration/good?id=999
     */
    @GetMapping("/penetration/good")
    public Result<Product> penetrationGood(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.penetrationGood(id));
    }

    // ===== 缓存击穿 =====

    /**
     * 【击穿 Bad】key 过期后并发请求全部打 DB。
     * 示例：GET /api/cache-demo/breakdown/bad?id=1
     */
    @GetMapping("/breakdown/bad")
    public Result<Product> breakdownBad(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.breakdownBad(id));
    }

    /**
     * 【击穿 Good - 互斥锁】SETNX 抢锁，只有一个线程重建缓存。
     * 示例：GET /api/cache-demo/breakdown/mutex?id=1
     */
    @GetMapping("/breakdown/mutex")
    public Result<Product> breakdownMutex(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.breakdownMutex(id));
    }

    /**
     * 【击穿 Good - 逻辑过期】缓存不设 TTL，异步重建，立即返回旧值。
     * 使用前先调用 POST /api/cache-demo/preload 预热。
     * 示例：GET /api/cache-demo/breakdown/logical-expire?id=1
     */
    @GetMapping("/breakdown/logical-expire")
    public Result<Product> breakdownLogicalExpire(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.breakdownLogicalExpire(id));
    }

    // ===== 缓存雪崩 =====

    /**
     * 【雪崩 Bad】固定 TTL 30 秒，同批次 key 同时过期。
     * 示例：GET /api/cache-demo/avalanche/bad?id=1
     */
    @GetMapping("/avalanche/bad")
    public Result<Product> avalancheBad(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.avalancheBad(id));
    }

    /**
     * 【雪崩 Good】随机 TTL（30-40 秒），错开过期时间。
     * 示例：GET /api/cache-demo/avalanche/good?id=1
     */
    @GetMapping("/avalanche/good")
    public Result<Product> avalancheGood(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.avalancheGood(id));
    }

    /**
     * 批量预热：将所有 Product 写入 Redis。
     * 示例：POST /api/cache-demo/preload
     */
    @PostMapping("/preload")
    public Result<String> preload() {
        int count = cacheProblemDemoService.preload();
        return Result.success("预热完成，共 " + count + " 个商品");
    }

    /**
     * 查看 Redis 中 cache:product:* 的 key 状态（key 名、TTL、value 摘要）。
     * 示例：GET /api/cache-demo/stats
     */
    @GetMapping("/stats")
    public Result<List<Map<String, Object>>> stats() {
        return Result.success(cacheProblemDemoService.stats());
    }
}
