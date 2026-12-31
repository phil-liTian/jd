package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.dto.comm.AddPersonalAuthRequest;
import com.jd.mallcoo.custom.contract.dto.comm.PersonalAuthRequest;
import com.jd.mallcoo.custom.core.service.custom.SuningService;
import com.jd.mallcoo.custom.core.service.custom.VerificationService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 对内部提供基础服务能力的接口
 */
@RestController
@RequestMapping("/Service")
@Api(tags = "基础服务接口")
public class ServiceController extends BaseContoller{
    /**
     * 认证服务
     */
    @Autowired
    private VerificationService verificationService;

    /**
     * 身份认证额度增加(内部服务)
     * @return
     */
    @PostMapping("addPersonalAuth")
    public BizResult addPersonalAuth(@RequestBody AddPersonalAuthRequest request){
        return verificationService.addPersonalAuth(request);
    }

    /**
     * 二要素身份认证
     * @return
     */
    @PostMapping("PersonalCheck")
    public BizResult<String> personalCheck(@RequestBody PersonalAuthRequest request){
        return verificationService.personalCheck(request);
    }
}
