package com.jd.mallcoo.open.api.web.controllers.coupon.v2;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.model.SendByMallCardNoModel;
import com.jd.mallcoo.open.api.web.model.coupon.model.SendByMobileModel;
import com.jd.mallcoo.open.api.web.model.coupon.model.SendByOpenUserIDModel;
import com.jd.mallcoo.open.api.web.model.coupon.param.SendByMallCardNoParam;
import com.jd.mallcoo.open.api.web.model.coupon.param.SendByMobileParam;
import com.jd.mallcoo.open.api.web.model.coupon.param.SendByOpenUserIDParam;
import com.jd.mallcoo.open.api.web.model.coupon.v2.param.SendByMallCardNoParamV2;
import com.jd.mallcoo.open.api.web.model.coupon.v2.param.SendByMobileParamV2;
import com.jd.mallcoo.open.api.web.model.coupon.v2.param.SendByOpenUserIDParamV2;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.coupon.CouponSendService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 券相关接口V2
 */
@Api(tags = "券相关接口V2")
@RestController
@RequestMapping("Coupon/V2")
public class CouponV2Controller extends BaseController {

    @Autowired
    private CouponSendService couponSendService;

    /**
     * 通过用户ID发券接口 单日200
     */
    @ApiOperation("通过用户ID发券接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Send/ByOpenUserID")
    public APIResponse<List<SendByOpenUserIDModel>> sendByOpenUserID(@RequestBody SendByOpenUserIDParamV2 param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }
        // 转换V2参数为V1参数
        SendByOpenUserIDParam v1Param = new SendByOpenUserIDParam();
        v1Param.setUserList(param.getUserList());
        return couponSendService.sendByOpenUserID(v1Param, basicInfo, false).join();
    }

    /**
     * 通过手机号码发券接口 最近3个月没有访问
     */
    @ApiOperation("通过手机号码发券接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Send/ByMobile")
    public APIResponse<List<SendByMobileModel>> sendByMobile(@RequestBody SendByMobileParamV2 param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }
        // 转换V2参数为V1参数
        SendByMobileParam v1Param = new SendByMobileParam();
        v1Param.setUserList(param.getUserList());
        return couponSendService.sendByMobile(v1Param, basicInfo, false).join();
    }

    /**
     * 通过猫酷会员卡号发券 最近3个月没有访问
     */
    @ApiOperation("通过猫酷会员卡号发券")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Send/ByMallCardNo")
    public APIResponse<List<SendByMallCardNoModel>> sendByMallCardNo(@RequestBody SendByMallCardNoParamV2 param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }
        // 转换V2参数为V1参数
        SendByMallCardNoParam v1Param = new SendByMallCardNoParam();
        v1Param.setUserList(param.getUserList());
        return couponSendService.sendByMallCardNo(v1Param, basicInfo, false).join();
    }
}
