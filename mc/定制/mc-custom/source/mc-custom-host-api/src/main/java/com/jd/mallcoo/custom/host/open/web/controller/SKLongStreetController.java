package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.WeChatStepRequest;
import com.jd.mallcoo.custom.contract.dto.sklongstreet.*;
import com.jd.mallcoo.custom.core.service.custom.SKLongStreetService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("SKLongStreet")
public class SKLongStreetController extends BaseController {
    @Autowired
    SKLongStreetService skLongStreetService;


    /**
     * 获取微信步数
     * @param request
     * @return
     */
    @PostMapping("weChatStep")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Long> weChatStep(@RequestBody WeChatStepRequest request){
        return getResult(x->skLongStreetService.weChatStep(x),request);
    }

    /**
     * 获取营销活动配置
     * @param request
     * @return
     */
    @PostMapping("getConfig")
    public BizResult<ActiviteConfigResponse> getConfig(@RequestBody BaseUserIdRequest request){
        return getResult(x->skLongStreetService.getConfig(x),request);
    }

    /**
     * 领取奖励
     * @param request
     * @return
     */
    @PostMapping("receive")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> receive(@RequestBody ReceiveRequest request){
        return getResult(x->skLongStreetService.receive(x),request);
    }
    /**
     * 总步数
     * @param request
     * @return
     */
    @PostMapping("stepTotal")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<StepTotalResponse> stepTotal(@RequestBody BaseUserIdRequest request){
        return getResult(x->skLongStreetService.stepTotal(x),request);
    }



    /**
     *领取记录
     * @param request
     * @return
     */
    @PostMapping("receiveList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<ReceiveListResponse>> receiveList(@RequestBody ReceiveListRequest request){
        return getResult(x->skLongStreetService.receiveList(x),request);
    }


}
