package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.service.RedissonLockDemoService;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

@Tag(name = "Redisson 锁")
@RestController
@RequestMapping("/api/redisson")
public class RedissonLockDemoController {

    @Autowired
    private RedissonLockDemoService redissonLockDemoService;

    @PostMapping("/deduct-no-lock")
    public Result<Integer> deductNoLock(@RequestParam Long id, @RequestParam int qty) {
        return Result.success(redissonLockDemoService.deductNoLock(id, qty));
    }

    @PostMapping("/deduct-jvm-lock")
    public Result<Integer> deductJvmLock(@RequestParam Long id, @RequestParam int qty) {
        return Result.success(redissonLockDemoService.deductJvmLock(id, qty));
    }

    @PostMapping("/deduct-redisson-lock")
    public Result<Integer> deductRedissonLock(@RequestParam Long id, @RequestParam int qty) {
        return Result.success(redissonLockDemoService.deductRedissonLock(id, qty));
    }
}
