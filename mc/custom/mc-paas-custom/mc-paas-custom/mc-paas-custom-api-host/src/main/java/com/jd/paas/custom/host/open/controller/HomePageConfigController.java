package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.response.homepage.HomePageConfigDTO;
import com.jd.paas.custom.api.core.service.HomePageConfigService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 首页配置控制器
 */
@Api(tags = "首页配置管理")
@RestController
@RequestMapping("/homePage")
public class HomePageConfigController {

    @Autowired
    private HomePageConfigService homePageConfigService;

    /**
     * 获取首页完整配置
     */
    @GetMapping("/getConfig")
    @ApiOperation("获取首页完整配置")
    public BizResult<HomePageConfigDTO> getHomePageConfig() {
        return homePageConfigService.getHomePageConfig();
    }
}
