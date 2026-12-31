package com.jd.mallcoo.open.api.web.controllers.coupon;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.model.*;
import com.jd.mallcoo.open.api.web.model.coupon.param.*;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.coupon.CouponQueryService;
import com.jd.mallcoo.open.api.web.service.coupon.CouponSendService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 券相关接口
 */
@Api(tags = "券相关接口")
@RestController
@RequestMapping("Coupon/V1")
public class CouponController extends BaseController {

    @Autowired
    private CouponSendService couponSendService;

    @Autowired
    private CouponQueryService couponQueryService;

    /**
     * 通过用户ID发券接口 单日800
     */
    @ApiOperation("通过用户ID发券接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Send/ByOpenUserID")
    public APIResponse<List<SendByOpenUserIDModel>> sendByOpenUserID(@RequestBody SendByOpenUserIDParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }
        return couponSendService.sendByOpenUserID(param, basicInfo, true).join();
    }

    /**
     * 通过手机号码发券接口
     */
    @ApiOperation("通过手机号码发券接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Send/ByMobile")
    public APIResponse<List<SendByMobileModel>> sendByMobile(@RequestBody SendByMobileParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }
        return couponSendService.sendByMobile(param, basicInfo, true).join();
    }

    /**
     * 通过猫酷会员卡号发券
     */
    @ApiOperation("通过猫酷会员卡号发券")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Send/ByMallCardNo")
    public APIResponse<List<SendByMallCardNoModel>> sendByMallCardNo(@RequestBody SendByMallCardNoParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }
        return couponSendService.sendByMallCardNo(param, basicInfo, true).join();
    }

    /**
     * 通过手机号码查询可以使用的券接口
     */
    @ApiOperation("通过手机号码查询可以使用的券接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetCanUse/ByMobile")
    public APIResponse<GetCanUseByMobileModel> getCanUseByMobile(@RequestBody GetCanUseByMobileParam param) {
        if (!StringUtils.hasText(param.getMobile())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return couponQueryService.getCanUseByMobile(param, basicInfo).join();
    }

    /**
     * 通过猫酷会员卡号查询可以使用的券接口
     */
    @ApiOperation("通过猫酷会员卡号查询可以使用的券接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetCanUse/ByMallCardNo")
    public APIResponse<GetCanUseByMallCardNoModel> getCanUseByMallCardNo(@RequestBody GetCanUseByMallCardNoParam param) {
        if (!StringUtils.hasText(param.getMallCardNo())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return couponQueryService.getCanUseByMallCardNo(param, basicInfo).join();
    }

    /**
     * 通过crm会员ID查询用户所有券列表(分页)
     */
    @ApiOperation("通过crm会员ID查询用户所有券列表(分页)")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetPage/ByMemberID")
    public APIResponse<GetPageByMemberIDModel> getPageByMemberID(@RequestBody GetPageByMemberIDParam param) {
        // 参数及基础数据验证
        if (param == null || !StringUtils.hasText(param.getMemberID())
                || param.getCouponType() < 0 || param.getUseState() < 0
                || param.getPageSize() <= 0 || param.getMinID() < 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return couponQueryService.getPageByMemberID(param, basicInfo).join();
    }

    /**
     * 通过OpenUserID查询用户所有券列表(分页)
     */
    @ApiOperation("通过OpenUserID查询用户所有券列表(分页)")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetPage/ByOpenUID")
    public APIResponse<GetPageByOpenUIDModel> getPageByOpenUID(@RequestBody GetPageByOpenUIDParam param) {
        // 参数及基础数据验证
        if (param == null || !StringUtils.hasText(param.getOpenUserID())
                || param.getCouponType() < 0 || param.getUseState() < 0
                || param.getPageSize() <= 0 || param.getMinID() < 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return couponQueryService.getPageByOpenUID(param, basicInfo).join();
    }

    /**
     * 通过券码获取该券的详细信息【券核销检查】
     */
    @ApiOperation("通过券码获取该券的详细信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByVCode")
    public APIResponse<GetByVCodeModel> getByVCode(@RequestBody GetByVCodeParam param) {
        // 参数及基础数据验证
        if (param == null || !StringUtils.hasText(param.getVCode())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return couponQueryService.getByVCode(param, basicInfo).join();
    }
}
