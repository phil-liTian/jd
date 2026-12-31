package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.dfxtd.GetInviteActivityDetailRequest;
import com.jd.mallcoo.custom.contract.response.dfxtd.ConfirmOpenResponse;
import com.jd.mallcoo.custom.contract.response.dfxtd.InviteActivityDtoResponse;
import com.jd.mallcoo.custom.core.service.custom.DFXTDInviteService;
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
 * @author liupeng
 * @date 2022/1/13, 0007 16:03
 */
@RestController
@Api(tags = "东方新天地-定制邀新")
@RequestMapping("DFXTD/Invite")
public class DFXTDInviteController extends BaseController {

    @Autowired
    private DFXTDInviteService inviteService;

    @ApiOperation("查询活动列表")
    @RequestMapping(value = "/GetActivityList", method = RequestMethod.POST)
    public BizResult<Pager<InviteActivityDtoResponse>> GetActivityList(@RequestBody BasePageRequest request){
        return getResult(x -> inviteService.getActivityList(x), request);
    }


    @ApiOperation("查询活动详情")
    @RequestMapping(value = "/GetActivityDetail", method = RequestMethod.POST)
    public BizResult<InviteActivityDtoResponse> GetActivityDetail(@RequestBody GetInviteActivityDetailRequest request){
        return getResult(x -> inviteService.getActivityDetail(x), request);
    }


    @ApiOperation("确认开通")
    @RequestMapping(value = "/ConfirmOpen", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ConfirmOpenResponse> ConfirmOpen(@RequestBody GetInviteActivityDetailRequest request){
        return getResult(x -> inviteService.confirmOpen(x), request);
    }


}
