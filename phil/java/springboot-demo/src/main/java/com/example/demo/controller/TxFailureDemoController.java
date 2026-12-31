package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.entity.TxFailureResult;
import com.example.demo.service.impl.TxFailureDemoServiceImpl;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/api/tx-failure-demo")
public class TxFailureDemoController {

    @Autowired
    private TxFailureDemoServiceImpl txFailureDemoService;

    // ─── 场景1：内部调用 ───────────────────────────────────────────────────────

    @GetMapping("/self-invocation/failure")
    public Result<TxFailureResult> selfInvocationFailure() {
        return Result.success(txFailureDemoService.selfInvocationFailure());
    }

    @GetMapping("/self-invocation/fixed")
    public Result<TxFailureResult> selfInvocationFixed() {
        return Result.success(txFailureDemoService.selfInvocationFixed());
    }

    // ─── 场景2：非 public 方法 ────────────────────────────────────────────────

    @GetMapping("/non-public/failure")
    public Result<TxFailureResult> nonPublicMethodFailure() {
        return Result.success(txFailureDemoService.nonPublicMethodFailure());
    }

    @GetMapping("/non-public/fixed")
    public Result<TxFailureResult> nonPublicMethodFixed() {
        return Result.success(txFailureDemoService.nonPublicMethodFixed());
    }

    // ─── 场景3：异常被 catch 吞掉 ─────────────────────────────────────────────

    @GetMapping("/exception-swallowed/failure")
    public Result<TxFailureResult> exceptionSwallowedFailure() {
        return Result.success(txFailureDemoService.exceptionSwallowedFailure());
    }

    @GetMapping("/exception-swallowed/fixed")
    public Result<TxFailureResult> exceptionSwallowedFixed() {
        return Result.success(txFailureDemoService.exceptionSwallowedFixedSafe());
    }

    // ─── 场景4：受检异常未配置 rollbackFor ────────────────────────────────────

    @GetMapping("/checked-exception/failure")
    public Result<TxFailureResult> checkedExceptionFailure() {
        return Result.success(txFailureDemoService.checkedExceptionFailureSafe());
    }

    @GetMapping("/checked-exception/fixed")
    public Result<TxFailureResult> checkedExceptionFixed() {
        return Result.success(txFailureDemoService.checkedExceptionFixedSafe());
    }

    // ─── 场景5：传播级别 NOT_SUPPORTED ────────────────────────────────────────

    @GetMapping("/propagation-not-supported/failure")
    public Result<TxFailureResult> propagationNotSupportedFailure() {
        return Result.success(txFailureDemoService.propagationNotSupportedFailure());
    }

    @GetMapping("/propagation-not-supported/fixed")
    public Result<TxFailureResult> propagationNotSupportedFixed() {
        return Result.success(txFailureDemoService.propagationNotSupportedFixed());
    }

    // ─── 正确写法 ──────────────────────────────────────────────────────────────

    @GetMapping("/correct/success")
    public Result<TxFailureResult> correctUsageSuccess() {
        return Result.success(txFailureDemoService.correctUsageSuccess());
    }

    @GetMapping("/correct/rollback")
    public Result<TxFailureResult> correctUsageRollback() {
        return Result.success(txFailureDemoService.correctUsageRollbackSafe());
    }
}
