package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.SaveComponentConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYComponentConfigRes;
import com.jd.mallcoo.custom.mpcore.service.custom.YBWYService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import javax.validation.Valid;

@RestController
@RequestMapping("/WY")
@Api(tags = "吾悦小程序相关定制接口")
public class YBWYMpController extends BaseController {

    @Autowired
    private YBWYService ybwyService;

    @RequestMapping(value = "/ComponentConfigList", method = RequestMethod.POST)
    @ApiOperation("小程序首页组件配置")
//    @CheckPermission(PermissionList.HL_MP_Bonus_CONFIG)
    public BizResult<Pager<QryWYComponentConfigRes>> getComponentConfig(@RequestBody BasePageRequest request){
        return ybwyService.getComponentConfigList(request);
    }

    @RequestMapping(value = "/SaveComponentConfig", method = RequestMethod.POST)
    @ApiOperation("报存首页组件配置")
//    @CheckPermission(PermissionList.HL_MP_Bonus_CONFIG)
    public BizResult<Boolean> saveComponentConfig(@RequestBody @Valid SaveComponentConfigRequest request){
        return ybwyService.saveComponentConfig(request);
    }

    @RequestMapping(value = "/DeleteComponentConfig", method = RequestMethod.POST)
    @ApiOperation("删除组件配置")
//    @CheckPermission(PermissionList.HL_MP_Bonus_CONFIG)
    public BizResult<Boolean> deleteComponentConfig(@RequestBody IdRequest request){
        return ybwyService.deleteComponentConfig(request);
    }



}
