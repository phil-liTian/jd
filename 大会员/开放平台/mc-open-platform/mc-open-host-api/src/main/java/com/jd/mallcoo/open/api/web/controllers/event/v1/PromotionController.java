package com.jd.mallcoo.open.api.web.controllers.event.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.event.PromotionCategoryModel;
import com.jd.mallcoo.open.api.web.model.event.PromotionDetailModel;
import com.jd.mallcoo.open.api.web.model.event.PromotionModel;
import com.jd.mallcoo.open.api.web.model.event.GetPromotionCategoryListParam;
import com.jd.mallcoo.open.api.web.model.event.GetPromotionListParam;
import com.jd.mallcoo.open.api.web.model.event.GetPromotionParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.event.PromotionService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 优惠接口
 */
@Api(tags = "优惠接口")
@RestController
@RequestMapping("Event/Promotion/V1")
public class PromotionController extends BaseController {

    @Autowired
    private PromotionService promotionService;

    @Value("${web.site-domain:https://m.mallcoo.cn/}")
    private String siteDomain;

    /**
     * 获取优惠分类列表 一天600次
     * @param param 参数
     * @return 优惠分类列表
     */
    @ApiOperation("获取优惠分类列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetCategoryList")
    public APIResponse<List<PromotionCategoryModel>> getCategoryList(@RequestBody @Validated GetPromotionCategoryListParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (List<PromotionCategoryModel>) null);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (List<PromotionCategoryModel>) null);
        }

        // 调用服务获取优惠分类列表
        return promotionService.getPromotionCategoryList(basicInfo.getMallID(), param.getParentID());
    }

    /**
     * 获取优惠列表
     * @param param 参数
     * @return 优惠列表
     */
    @ApiOperation("获取优惠列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetList")
    public APIResponse<List<PromotionModel>> getList(@RequestBody @Validated GetPromotionListParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (List<PromotionModel>) null);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (List<PromotionModel>) null);
        }

        // 调用服务获取优惠列表
        return promotionService.getPromotionList(basicInfo.getMallID(),
            param.getPromotionCategoryID(), param.getPromotionSubCategoryID(),
            param.getSortField(), param.getPageIndex(), param.getPageSize(), param.getState());
    }

    /**
     * 获取优惠详情
     * @param param 参数
     * @return 优惠详情
     */
    @ApiOperation("获取优惠详情")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetDetail")
    public APIResponse<PromotionDetailModel> getDetail(@RequestBody @Validated GetPromotionParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (PromotionDetailModel) null);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (PromotionDetailModel) null);
        }

        // 调用服务获取优惠详情
        APIResponse<PromotionDetailModel> result = promotionService.getPromotion(param.getPromotionID(), basicInfo.getMallID());
        if (result.getCode() == ClientCode.SUCCESS.getCode() && result.getData() != null) {
            String pageUrl = String.format("%sa/home/%d/promotion/detail?id=%d",
                siteDomain, basicInfo.getMallID(), param.getPromotionID());
            result.getData().setPageUrl(pageUrl);
        }
        return result;
    }
}
