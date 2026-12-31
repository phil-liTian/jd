package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.host.mp.contract.response.test.TestResponse;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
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
public class TestController extends BaseController {

    @GetMapping("test/invoke")
    @Operation(summary="测试接口")
    public ApiResponse<TestResponse> test() {
        TestResponse response = new TestResponse();
        response.setCurrentTime(LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        return ApiResponse.success(response);
    }
}
