package com.jd.mallcoo.open.api.web.controllers.customization.user.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.customization.user.GetUserByOpenUserIDModel;
import com.jd.mallcoo.open.api.web.model.customization.user.GetUserByOpenUserIDParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.customization.PingAnFuService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 平安付用户信息接口
 */
@Api(tags = "平安付用户信息接口")
@RestController
@RequestMapping("Customization/User/pinganfu/V1")
public class PingAnFuController extends BaseController {

    @Autowired
    private PingAnFuService pingAnFuService;

    /**
     * 通过用户ID获取用户信息
     *
     * @param param 请求参数
     * @return 用户信息
     */
    @ApiOperation("通过用户ID获取用户信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByOpenUserID")
    public APIResponse<GetUserByOpenUserIDModel> getUserByOpenUserID(@RequestBody GetUserByOpenUserIDParam param) {

        if (param == null || param.getOpenUserID() == null || param.getOpenUserID().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return pingAnFuService.getUserByOpenUserID(basicInfo.getMallID(), param.getOpenUserID());
    }
}
