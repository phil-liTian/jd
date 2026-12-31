package com.jd.mallcoo.open.api.web.controllers.mp.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.model.mp.GetMpUserByOpenUserIDParam;
import com.jd.mallcoo.open.api.web.model.mp.GetMpUserByTokenParam;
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
 * 小程序用户基础信息控制器
 */
@Api(tags = "小程序用户基础信息接口")
@RestController("MpBaseInfoControllerV1")
@RequestMapping("MpUser/BaseInfo/V1")
public class MpBaseInfoController extends BaseController {

    @Autowired
    private MpOAuthService mpOAuthService;

    /**
     * 通过Token获取用户信息
     *
     * @param param 请求参数
     * @return 用户信息
     */
    @ApiOperation("通过Token获取用户信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByToken")
    public APIResponse<Object> getUserByToken(@RequestBody GetMpUserByTokenParam param) {
        if (StringUtils.isBlank(param.getUserToken())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用服务获取用户信息
        var bizResult = mpOAuthService.getUserByToken(param.getUserToken());
        return new APIResponse<>(bizResult.getBizCode(), bizResult.getMsg(), bizResult.getData());
    }

    /**
     * 通过OpenUserID获取用户信息
     *
     * @param param 请求参数
     * @return 用户信息
     */
    @ApiOperation("通过OpenUserID获取用户信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByOpenUserID")
    public APIResponse<Object> getUserByOpenUserID(@RequestBody GetMpUserByOpenUserIDParam param) {
        if (StringUtils.isBlank(param.getOpenUserID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用服务获取用户信息
        var bizResult = mpOAuthService.getUserByOpenUserId(param.getOpenUserID());
        return new APIResponse<>(bizResult.getBizCode(), bizResult.getMsg(), bizResult.getData());
    }
}
