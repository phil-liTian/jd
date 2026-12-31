package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.core.service.TestService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;

@RestController
@RequestMapping("Test")
public class TestController extends BaseController {
    @Resource
    private TestService testService;

    @PostMapping(value = "/print")
    public BizResult<Boolean> print(@RequestBody IdRequest request) {
        return getResult(x -> testService.print(x), request);
    }
}
