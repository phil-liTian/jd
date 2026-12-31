package com.jd.mallcoo.open.api.web.controllers.mp.v3;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.mp.GetMpUserTokenParam;
import com.jd.mallcoo.open.api.web.model.mp.v3.GetMpUserTokenModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.core.mongo.open.service.MpOAuthService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 小程序OAuth授权接口V3
 */
@Api(tags = "小程序OAuth授权接口V3")
@RestController("MpOAuthV3Controller")
@RequestMapping("MpUser/OAuth/V3")
public class MpOAuthV3Controller extends BaseController {

    @Autowired
    private MpOAuthService mpOAuthService;

    /**
     * 获取Token接口（后端接口）
     * V3版本只返回Token，不返回用户信息
     *
     * @param param 请求参数
     * @return Token信息
     */
    @ApiOperation("通过Ticket获取Token")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetToken/ByTicket")
    public APIResponse<GetMpUserTokenModel> getUserToken(@RequestBody GetMpUserTokenParam param) {
        if (StringUtils.isBlank(param.getTicket())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用V1服务获取用户Token
        var bizResult = mpOAuthService.getUserTokenByTicket(param.getTicket());
        if (bizResult.getBizCode() != 1) {
            return new APIResponse<>(bizResult.getBizCode(), bizResult.getMsg(), null);
        }

        // V3版本只返回Token
        GetMpUserTokenModel result = new GetMpUserTokenModel();
        result.setUserToken(bizResult.getData().getUserToken());
        return ResponseBuilder.success(result);
    }
}
