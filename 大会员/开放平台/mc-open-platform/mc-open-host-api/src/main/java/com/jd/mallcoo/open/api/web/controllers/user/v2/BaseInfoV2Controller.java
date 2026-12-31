package com.jd.mallcoo.open.api.web.controllers.user.v2;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.v2.model.GetUserByTokenModel;
import com.jd.mallcoo.open.api.web.model.user.v2.param.GetUserByTokenParam;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.concurrent.CompletableFuture;

/**
 * 基础用户信息接口 V2
 *
 * @author converted from C#
 */
@Api(tags = "基础用户信息接口V2")
@RestController
@RequestMapping("/User/BaseInfo/V2")
public class BaseInfoV2Controller extends BaseController {

    /**
     * 获取用户信息接口[通过token]
     *
     * @param param 查询参数
     * @return 用户信息
     */
    @ApiOperation("获取用户信息接口[通过token]")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByToken")
    public CompletableFuture<APIResponse<GetUserByTokenModel>> getUserByToken(@RequestBody @Validated GetUserByTokenParam param) {
        return CompletableFuture.supplyAsync(() -> {
            if (StringUtils.isEmpty(param.getUserToken())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            // TODO: 实现获取基础信息的逻辑
            // var basicInfo = GetBasicInfo();
            // if (basicInfo == null) {
            //     return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
            // }

            // TODO: 检查UserToken的正确性
            // var checkResult = await authService.CheckToken(param.getUserToken());
            // if (checkResult.getCode() != ClientCode.SUCCESS.getCode()) {
            //     return ResponseBuilder.create(checkResult.getCode(), checkResult.getMessage(), GetUserByTokenModel.class);
            // }

            // TODO: 查询用户是否存在
            // var ou = await oauthService.GetOpenUser(checkResult.getData().getUserID(), basicInfo.getProjectID(), basicInfo.getDevID());
            // if (ou == null) {
            //     return ResponseBuilder.create(ClientCode.USER_IS_NULL);
            // }

            // TODO: 获取用户信息
            // var resUser = await ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(...);

            logger.warn("GetUserByToken method needs to be implemented with actual service calls");

            return ResponseBuilder.create(ClientCode.SUCCESS, new GetUserByTokenModel());
        });
    }
}
