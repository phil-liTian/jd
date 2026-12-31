package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.dto.comm.ShopPointConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.comm.UpdateShopPointConfigRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.ShopPointConfigService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2025-02-25
 */
@RestController
@RequestMapping("/ShopPointConfig")
@Api(tags = "商户自助积分配置")
public class ShopPointConfigController extends BaseController{
    @Autowired
    private ShopPointConfigService shopPointConfigService;
    /**
     * 获取商户积分配置
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetShopPointConfig", method = RequestMethod.POST)
    @ApiOperation("获取商户积分配置")
    @CheckPermission(PermissionList.ShopPointConfig)
    public BizResult<ShopPointConfigDto> getShopPointConfig(@RequestBody BaseMallIDRequest request){
        return shopPointConfigService.getShopPointConfig(request);
    }

    /**
     * 变更商户积分配置
     * @param request
     * @return
     */
    @RequestMapping(value = "/UpdateShopPointConfig", method = RequestMethod.POST)
    @ApiOperation("变更商户积分配置")
    @CheckPermission(PermissionList.ShopPointConfig)
    public BizResult<ShopPointConfigDto> updateShopPointConfig(@RequestBody UpdateShopPointConfigRequest request){
        return shopPointConfigService.updateShopPointConfig(request);
    }

}
