package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.bahq.CommunityRequest;
import com.jd.mallcoo.custom.contract.request.bahq.OwnerVerifyRequest;
import com.jd.mallcoo.custom.contract.response.bahq.BuildingResponse;
import com.jd.mallcoo.custom.contract.response.bahq.CommunityResponse;
import com.jd.mallcoo.custom.contract.response.bahq.OwnerVerifyResponse;
import com.jd.mallcoo.custom.core.service.custom.BAHQOwnerApiService;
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

import javax.validation.Valid;
import java.util.List;

/**
 * @Description 宝安华强业主api接口
 * @Author qianbingshun.1
 * @Date 2025/10/17 14:23
 **/
@RestController
@Api(tags = "宝安华强业主")
@RequestMapping("/BAHQOwner")
public class BAHQOwnerApiController extends BaseController {

    @Autowired
    private BAHQOwnerApiService bahqOwnerApiService;

    @RequestMapping(value = "/getCommunityList", method = RequestMethod.POST)
    @ApiOperation("查询商场关联的小区列表")
    public BizResult<List<CommunityResponse>> getCommunityList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> bahqOwnerApiService.getCommunityList(x), request);
    }

    @RequestMapping(value = "/getCommunityBuildings", method = RequestMethod.POST)
    @ApiOperation("查询小区的楼栋|楼层|室号数据")
    public BizResult<List<BuildingResponse>> getCommunityBuildings(@RequestBody CommunityRequest request) {
        return getResult(x -> bahqOwnerApiService.getCommunityBuildings(x), request);
    }

    @RequestMapping(value = "/submitOwnerVerifyInfo", method = RequestMethod.POST)
    @ApiOperation("提交业主认证信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Long> submitOwnerVerifyInfo(@RequestBody @Valid OwnerVerifyRequest request) {
        return getResult(x -> bahqOwnerApiService.submitOwnerVerifyInfo(x), request);
    }

    @RequestMapping(value = "/getOwnerVerifyInfo", method = RequestMethod.POST)
    @ApiOperation("查询个人最新一条业主认证信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<OwnerVerifyResponse> getOwnerVerifyInfo(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> bahqOwnerApiService.getOwnerVerifyInfo(x), request);
    }

}
