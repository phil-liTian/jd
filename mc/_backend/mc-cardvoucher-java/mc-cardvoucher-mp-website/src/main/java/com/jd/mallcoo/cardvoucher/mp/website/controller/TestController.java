package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.common.annotation.IgnoreResponseBodyAdvice;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 测试控制器
 *
 * @author mallcoo
 */
@RestController
@Tag(name = "测试")
@RequestMapping("test")
public class TestController {

    /**
     * 测试接口
     *
     * @return 测试响应
     */
    @GetMapping("invoke")
    @IgnoreResponseBodyAdvice
    @Operation(summary = "测试接口")
    public String invoke() {
        return "OK";
    }
}
