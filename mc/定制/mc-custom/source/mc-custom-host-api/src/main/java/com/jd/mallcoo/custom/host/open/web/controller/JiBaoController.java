package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.WeChatStepRequest;
import com.jd.mallcoo.custom.contract.dto.jibao.*;
import com.jd.mallcoo.custom.core.service.custom.JiBaoService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping("JiBao")
public class JiBaoController extends BaseController {
    @Autowired
    private JiBaoService jiBaoService;

    @PostMapping("submitQuestion")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> submitQuestion(@RequestBody SubmitQuestionRequest request) {
        return getResult(x -> jiBaoService.submitQuestion(x), request);
    }

    @PostMapping("pickupTask")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> pickupTask(@RequestBody PickupTaskRequest request) {
        return getResult(x -> jiBaoService.pickupTask(x), request);
    }

    @PostMapping("getUserPickupTasks")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<UserPickupTasksResponse>> getUserPickupTasks(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> jiBaoService.getUserPickupTasks(x), request);
    }

    @PostMapping("weChatStep")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Long> weChatStep(@RequestBody WeChatStepRequest request) {
        return getResult(x -> jiBaoService.weChatStep(x), request);
    }

    @PostMapping("receivePoints")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> receivePoints(@RequestBody ReceivePointsRequest request) {
        return getResult(x -> jiBaoService.receivePoints(x), request);
    }

    @PostMapping("AwardRecord")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<AwardRecordResponse>> AwardRecord(@RequestBody AwardRecordRequest request) {
        return getResult(x -> jiBaoService.AwardRecord(x), request);
    }
    @PostMapping("totalAwardRecord")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Double> totalAwardRecord(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> jiBaoService.totalAwardRecord(x), request);
    }

    @PostMapping("BrowseReceive")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> BrowseReceive(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> jiBaoService.BrowseReceive(x), request);
    }





}
