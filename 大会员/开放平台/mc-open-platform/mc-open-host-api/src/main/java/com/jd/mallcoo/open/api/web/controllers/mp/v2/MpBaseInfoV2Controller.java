package com.jd.mallcoo.open.api.web.controllers.mp.v2;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.model.mp.GetMpUserByOpenUserIDParam;
import com.jd.mallcoo.open.api.web.model.mp.GetMpUserByTokenParam;
import com.jd.mallcoo.open.api.web.model.mp.v2.GetMpUserByOpenUserIDModel;
import com.jd.mallcoo.open.api.web.model.mp.v2.GetMpUserByTokenModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.contract.openapi.dto.MpUserTokenDTO;
import com.jd.mallcoo.open.core.mongo.open.service.MpOAuthService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;

/**
 * 基础用户信息接口
 */
@Api(tags = "小程序用户基础信息接口V2")
@RestController("MpBaseInfoV2Controller")
@RequestMapping("MpUser/BaseInfo/V2")
public class MpBaseInfoV2Controller extends BaseController {

    @Autowired
    private MpOAuthService mpOAuthService;

    /**
     * 获取用户信息接口[通过token]
     *
     * @param param 请求参数
     * @return 用户信息
     */
    @ApiOperation("通过Token获取用户信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByToken")
    public APIResponse<GetMpUserByTokenModel> getUserByToken(@RequestBody GetMpUserByTokenParam param) {
        if (StringUtils.isBlank(param.getUserToken())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用V1服务获取基础用户信息
        var bizResult = mpOAuthService.getUserByToken(param.getUserToken());
        if (bizResult.getBizCode() != 1) {
            return new APIResponse<>(bizResult.getBizCode(), bizResult.getMsg(), null);
        }

        // 转换为V2模型
        GetMpUserByTokenModel result = convertToV2TokenModel(bizResult.getData());
        return ResponseBuilder.success(result);
    }

    /**
     * 通过用户ID获取用户信息
     * 注：此接口一年没有访问量，已注释实现
     *
     * @param param 请求参数
     * @return 用户信息
     */
    @ApiOperation("通过OpenUserID获取用户信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByOpenUserID")
    public APIResponse<GetMpUserByOpenUserIDModel> getUserByOpenUserID(@RequestBody GetMpUserByOpenUserIDParam param) {
        // 此接口已注释掉，一年没有访问量
        return ResponseBuilder.success(new GetMpUserByOpenUserIDModel());
    }

    /**
     * 转换为V2 Token模型
     */
    private GetMpUserByTokenModel convertToV2TokenModel(MpUserTokenDTO v1Data) {
        GetMpUserByTokenModel result = new GetMpUserByTokenModel();
        result.setOpenUserId(v1Data.getOpenUserId());
        result.setMobile(v1Data.getMobile());
        result.setRealName(v1Data.getRealName());
        result.setNickName(v1Data.getNickName());
        result.setCompany(v1Data.getCompany());
        result.setIdentityType(v1Data.getIdentityType());
        // V2特有字段：权限列表（暂不返回）
        result.setPermissionList(new ArrayList<>());
        return result;
    }
}
