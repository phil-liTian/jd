package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.base.mq.UserMobileChangeRequest;
import com.jd.mallcoo.custom.core.service.custom.XAJRCService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;

@RestController
@RequestMapping("XAJRC")
public class XAJRCController extends BaseContoller {
    @Resource
    private XAJRCService xajrcService;

    @PostMapping(value = "/CreateMemberNotify")
    public BizResult<String> CreateMemberNotify(@RequestBody MQOpenOrBindingMallCardModel request) {
        return getResult(x -> xajrcService.CreateMemberNotify(x), request);
    }

    @PostMapping(value = "/mobileChange")
    public BizResult<String> mobileChange(@RequestBody UserMobileChangeRequest request) {
        return getResult(x -> xajrcService.mobileChange(x), request);
    }
}
