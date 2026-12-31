package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.utils.JsonUtil;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * @author mallcoo
 */
@RestController
@Api(tags = "示例")
public class HomeController {
    @GetMapping("test/invoke")
    @ApiOperation("测试接口")
    public String test() {

        return LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
    }
}
