package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.zhonghai.GetMemberCodeResponse;
import com.jd.mallcoo.custom.contract.request.zhonghai.*;
import com.jd.mallcoo.custom.core.service.custom.ZhongHaiService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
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
 * @date 2022/1/7, 0007 16:03
 */
@RestController
@Api(tags = "中海中心一码付")
@RequestMapping("ZHZX")
public class ZhongHaiController extends BaseController {

    @Autowired
    private ZhongHaiService zhongHaiService;

    @RequestMapping(value = "/GetMemberCode", method = RequestMethod.POST)
    @ApiOperation("会员信息查询[支付码]")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetMemberCodeResponse> GetMemberCode(
            @RequestBody BaseUserIdRequest request) {
        return getResult(x->zhongHaiService.getMemberCode(x), request);
    }


    @RequestMapping(value = "/SignInAsMember", method = RequestMethod.POST)
    @ApiOperation("签约银联")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> SignInAsMember(
            @RequestBody SignInAsMemberRequest request) {
        return getResult(x->zhongHaiService.signInAsMember(x), request);
    }


    @RequestMapping(value = "/TicketCollection", method = RequestMethod.POST)
    @ApiOperation("票券领取")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> TicketCollection(
            @RequestBody TicketCollectionRequest request) {
        return getResult(x->zhongHaiService.ticketCollection(x), request);
    }


    @RequestMapping(value = "/GetAgreement", method = RequestMethod.POST)
    @ApiOperation("一码付协议")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<String> GetAgreement(
            @RequestBody BaseMallIDRequest request) {
        return getResult(x->zhongHaiService.getAgreement(x), request);
    }

    /**
     * 获取订单链接
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetOrderUrl", method = RequestMethod.POST)
    @ApiOperation("获取订单链接")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<String> GetOrderUrl(
            @RequestBody BaseMallIDRequest request) {
        return getResult(x->zhongHaiService.getOrderUrl(x), request);
    }

    //region 中海业主

    /**
     * 获取验证码
     * @return
     */
    @RequestMapping(value = "/SendSmSOwnerCode", method = RequestMethod.POST)
    @ApiOperation("发送验证码")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO sendSmSOwnerCode(@RequestBody OwnerCodeRequest request){
        return zhongHaiService.sendSmSOwnerCode(request);
    }

    /**
     * 验证业主
     * @param request
     * @return
     */
    @RequestMapping(value = "/VerifyOwner", method = RequestMethod.POST)
    @ApiOperation("验证业主")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult  verifyOwner(@RequestBody VerifyOwnerRequest request) {
        return zhongHaiService.verifyOwner(request);
    }

    /**
     * 领取业主奖励
     * @return
     */
    @RequestMapping(value = "/ReceiveOwnerReward", method = RequestMethod.POST)
    @ApiOperation("领取业主奖励")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult  receiveOwnerReward(@RequestBody ReceiveOwnerRewardRequest request){
        return zhongHaiService.receiveOwnerReward(request);
    }
    //endregion
}
