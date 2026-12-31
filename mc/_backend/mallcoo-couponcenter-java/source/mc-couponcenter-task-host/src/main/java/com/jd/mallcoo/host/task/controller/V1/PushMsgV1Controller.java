package com.jd.mallcoo.host.task.controller.V1;

import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.task.core.service.couponpushmsg.BeToExpirePushMsgService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 推送消息通知Controller
 */
@Api(tags = "推送消息通知接口")
@RestController
@RequestMapping("Push/Msg/v1")
public class PushMsgV1Controller {

    /**
     * 券即将过期消息通知service
     */
    @Autowired
    private BeToExpirePushMsgService beToExpireMsgService;

    /**
     * 聚合需通知的即将过期券任务
     *
     * @return 任务响应
     */
    @ApiOperation("聚合需通知的即将过期券任务")
    @PostMapping("BeAboutToExpire/Aggregate")
    public JobResponse<String> beAboutToExpireAggregate() {
        return beToExpireMsgService.expireAggregate();
    }

    /**
     * 券即将过期消息通知推送任务
     *
     * @return 任务响应
     */
    @ApiOperation("券即将过期消息通知推送任务")
    @PostMapping("BeAboutToExpire/PushMsg")
    public JobResponse<String> expirePushMsg() {
        return beToExpireMsgService.expirePushMsg();
    }
}