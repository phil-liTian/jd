package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.response.mypage.MyPageConfigDTO;
import com.jd.paas.custom.api.core.service.MyPageConfigService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * "我的"页配置控制器
 */
@Api(tags = "我的页配置管理")
@RestController
@RequestMapping("/myPage")
public class MyPageConfigController {

    @Autowired
    private MyPageConfigService myPageConfigService;

    /**
     * 获取"我的"页完整配置
     */
    @GetMapping("/getConfig")
    @ApiOperation("获取我的页完整配置")
    public BizResult<MyPageConfigDTO> getMyPageConfig() {
        return myPageConfigService.getMyPageConfig();
    }
}
