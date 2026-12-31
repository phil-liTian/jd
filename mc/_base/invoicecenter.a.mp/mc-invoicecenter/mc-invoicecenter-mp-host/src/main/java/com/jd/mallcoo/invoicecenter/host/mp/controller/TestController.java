package com.jd.mallcoo.invoicecenter.host.mp.controller;

import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;
import com.jd.mallcoo.invoicecenter.common.annotation.IgnoreResponseBodyAdvice;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * @author mallcoo
 */
@RestController
@Api(tags = "示例")
public class TestController {

    @GetMapping("test/invoke")
    @IgnoreResponseBodyAdvice
    @ApiOperation("测试接口")
    public String test() {
        return "OK";
    }
}
