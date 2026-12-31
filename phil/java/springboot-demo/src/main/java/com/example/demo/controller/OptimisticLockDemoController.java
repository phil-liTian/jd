package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.service.OptimisticLockService;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.Map;

@Tag(name = "乐观锁")
@RestController
@RequestMapping("/api/optimistic-lock-demo")
public class OptimisticLockDemoController {

    @Autowired
    private OptimisticLockService optimisticLockService;

    /**
     * 乐观锁扣库存。version 冲突时由 GlobalExceptionHandler 返回 400。
     * POST /api/optimistic-lock-demo/deduct
     * Body: { "productId": "1" }
     */
    @PostMapping("/deduct")
    public Result<Void> deductStock(@RequestBody Map<String, String> body) {
        Long productId = Long.parseLong(body.get("productId"));
        optimisticLockService.deductStock(productId);
        return Result.success(null);
    }
}
