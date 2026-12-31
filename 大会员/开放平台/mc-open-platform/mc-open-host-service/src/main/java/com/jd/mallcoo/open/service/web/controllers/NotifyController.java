package com.jd.mallcoo.open.service.web.controllers;

import com.jd.mallcoo.open.contract.openapi.AddNotifyRequest;
import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.core.mongo.open.service.NotifyService;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;


@Api(tags = "通知管理")
@RestController
@RequestMapping("/notify")
public class NotifyController {

    @Autowired
    private NotifyService notifyService;

    /**
     * 调用方为业务系统
     * 业务系统调用开放平台，并写入mq
     *
     * @param request 业务通知第三方请求参数
     * @return
     */
    @PostMapping("/addQueue")
    public OpenApiResponse addQueue(@RequestBody @Validated AddNotifyRequest request) {
        if (CollectionUtils.isEmpty(request.getAppIdList())) {
            return new OpenApiResponse(BizCodeEnum.SUCCESS.getCode(), BizCodeEnum.SUCCESS.getDesc());
        }
        return notifyService.addQueue(request);
    }

}
