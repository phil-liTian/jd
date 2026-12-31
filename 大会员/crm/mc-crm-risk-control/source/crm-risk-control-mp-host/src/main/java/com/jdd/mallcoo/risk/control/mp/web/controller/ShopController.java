package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.mp.service.ShopService;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.CategoryShopSimpleDTO;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.ShopSimpleDTO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Api(tags = "商户")
@RestController
public class ShopController {
    @Autowired
    private ShopService shopService;

    @GetMapping("/shop/list")
    @ApiOperation("查询有效商户列表")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false)
    })
    @CheckPermission
    public BizResult<List<ShopSimpleDTO>> listShops(@RequestParam Long projectId) {
        return new BizResult<>(shopService.listShops(projectId));
    }

    @GetMapping("/shop/listlevel")
    @ApiOperation("查询有效商户列表（业态商户层级结构）")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false)
    })
    @CheckPermission
    public BizResult<List<CategoryShopSimpleDTO>> listCategoryShop(@RequestParam Long projectId) {
        return new BizResult<>(shopService.listCategoryShop(projectId));
    }
}
