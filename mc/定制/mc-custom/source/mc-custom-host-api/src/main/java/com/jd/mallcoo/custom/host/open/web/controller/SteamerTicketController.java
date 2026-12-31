package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.steamerticket.GetVisitorListRequest;
import com.jd.mallcoo.custom.contract.response.steamerticket.GetUserOrderResponse;
import com.jd.mallcoo.custom.contract.response.steamerticket.GetUserTicketResponse;
import com.jd.mallcoo.custom.core.service.custom.SteamerTicketService;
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

import java.time.LocalDate;
import java.time.format.DateTimeFormatter;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:03
 */
@RestController
@Api(tags = "北外滩国客中心")
@RequestMapping("BWTST")
public class SteamerTicketController extends BaseController {

    @Autowired
    private SteamerTicketService steamerTicketService;

    @RequestMapping(value = "/GetUserAndSteamer", method = RequestMethod.POST)
    @ApiOperation("查询当前用户信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetUserOrderResponse> getUserAndSteamer(
            @RequestBody BaseUserIdRequest request) {
        return getResult(x->steamerTicketService.getUserAndSteamer(x), request);
    }

    @RequestMapping(value = "/GetUserTicket", method = RequestMethod.POST)
    @ApiOperation("查询当前用户登船凭证")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetUserTicketResponse> getUserTicket(
            @RequestBody GetVisitorListRequest request) {
        return getResult(x->steamerTicketService.getUserTicket(x), request);
    }


}
