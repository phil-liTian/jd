package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.xhj.ExchangeRecordDto;
import com.jd.mallcoo.custom.contract.dto.xhj.ScrollMessageConfigDto;
import com.jd.mallcoo.custom.contract.dto.xhj.TicketDto;
import com.jd.mallcoo.custom.contract.dto.xhj.UsableBonusDto;
import com.jd.mallcoo.custom.contract.request.xhj.BindMemberRequest;
import com.jd.mallcoo.custom.contract.request.xhj.ExchangeRecordRequest;
import com.jd.mallcoo.custom.contract.request.xhj.ExchangeThePointRequest;
import com.jd.mallcoo.custom.core.service.custom.XHJService;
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

import javax.crypto.BadPaddingException;
import javax.crypto.IllegalBlockSizeException;
import javax.crypto.NoSuchPaddingException;
import java.security.InvalidKeyException;
import java.security.NoSuchAlgorithmException;


@RestController
@RequestMapping("/XHJ")
@Api(tags = "新鸿基接口")
public class XHJController {
    @Autowired
    private XHJService xhjService;
    /**
     * 获取组件配置
     * @param request
     * @return
     */
    @ApiOperation("获取组件配置")
    @PostMapping(value = "/GetScrollMessageConfig")
    public BizResult<ScrollMessageConfigDto> getScrollMessageConfig(@RequestBody BaseMallIDRequest request) {
        return xhjService.getScrollMessageConfig(request);
    }

    @ApiOperation("获取清零积分")
    @PostMapping(value = "/GetUsableBonus")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<UsableBonusDto>  getUsableBonus(@RequestBody BaseMallIDRequest request) {
        return xhjService.getUsableBonus(request);
    }

    //region 兑换积分

    /**
     * 获取Ticket
     * @param request
     * @return
     * @throws NoSuchPaddingException
     * @throws IllegalBlockSizeException
     * @throws NoSuchAlgorithmException
     * @throws BadPaddingException
     * @throws InvalidKeyException
     */
    @ApiOperation("获取Ticket")
    @PostMapping(value = "/GetTicket")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<TicketDto> getTicket(@RequestBody BaseMallIDRequest request) throws Exception {
        return xhjService.getTicket(request);
    }

    /**
     * 绑定用户
     */
    @ApiOperation("绑定会员")
    @PostMapping(value = "/BindMember")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult bindMember(@RequestBody BindMemberRequest request){
        return xhjService.bindMember(request);
    }

    /**
     * 解绑用户
     */
    @ApiOperation("解绑会员")
    @PostMapping(value = "/UnBindMember")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult unBindMember(@RequestBody BaseMallIDRequest request){
        return xhjService.unBindMember(request);
    }
    /**
     * 兑换
     * @param request
     * @return
     */
    @ApiOperation("兑换")
    @PostMapping(value = "/ExchangeThePoint")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult exchangeThePoint(@RequestBody ExchangeThePointRequest request)
    {
        return xhjService.exchangeThePoint(request);
    }
    /**
     * 解绑用户
     */
    @ApiOperation("获取兑换配置")
    @PostMapping(value = "/GetExchangeConfig")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult getExchangeConfig(@RequestBody BaseMallIDRequest request){
        return xhjService.getExchangeConfig(request);
    }
    /**
     *获取兑换记录
     * @return
     */
    @ApiOperation("获取兑换记录")
    @PostMapping(value = "/GetExchangeRecord")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult<ExchangeRecordDto> getExchangeRecord(@RequestBody ExchangeRecordRequest request){
        return xhjService.getExchangeRecord(request);
    }
    //endregion
}
