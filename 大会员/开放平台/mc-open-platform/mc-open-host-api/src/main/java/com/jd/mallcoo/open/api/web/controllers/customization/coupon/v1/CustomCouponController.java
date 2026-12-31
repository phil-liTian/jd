package com.jd.mallcoo.open.api.web.controllers.customization.coupon.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.customization.coupon.CheckAndUseByVCodeModel;
import com.jd.mallcoo.open.api.web.model.customization.coupon.CheckAndUseByVCodeParam;
import com.jd.mallcoo.open.api.web.model.customization.coupon.GetByVCodeParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.customization.CustomCouponService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 定制券接口
 */
@Api(tags = "定制券接口")
@RestController
@RequestMapping("Customization/Coupon/CustomCoupon/V1")
public class CustomCouponController extends BaseController {

    @Autowired
    private CustomCouponService customCouponService;

    /**
     * 券核销接口
     * 最近三个月没有访问
     *
     * @param param 核销参数
     * @return 核销结果
     */
    @ApiOperation("券核销接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/CheckAndUse/ByVCode")
    public APIResponse<CheckAndUseByVCodeModel> checkAndUseByVCode(@RequestBody CheckAndUseByVCodeParam param) {

        // 参数验证
        if (param == null || param.getVCode() == null || param.getVCode().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        if (param.getMcShopID() == null) {
            param.setMcShopID(0L);
        }

        return customCouponService.checkAndUseByVCode(basicInfo.getMallID(), param);
    }

    /**
     * 通过券码核销停车券
     *
     * @param param 券码参数
     * @return 核销结果
     */
    @ApiOperation("通过券码核销停车券")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ParkingTicket/Use/ByVCode")
    public APIResponse<Void> parkingTicketUseByVCode(@RequestBody GetByVCodeParam param) {

        // 参数及基础数据验证
        if (param == null || param.getVCode() == null || param.getVCode().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return customCouponService.parkingTicketUseByVCode(basicInfo.getMallID(), param);
    }
}
