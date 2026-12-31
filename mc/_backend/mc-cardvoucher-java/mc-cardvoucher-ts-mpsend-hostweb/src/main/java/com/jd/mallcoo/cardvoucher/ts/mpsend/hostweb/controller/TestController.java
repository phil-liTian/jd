package com.jd.mallcoo.cardvoucher.ts.mpsend.hostweb.controller;

import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 测试api
 */
@RestController
@RequestMapping("test/")
@Tag(name = "测试接口")
public class TestController {

    private static final String OK = "OK";

    /**
     * 接口测试
     * @return
     */
    @GetMapping("invoke")
    @Operation(summary = "接口测试")
    public String invoke() {
        return OK;
    }
}
