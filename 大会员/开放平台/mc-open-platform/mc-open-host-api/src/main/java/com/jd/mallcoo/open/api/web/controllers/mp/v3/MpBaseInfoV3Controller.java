package com.jd.mallcoo.open.api.web.controllers.mp.v3;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.mp.GetMpUserByTokenParam;
import com.jd.mallcoo.open.api.web.model.mp.v3.*;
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
import java.util.List;

/**
 * 基础用户信息接口V3
 */
@Api(tags = "小程序用户基础信息接口V3")
@RestController("MpBaseInfoV3Controller")
@RequestMapping("MpUser/BaseInfo/V3")
public class MpBaseInfoV3Controller extends BaseController {

    @Autowired
    private MpOAuthService mpOAuthService;

    /**
     * 本地CRM站点ID
     */
    private static final int DEFAULT_SITE_ID = 1;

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

        // 转换为V3模型
        GetMpUserByTokenModel result = convertToV3TokenModel(bizResult.getData());
        return ResponseBuilder.success(result);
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
    public APIResponse<GetMpUserByOpenUserIDModel> getUserByOpenUserID(@RequestBody GetMpUserByOpenUserIDParam param) {
        if (StringUtils.isBlank(param.getOpenUserID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用V1服务获取基础用户信息
        var bizResult = mpOAuthService.getUserByOpenUserId(param.getOpenUserID());
        if (bizResult.getBizCode() != 1) {
            return new APIResponse<>(bizResult.getBizCode(), bizResult.getMsg(), null);
        }

        // 转换为V3模型
        GetMpUserByOpenUserIDModel result = convertToV3OpenUserModel(bizResult.getData());
        return ResponseBuilder.success(result);
    }

    /**
     * 通过用户ID获取用户权限
     * 注：需要集成权限服务，暂返回空列表
     *
     * @param param 请求参数
     * @return 权限列表
     */
    @ApiOperation("获取用户权限列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Permission/GetList")
    public APIResponse<List<PermissionModel>> getUserPermissionList(@RequestBody GetMpUserByOpenUserIDParam param) {
        if (StringUtils.isBlank(param.getOpenUserID()) && StringUtils.isBlank(param.getUserToken())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 暂返回空列表，需要集成权限服务
        return ResponseBuilder.success(new ArrayList<>());
    }

    /**
     * 验证用户是否有权限
     * 注：需要集成权限服务，暂返回false
     *
     * @param param 请求参数
     * @return 是否有权限
     */
    @ApiOperation("验证用户是否有权限")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Permission/Check")
    public APIResponse<Boolean> checkUserPermission(@RequestBody GetMpUserByOpenUserIDParam param) {
        if (StringUtils.isBlank(param.getOpenUserID()) && StringUtils.isBlank(param.getUserToken())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 暂返回false，需要集成权限服务
        return ResponseBuilder.success(false);
    }

    /**
     * 校验用户Token
     *
     * @param param 请求参数
     * @return 校验结果
     */
    @ApiOperation("校验用户Token")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/CheckToken")
    public APIResponse<Void> checkUser(@RequestBody CheckUserParam param) {
        if (StringUtils.isBlank(param.getUserToken()) && StringUtils.isBlank(param.getOpenUserID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 通过Token或OpenUserID校验用户
        if (StringUtils.isNotBlank(param.getUserToken())) {
            var bizResult = mpOAuthService.getUserByToken(param.getUserToken());
            if (bizResult.getBizCode() != 1) {
                return new APIResponse<>(bizResult.getBizCode(), bizResult.getMsg(), null);
            }
        } else {
            var bizResult = mpOAuthService.getUserByOpenUserId(param.getOpenUserID());
            if (bizResult.getBizCode() != 1) {
                return new APIResponse<>(bizResult.getBizCode(), bizResult.getMsg(), null);
            }
        }

        return ResponseBuilder.success();
    }

    /**
     * 转换为V3 Token模型
     */
    private GetMpUserByTokenModel convertToV3TokenModel(MpUserTokenDTO v1Data) {
        GetMpUserByTokenModel result = new GetMpUserByTokenModel();
        result.setOpenUserId(v1Data.getOpenUserId());
        result.setMobile(v1Data.getMobile());
        result.setRealName(v1Data.getRealName());
        result.setNickName(v1Data.getNickName());
        result.setCompany(v1Data.getCompany());
        result.setIdentityType(v1Data.getIdentityType());
        // V3特有字段初始化为空列表
        result.setUserMallList(new ArrayList<>());
        result.setUserMallGroupList(new ArrayList<>());
        return result;
    }

    /**
     * 转换为V3 OpenUser模型
     */
    private GetMpUserByOpenUserIDModel convertToV3OpenUserModel(MpUserTokenDTO v1Data) {
        GetMpUserByOpenUserIDModel result = new GetMpUserByOpenUserIDModel();
        result.setOpenUserId(v1Data.getOpenUserId());
        result.setMobile(v1Data.getMobile());
        result.setRealName(v1Data.getRealName());
        result.setNickName(v1Data.getNickName());
        result.setCompany(v1Data.getCompany());
        result.setIdentityType(v1Data.getIdentityType());
        // V3特有字段初始化为空列表
        result.setUserMallList(new ArrayList<>());
        result.setUserMallGroupList(new ArrayList<>());
        return result;
    }
}
