package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.dto.wxminiapp.GenerateSchemeRequest;
import com.jd.mallcoo.custom.core.client.liteapp.dto.GenerateSchemeDto;
import com.jd.mallcoo.custom.core.service.custom.WxMiniAppService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * @author liuxiaoqing45
 * @date 2022-01-10
 */
@RestController
@RequestMapping("/WxMiniApp")
@Api(tags = "WxMinApp相关接口")
public class WxMiniAppController {
    @Autowired
    private WxMiniAppService wxMiniAppService;
    /**
     * 获取Scheme
     * @return
     */
    @PostMapping(value = "/GenerateScheme")
    @ApiOperation("获取Scheme")
    public BizResult<GenerateSchemeDto> generateScheme(@RequestBody GenerateSchemeRequest request)
    {
        return  wxMiniAppService.GenerateScheme(request);
    }
}
