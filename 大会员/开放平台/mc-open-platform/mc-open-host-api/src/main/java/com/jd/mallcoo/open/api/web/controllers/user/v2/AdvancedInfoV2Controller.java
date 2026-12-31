package com.jd.mallcoo.open.api.web.controllers.user.v2;

import com.jd.mallcoo.open.api.web.client.user.UserApi;
import com.jd.mallcoo.open.api.web.client.user.request.AddMallCardMQRequest;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.v2.param.AddMallCardParam;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;

/**
 * 用户高级信息接口 V2
 *
 * @author converted from C#
 */
@Api(tags = "用户高级信息接口V2")
@Slf4j
@RestController
@RequestMapping("/User/AdvancedInfo/V2")
public class AdvancedInfoV2Controller extends BaseController {

    @Autowired
    private UserApi userApi;

    /**
     * 会员注册事件
     *
     * @param param 注册参数
     * @return 处理结果
     */
    @ApiOperation("会员注册事件")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/AddMallCard")
    public APIResponse<Void> addMallCard(@RequestBody @Validated AddMallCardParam param) {
        // 参数校验：手机号和RefID不能同时为空
        if (StringUtils.isEmpty(param.getMobile()) && StringUtils.isEmpty(param.getRefID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        try {
            // 构建开卡请求
            AddMallCardMQRequest request = new AddMallCardMQRequest();
            request.setMobile(param.getMobile());
            request.setMallID(basicInfo.getMallID());
            request.setCardNo(param.getCardNo());
            request.setCode(param.getCode());
            request.setCardTitle(urlDecode(param.getCardTitle()));
            request.setCreateTime(param.getCreateTime());

            // 调用开卡接口
            ResultVO<Void> response = userApi.addMallCardMQ(request);

            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                return ResponseBuilder.create(ClientCode.valueOf(String.valueOf(response.code)), response.msg);
            }

            return ResponseBuilder.create(ClientCode.SUCCESS);
        } catch (Exception e) {
            log.error("AddMallCard error", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * URL解码辅助方法
     */
    private String urlDecode(String value) {
        if (StringUtils.isEmpty(value)) {
            return value;
        }
        try {
            return URLDecoder.decode(value, StandardCharsets.UTF_8.name());
        } catch (Exception e) {
            return value;
        }
    }
}
