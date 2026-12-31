package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.dto.comm.ShopPointConfigDto;
import com.jd.mallcoo.custom.contract.dto.comm.ShopPointConfigRequest;
import com.jd.mallcoo.custom.core.service.custom.ShopPointConfigService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2025-02-24
 */
@RestController
@Api(tags = "商户积分配置")
@RequestMapping("ShopPointConfig")
public class ShopPointConfigController extends BaseController{

    @Autowired
    private ShopPointConfigService shopPointConfigService;

    /**
     * 获取商户积分配置
     * @return
     */
    @PostMapping("GetShopPointConfig")
    @ApiOperation("获取商户积分配置")
    public BizResult<ShopPointConfigDto> getShopPointConfig(@RequestBody ShopPointConfigRequest request){
        return shopPointConfigService.getShopPointConfig(request);
    }
}
