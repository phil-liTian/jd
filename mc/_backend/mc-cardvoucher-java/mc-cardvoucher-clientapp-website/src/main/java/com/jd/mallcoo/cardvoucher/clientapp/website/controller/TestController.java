package com.jd.mallcoo.cardvoucher.clientapp.website.controller;

import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 测试控制器
 * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Controllers.TestController
 * @author mallcoo
 */
@RestController
@RequestMapping("test/")
@Tag(name = "测试", description = "测试接口")
public class TestController {

    /**
     * 测试接口
     * 对应C#: TestController.Invoke()
     * @return OK
     */
    @GetMapping("invoke")
    @Operation(summary = "测试接口", description = "测试接口")
    public String invoke() {
        return "OK";
    }
}
