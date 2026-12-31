package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.dto.cddyc.CYDYCMQActivityNotifyRequest;
import com.jd.mallcoo.custom.contract.dto.cddyc.CYDYCMQActivityTicketNotifyRequest;
import com.jd.mallcoo.custom.contract.dto.cddyc.CYDYCMQActivityTicketRefundNotifyRequest;
import com.jd.mallcoo.custom.core.service.custom.CYDYCService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@Api(tags = "朝阳大悦城")
@RequestMapping("CYDYC")
public class CYDYCController extends BaseContoller {
    @Autowired
    private CYDYCService cydycService;

    @PostMapping(value = "activitySignNotify")
    public BizResult<Boolean> activitySignNotify(@RequestBody CYDYCMQActivityTicketNotifyRequest request) {
        return getResult(x -> cydycService.activitySignNotify(x), request);
    }

    @PostMapping(value = "activityCancelNotify")
    public BizResult<Boolean> activityCancelNotify(@RequestBody CYDYCMQActivityTicketRefundNotifyRequest request) {
        return getResult(x -> cydycService.activityCancelNotify(x), request);
    }
    @PostMapping(value = "activityNotify")
    public BizResult<Boolean> activityNotify(@RequestBody CYDYCMQActivityNotifyRequest request) {
        return getResult(x -> cydycService.activityNotify(x), request);
    }


    @PostMapping(value = "skywheelPlay")
    public BizResult<Boolean> skywheelPlay() {
        return getResult(() -> cydycService.skywheelPlay());
    }
}
