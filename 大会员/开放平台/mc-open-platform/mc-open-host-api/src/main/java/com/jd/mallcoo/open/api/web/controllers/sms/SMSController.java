package com.jd.mallcoo.open.api.web.controllers.sms;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.sms.param.SendMsgParam;
import com.jd.mallcoo.open.api.web.model.sms.param.SendVCodeParam;
import com.jd.mallcoo.open.api.web.service.sms.SMSService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.util.StringUtils;
import org.springframework.web.bind.annotation.*;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;

/**
 * 短信
 */
@Slf4j
@RestController
@RequestMapping("/SMS/V1")
@Api(tags = "短信接口")
public class SMSController extends BaseController {

    @Autowired
    private SMSService smsService;

    @Value("${sms.expired.time:30}")
    private Long smsExpiredTime;

    /**
     * 发送验证码
     * @param param 参数
     * @return 过期时间（秒）
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Send/VCode")
    @ApiOperation(value = "发送验证码", notes = "获取验证码")
    public APIResponse<Long> sendVCode(@RequestBody SendVCodeParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        long minutes = smsExpiredTime != null && smsExpiredTime > 0 ? smsExpiredTime : 30L;

        APIResponse<Long> result = smsService.sendVCode(
                basicInfo.getAppID(),
                basicInfo.getPublicKey(),
                basicInfo.getMallID(),
                param.getMobile(),
                param.getSmsType(),
                minutes
        );

        if (result.getCode() == ClientCode.SUCCESS.getCode()) {
            result.setData(minutes * 60);
        }
        return result;
    }

    /**
     * 发送短消息
     * @param param 参数
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Send/Msg")
    @ApiOperation(value = "发送短消息", notes = "发送短消息")
    public APIResponse<Void> sendMsg(@RequestBody SendMsgParam param) {
        if (param == null || !StringUtils.hasText(param.getMobile()) ||
            !StringUtils.hasText(param.getContent())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        String content;
        try {
            content = URLDecoder.decode(param.getContent(), StandardCharsets.UTF_8.name());
        } catch (Exception e) {
            content = param.getContent();
        }

        return smsService.sendMsg(basicInfo, param.getMobile(), content);
    }
}
