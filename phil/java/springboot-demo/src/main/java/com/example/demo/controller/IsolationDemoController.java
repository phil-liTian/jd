package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.entity.DemoResult;
import com.example.demo.service.IsolationDemoService;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@Tag(name = "事务隔离级别")
@RestController
@RequestMapping("/api/isolation-demo")
public class IsolationDemoController {

    @Autowired
    private IsolationDemoService isolationDemoService;

    @GetMapping("/dirty-read/problem")
    public Result<DemoResult> dirtyReadProblem() {
        return Result.success(isolationDemoService.dirtyReadProblem());
    }

    @GetMapping("/dirty-read/solution")
    public Result<DemoResult> dirtyReadSolution() {
        return Result.success(isolationDemoService.dirtyReadSolution());
    }

    @GetMapping("/non-repeatable-read/problem")
    public Result<DemoResult> nonRepeatableReadProblem() {
        return Result.success(isolationDemoService.nonRepeatableReadProblem());
    }

    @GetMapping("/non-repeatable-read/solution")
    public Result<DemoResult> nonRepeatableReadSolution() {
        return Result.success(isolationDemoService.nonRepeatableReadSolution());
    }

    @GetMapping("/phantom-read/problem")
    public Result<DemoResult> phantomReadProblem() {
        return Result.success(isolationDemoService.phantomReadProblem());
    }

    @GetMapping("/phantom-read/solution")
    public Result<DemoResult> phantomReadSolution() {
        return Result.success(isolationDemoService.phantomReadSolution());
    }
}
