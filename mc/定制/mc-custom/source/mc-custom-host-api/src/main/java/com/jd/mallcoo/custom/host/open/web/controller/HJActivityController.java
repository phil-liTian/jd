package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.request.hjactivity.FillQueueInfoRequest;
import com.jd.mallcoo.custom.contract.response.hjactivity.*;
import com.jd.mallcoo.custom.core.service.custom.HJActivityService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@Api(tags = "荟聚活动API")
@RequestMapping("HJActivity")
public class HJActivityController extends BaseController{

    @Autowired
    private HJActivityService hjActivityService;

    @ApiOperation("查询荟聚活动")
    @RequestMapping(value = "/GetQueueActivityDetail", method = RequestMethod.POST)
    public BizResult<QueueActivityResponse> getQueueActivityDetail(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hjActivityService.getQueueActivityDetail(x), request);
    }

    @ApiOperation("获取排队信息")
    @RequestMapping(value = "/GetQueueDetail", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetQueueResponse> GetQueueDetail(@RequestBody BaseUserIdRequest request){
        return getResult(x -> hjActivityService.getQueueDetail(x), request);
    }

    @ApiOperation("直接排队")
    @RequestMapping(value = "/ConfirmQueue", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<FillQueueInfoResponse> confirmQueue(@RequestBody FillQueueInfoRequest request){
        return getResult(x -> hjActivityService.confirmQueue(x), request);
    }


    @ApiOperation("黑名单限制-查询黑名单限制信息")
    @RequestMapping(value = "/GetBlackInfo", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<BlackInfoResponse> getBlacklistInfo(@RequestBody BaseUserIdRequest request){
        request.setUserId(LoginUtil.getUserId());
        return hjActivityService.getBlacklistInfo(request);
    }

    @ApiOperation("查询活动规则")
    @RequestMapping(value = "/GetActivityConfig", method = RequestMethod.POST)
    public BizResult<String> GetActivityConfig(@RequestBody BaseMallIDRequest request){
        return hjActivityService.getActivityConfig(request);
    }

    @ApiOperation("提交排队信息[已废弃]")
    @RequestMapping(value = "/FillQueueInfo", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @Deprecated
    public BizResult<FillQueueInfoResponse> fillQueueInfo(@RequestBody FillQueueInfoRequest request){
        return getResult(x -> hjActivityService.fillQueueInfo(x), request);
    }

    @ApiOperation("确认排队[已废弃]")
    @RequestMapping(value = "/ConfirmQueueInfo", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @Deprecated
    public BizResult<FillQueueInfoResponse> confirmQueueInfo(@RequestBody IdRequest request){
        return getResult(x -> hjActivityService.confirmQueueInfo(x), request);
    }


    @ApiOperation("获取当前排号信息")
    @RequestMapping(value = "/GetQueueInfo", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetQueueInfoResponse> getQueueInfo(@RequestBody IdRequest request){
        return getResult(x -> hjActivityService.getQueueInfo(x), request);
    }

    @ApiOperation("取消排队")
    @RequestMapping(value = "/CancelQueueInfo", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> cancelQueueInfo(@RequestBody IdRequest request){
        return getResult(x -> hjActivityService.cancelQueueInfo(x), request);
    }

}
