package com.jd.mallcoo.invitelease.host.service.controller;

import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * @author mallcoo
 */
@RestController
@Tag(name = "示例")
public class TestController {

    @GetMapping("test/invoke")
    @Operation(summary ="测试接口")
    public String test() {
        return LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
    }

    @GetMapping("test/get")
    @Operation(summary ="测试接口-返回输入内容")
    public String get(String s){
        return s;
    }
}
