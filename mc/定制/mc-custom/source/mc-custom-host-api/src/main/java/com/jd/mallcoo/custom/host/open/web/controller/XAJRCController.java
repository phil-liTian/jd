package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.xajr.BindAddTagRequest;
import com.jd.mallcoo.custom.contract.dto.xajr.BindDataResponse;
import com.jd.mallcoo.custom.contract.dto.xajr.RemoveTagRequest;
import com.jd.mallcoo.custom.core.service.custom.XAJRCService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;
import java.util.List;

/**
 * 西岸金融城
 */
@RestController
@RequestMapping("XAJRC")
public class XAJRCController extends BaseController {
    @Resource
    private XAJRCService xajrcService;

    @PostMapping(value = "/bindData")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<BindDataResponse>> bindData(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xajrcService.bindData(x), request);
    }

    @PostMapping(value = "/bindAddTag")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> bindAddTag(@RequestBody BindAddTagRequest request) {
        return getResult(x -> xajrcService.bindAddTag(x), request);
    }

    @PostMapping(value = "/removeTag")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> removeTag(@RequestBody RemoveTagRequest request) {
        return getResult(x -> xajrcService.removeTag(x), request);
    }

    @PostMapping(value = "/applyQrCode")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> ApplyQrCode(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xajrcService.ApplyQrCode(x), request);
    }


}
