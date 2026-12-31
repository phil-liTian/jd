package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.mall.contract.client.MPServiceClient;
import com.jd.mallcoo.mall.contract.service.dto.RegionDTO;
import com.jd.mallcoo.mall.contract.utils.BizResultBuilder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author fanweihua3
 */
@Api(tags = "测试")
@RestController
@RequestMapping("/test")
public class TestController {

    @Autowired
    private MPServiceClient mpServiceClient;

    @RequestMapping("/invoke")
    @ApiOperation("Invoke方法")
    public String invoke() throws Exception {

        return "OK";
    }

}