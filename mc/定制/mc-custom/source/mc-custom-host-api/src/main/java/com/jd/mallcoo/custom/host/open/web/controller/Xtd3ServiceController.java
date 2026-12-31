package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.xtd3service.Xtd3ServiceItemDetailRequest;
import com.jd.mallcoo.custom.contract.response.xtd3service.Xtd3ServiceCategoryListResponse;
import com.jd.mallcoo.custom.contract.response.xtd3service.Xtd3ServiceItemDetailResponse;
import com.jd.mallcoo.custom.core.service.custom.Xtd3ServiceService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 新天地V3 服务管理 C 端接口
 */
@RestController
@RequestMapping("/Xtd3Service")
@Api(tags = "新天地V3 服务管理 C 端接口")
public class Xtd3ServiceController extends BaseController {

    @Autowired
    private Xtd3ServiceService xtd3ServiceService;

    @ApiOperation("查询服务分类列表（带服务项）")
    @PostMapping("/GetCategoryList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<Xtd3ServiceCategoryListResponse>> getCategoryList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xtd3ServiceService.getCategoryList(x), request);
    }

    @ApiOperation("查询服务项详情")
    @PostMapping("/GetItemDetail")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Xtd3ServiceItemDetailResponse> getItemDetail(@RequestBody Xtd3ServiceItemDetailRequest request) {
        return getResult(x -> xtd3ServiceService.getItemDetail(x), request);
    }
}
