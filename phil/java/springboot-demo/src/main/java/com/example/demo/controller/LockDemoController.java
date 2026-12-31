package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.entity.TransferRecord;
import com.example.demo.entity.User;
import com.example.demo.service.LockDemoService;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.math.BigDecimal;
import java.util.Map;

@Tag(name = "锁")
@RestController
@RequestMapping("/api/lock-demo")
public class LockDemoController {

    @Autowired
    private LockDemoService lockDemoService;

    @PostMapping("/synchronized")
    public Result<User> createWithSynchronized(@RequestBody Map<String, String> body) {
        return Result.success(lockDemoService.createWithSynchronized(body.get("username")));
    }

    @PostMapping("/reentrant")
    public Result<User> createWithReentrantLock(@RequestBody Map<String, String> body) {
        return Result.success(lockDemoService.createWithReentrantLock(body.get("username")));
    }

    /**
     * 正确加锁顺序：按 id 升序 FOR UPDATE，不会死锁。
     * POST /lock-demo/transfer/safe
     * Body: { "fromId": 1, "toId": 2, "amount": "100" }
     */
    @PostMapping("/transfer/safe")
    public Result<TransferRecord> transferSafe(@RequestBody Map<String, String> body) {
        Long fromId = Long.parseLong(body.get("fromId"));
        Long toId   = Long.parseLong(body.get("toId"));
        BigDecimal amount = new BigDecimal(body.get("amount"));
        return Result.success(lockDemoService.transferSafe(fromId, toId, amount));
    }

    /**
     * 错误加锁顺序：按传入顺序 FOR UPDATE，反向并发时触发 MySQL 死锁。
     * POST /lock-demo/transfer/deadlock
     * Body: { "fromId": 1, "toId": 2, "amount": "100" }
     */
    @PostMapping("/transfer/deadlock")
    public Result<TransferRecord> transferDeadlock(@RequestBody Map<String, String> body) {
        Long fromId = Long.parseLong(body.get("fromId"));
        Long toId   = Long.parseLong(body.get("toId"));
        BigDecimal amount = new BigDecimal(body.get("amount"));
        return Result.success(lockDemoService.transferDeadlock(fromId, toId, amount));
    }
}
