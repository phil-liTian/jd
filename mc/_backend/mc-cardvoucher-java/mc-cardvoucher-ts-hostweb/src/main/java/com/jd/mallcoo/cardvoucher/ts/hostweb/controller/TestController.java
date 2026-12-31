package com.jd.mallcoo.cardvoucher.ts.hostweb.controller;

import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 测试API
 * 对应C#中的 TestController
 *
 * @author mallcoo
 */
@RestController
@Tag(name = "测试")
public class TestController {

    private static final String OK = "OK";

    /**
     * 接口测试
     *
     * @return 测试响应
     */
    @GetMapping("test/invoke")
    @Operation(summary = "接口测试")
    public String invoke() {
        return OK;
    }
}
