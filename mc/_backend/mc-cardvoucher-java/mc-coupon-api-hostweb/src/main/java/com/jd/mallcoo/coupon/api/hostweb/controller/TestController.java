package com.jd.mallcoo.coupon.api.hostweb.controller;

import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.service.test.TestService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping("test/")
@Tag(name = "Test", description = "测试接口")
public class TestController {

//    private final TestService testService;

//    @Autowired
//    public TestController(TestService testService) {
//        this.testService = testService;
//    }

    @GetMapping("invoke")
    @Operation(summary = "接口测试", description = "接口测试")
    public String invoke() {
        return "OK";
    }

//    @GetMapping("flow")
//    @Operation(summary = "流程测试", description = "流程测试")
//    public APIResponse<List<String>> flow() {
//        return APIResponse.success(testService.flow().getData());
//    }
}