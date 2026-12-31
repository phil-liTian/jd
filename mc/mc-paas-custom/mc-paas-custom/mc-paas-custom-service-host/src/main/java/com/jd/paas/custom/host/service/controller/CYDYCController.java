package com.jd.paas.custom.host.service.controller;


import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.service.contract.request.CYDYCMQActivityNotifyRequest;
import com.jd.paas.custom.service.contract.request.CYDYCMQActivityTicketNotifyRequest;
import com.jd.paas.custom.service.contract.request.CYDYCMQActivityTicketRefundNotifyRequest;
import com.jd.paas.custom.service.core.service.CYDYCService;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@Api(tags = "朝阳大悦城")
@RequestMapping("CYDYC")
public class CYDYCController{
    @Autowired
    private CYDYCService cydycService;

    /**
     * 大悦城摩天轮报名
     * @param request 入参
     * @return
     */
    @PostMapping(value = "activitySignNotify")
    public BizResult<Boolean> activitySignNotify(@RequestBody CYDYCMQActivityTicketNotifyRequest request) {
        return new BizResult<>(cydycService.activitySignNotify(request));
    }

    /**
     * 大悦城摩天轮退单成功
     * @param request 入参
     * @return
     */
    @PostMapping(value = "activityCancelNotify")
    public BizResult<Boolean> activityCancelNotify(@RequestBody CYDYCMQActivityTicketRefundNotifyRequest request) {
        return new BizResult<>(cydycService.activityCancelNotify(request));
    }

    /**
     * 大悦城摩天轮报名成功
     * @param request 入参
     * @return
     */
    @PostMapping(value = "activityNotify")
    public BizResult<Boolean> activityNotify(@RequestBody CYDYCMQActivityNotifyRequest request) {
        return new BizResult<>(cydycService.activityNotify(request));
    }


    @PostMapping(value = "skywheelPlay")
    public BizResult<Boolean> skywheelPlay() {
        return new BizResult<>(cydycService.skywheelPlay());
    }
}
