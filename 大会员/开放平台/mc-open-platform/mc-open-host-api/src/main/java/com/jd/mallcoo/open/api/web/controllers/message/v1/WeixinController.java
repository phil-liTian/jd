package com.jd.mallcoo.open.api.web.controllers.message.v1;

import com.jd.mallcoo.open.api.web.client.message.MessageApiClient;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.client.message.request.WeixinTemplateMessageRequest;
import com.jd.mallcoo.open.api.web.client.user.UserApi;
import com.jd.mallcoo.open.api.web.client.user.request.MallCardGetRequest;
import com.jd.mallcoo.open.api.web.client.user.response.MallCardModel;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.message.WeiXinTemplateMsgParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 微信消息推送控制器
 */
@Api(tags = "微信消息推送接口")
@RestController
@RequestMapping("Message/Weixin/V1")
public class WeixinController extends BaseController {

    @Autowired
    private MessageApiClient messageApiClient;

    @Autowired
    private UserApi userApiClient;

    /**
     * 发送微信模板消息
     *
     * @param param 模板消息参数
     * @return 响应结果
     */
    @ApiOperation("发送微信模板消息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/SendTM")
    public APIResponse<Void> sendTemplateMessage(@RequestBody WeiXinTemplateMsgParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        if (basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        try {
            // 获取用户ID
            Long userId = getUserId(basicInfo.getMallID(), param.getMobile(), param.getMallCardNo());
            if (userId == null) {
                return ResponseBuilder.create(ClientCode.NOT_MEMBER);
            }

            WeixinTemplateMessageRequest request = new WeixinTemplateMessageRequest();
            request.setMallId(basicInfo.getMallID());
            request.setUserId(userId);
            request.setTemplateId(param.getTemplateID());
            request.setData(param.getData());
            request.setUrl(param.getUrl());
            request.setAppId(param.getAppId());
            request.setPagePath(param.getPagePath());

            messageApiClient.weixinTemplateMessage(request);

            return ResponseBuilder.success();
        } catch (Exception ex) {
            logger.error("发送微信模板消息异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    private Long getUserId(Long mallId, String mobile, String mallCardNo) {
        if (StringUtils.isBlank(mobile) && StringUtils.isBlank(mallCardNo)) {
            return null;
        }

        MallCardGetRequest userRequest = new MallCardGetRequest();
        userRequest.setMallID(mallId);
        userRequest.setMobile(mobile);
        userRequest.setCardNO(mallCardNo);

        com.jd.mallcoo.rpc.rest.entity.ResultVO<MallCardModel> userResponse = userApiClient.getMallCard(userRequest);
        if (userResponse == null || userResponse.code != 1 || userResponse.data == null) {
            return null;
        }
        return userResponse.data.getUid();
    }
}