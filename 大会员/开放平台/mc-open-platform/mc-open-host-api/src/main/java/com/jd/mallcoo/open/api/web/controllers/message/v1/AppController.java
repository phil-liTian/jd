package com.jd.mallcoo.open.api.web.controllers.message.v1;

import com.jd.mallcoo.open.api.web.client.message.MessageApiClient;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.client.message.request.OpenBatchMessageRequest;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.message.AppBatchPushMsgParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;

/**
 * App消息推送控制器
 */
@Api(tags = "App消息推送接口")
@RestController
@RequestMapping("Message/App/V1")
public class AppController extends BaseController {

    @Autowired
    private MessageApiClient messageApiClient;

    /**
     * App批量推送消息
     *
     * @param param 推送参数
     * @return 响应结果
     */
    @ApiOperation("App批量推送消息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/BatchPushMessage")
    public APIResponse<Void> batchPushMessage(@RequestBody AppBatchPushMsgParam param) {
        if (param == null || param.getMobileList() == null || param.getMobileList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        try {
            String title = param.getTitle();
            String content = param.getContent();
            try {
                title = URLDecoder.decode(param.getTitle(), StandardCharsets.UTF_8);
                content = URLDecoder.decode(param.getContent(), StandardCharsets.UTF_8);
            } catch (Exception e) {
                logger.warn("URL解码失败", e);
            }

            OpenBatchMessageRequest request = new OpenBatchMessageRequest();
            request.setMallId(basicInfo.getMallID());
            request.setTels(param.getMobileList());
            request.setTitle(title);
            request.setContent(content);
            request.setRedirect(param.getUrl());
            request.setChannel("App");

            messageApiClient.openBatchMessage(request);

            return ResponseBuilder.success();
        } catch (Exception ex) {
            logger.error("App批量推送消息异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }
}
