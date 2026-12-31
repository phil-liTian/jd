package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.contract.response.dto.ShopSimpleDTO;
import com.jd.mallcoo.crm.objmapping.ShopMapping;
import com.jd.mallcoo.crm.pojo.Shop;
import com.jd.mallcoo.crm.service.ShopService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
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

    @GetMapping("/shop/simple/list")
    @ApiOperation("查询有效商户列表")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false)
    })
    public BizResult<List<ShopSimpleDTO>> listSimpleShopByProjectId(@RequestParam Long projectId) {
        List<Shop> shops = shopService.listShopByProjectId(projectId);
        return new BizResult<>(ShopMapping.INSTANCE.toSimpleDTO(shops));
    }
}
