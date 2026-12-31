package com.jd.mallcoo.open.service.web.controllers;


import com.jd.mallcoo.open.contract.openapi.AddCallbackRequest;
import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.core.mongo.open.service.CallbackService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;


@Api(tags = "回调管理")
@RestController
@RequestMapping("/callback")
public class CallbackController {

    @Autowired
    private CallbackService callbackService;

    /**
     * 调用方为业务系统
     * 业务系统回调开放平台，开放平台将回调信息进行处理，并写入mq
     *
     * @param request
     * @return
     */
    @PostMapping("/addQueue")
    public OpenApiResponse addQueue(@RequestBody @Validated AddCallbackRequest request) {

        return callbackService.addQueue(request);
    }

}
