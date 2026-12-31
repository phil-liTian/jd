package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.entity.RequestLogEntry;
import com.example.demo.service.LogQueryService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@Tag(name = "请求日志", description = "查询访问日志")
@RestController
@RequestMapping("/api/logs")
public class RequestLogController {

    @Autowired
    private LogQueryService logQueryService;

    @Operation(summary = "查询访问日志")
    @GetMapping
    public Result<List<RequestLogEntry>> query(
            @RequestParam(required = false) String traceId,
            @RequestParam(defaultValue = "50") int limit) {
        int safeLimit = Math.min(limit, 200);
        return Result.success(logQueryService.query(traceId, safeLimit));
    }
}
