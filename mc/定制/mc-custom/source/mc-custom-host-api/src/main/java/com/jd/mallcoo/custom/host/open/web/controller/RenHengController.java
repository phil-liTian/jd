package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.request.renheng.CommunityListRequest;
import com.jd.mallcoo.custom.contract.request.renheng.SelectCommunityRequest;
import com.jd.mallcoo.custom.core.service.custom.RenHengService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2022-07-13
 */
@RestController
@Api(tags = "仁恒定制")
@RequestMapping("RenHeng")
public class RenHengController extends BaseController {
    @Autowired
    private RenHengService renHengService;

    /**
     * 获取首页组件配置数据
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetHomeComponentConfig", method = RequestMethod.POST)
    @ApiOperation("获取首页组件配置数据")
    public BizResult getHomeComponentConfig(@RequestBody BaseMallIDRequest request) {

        return renHengService.getHomeComponentConfig(request);
    }

    /**
     * 获取个人中心配置数据
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetUserCenterComponentConfig", method = RequestMethod.POST)
    @ApiOperation("获取个人中心组件配置数据")
    public BizResult getUserCenterComponentConfig(@RequestBody BaseMallIDRequest request) {
        return renHengService.getUserCenterComponentConfig(request);
    }

    /**
     * 选择社区更新昵称
     * @return
     */

    @RequestMapping(value = "/SelectCommunity", method = RequestMethod.POST)
    @ApiOperation("选择社区")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult selectCommunity(@RequestBody SelectCommunityRequest request)
    {
        return renHengService.selectCommunity(request);
    }

    /**
     * 获取社区或者城市
     * @return
     */
    @RequestMapping(value = "/GetCommunityList", method = RequestMethod.POST)
    @ApiOperation("获取社区或者城市")
    public BizResult getCommunityList(@RequestBody CommunityListRequest request){
        return renHengService.getCommunityList(request);
    }
}