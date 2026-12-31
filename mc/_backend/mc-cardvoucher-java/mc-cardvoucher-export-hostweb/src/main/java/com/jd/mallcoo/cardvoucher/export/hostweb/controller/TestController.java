package com.jd.mallcoo.cardvoucher.export.hostweb.controller;

import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 测试api
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/Test/")
@Tag(name = "测试API")
public class TestController {

    private static final String OK = "OK";

    /**
     * 接口测试
     *
     * @return 测试结果
     */
    @GetMapping("Invoke")
    @Operation(summary = "接口测试")
    public String invoke() {
        return OK;
    }
}
