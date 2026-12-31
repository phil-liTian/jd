package com.jd.mallcoo.open.api.web.controllers.mp.v2;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.mp.GetMpUserTokenParam;
import com.jd.mallcoo.open.api.web.model.mp.v2.GetMpUserTokenModel;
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
 * 小程序OAuth授权接口V2
 */
@Api(tags = "小程序OAuth授权接口V2")
@RestController("MpOAuthV2Controller")
@RequestMapping("MpUser/OAuth/V2")
public class MpOAuthV2Controller extends BaseController {

    @Autowired
    private MpOAuthService mpOAuthService;

    /**
     * 获取Token和用户信息接口（后端接口）
     *
     * @param param 请求参数
     * @return Token和用户信息
     */
    @ApiOperation("通过Ticket获取Token和用户信息")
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

        // 调用V1服务获取基础用户信息
        var bizResult = mpOAuthService.getUserTokenByTicket(param.getTicket());
        if (bizResult.getBizCode() != 1) {
            return new APIResponse<>(bizResult.getBizCode(), bizResult.getMsg(), null);
        }

        // 转换为V2模型
        GetMpUserTokenModel result = convertToV2Model(bizResult.getData());
        return ResponseBuilder.success(result);
    }

    /**
     * 转换为V2模型
     */
    private GetMpUserTokenModel convertToV2Model(MpUserTokenDTO v1Data) {
        GetMpUserTokenModel result = new GetMpUserTokenModel();
        result.setOpenUserId(v1Data.getOpenUserId());
        result.setUserToken(v1Data.getUserToken());
        result.setMobile(v1Data.getMobile());
        result.setRealName(v1Data.getRealName());
        result.setNickName(v1Data.getNickName());
        result.setCompany(v1Data.getCompany());
        result.setIdentityType(v1Data.getIdentityType());
        // V2特有字段：权限列表（暂不返回，需要额外调用权限服务）
        result.setPermissionList(new ArrayList<>());
        return result;
    }
}
