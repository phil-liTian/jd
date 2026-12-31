package com.jd.mallcoo.open.api.web.controllers.user.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.param.*;
import com.jd.mallcoo.open.api.web.model.user.model.*;
import com.jd.mallcoo.open.api.web.model.user.v2.param.OpenByMallCardTypeIDParam;
import com.jd.mallcoo.open.api.web.service.user.UserOpenService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

/**
 * 会员卡接口
 *
 * @author converted from C#
 */
@Api(tags = "会员卡接口")
@RestController
@RequestMapping("/User/MallCard/v1")
public class MallCardController extends BaseController {

    @Autowired
    private UserOpenService openUserService;

    /**
     * 会员卡-手机号直接开通会员卡
     *
     * @param param 开卡参数
     * @return 开卡结果
     */
    @ApiOperation("会员卡-手机号直接开通会员卡")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Open/ByMobile")
    public APIResponse<OpenUserModel> openByMobile(@RequestBody @Validated OpenByMobileParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isEmpty(param.getMobile())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        // BasicInfo basicInfo = getBasicInfo();
        // if (basicInfo == null) {
        //     return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        // }

        return openUserService.openByMobile(param);
    }

    /**
     * 会员卡-根据手机号码和会员的类型来开卡
     *
     * @param param 开卡参数
     * @return 开卡结果
     */
    @ApiOperation("会员卡-根据手机号码和会员的类型来开卡")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Open/ByMallCardTypeID")
    public APIResponse<OpenUserModel> openByMallCardTypeID(@RequestBody @Validated OpenByMallCardTypeIDParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isEmpty(param.getMobile())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        // BasicInfo basicInfo = getBasicInfo();
        // if (basicInfo == null) {
        //     return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        // }

        return openUserService.openByMallCardTypeID(param);
    }
}
