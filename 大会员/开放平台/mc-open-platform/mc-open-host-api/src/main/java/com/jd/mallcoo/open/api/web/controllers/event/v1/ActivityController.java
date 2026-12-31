package com.jd.mallcoo.open.api.web.controllers.event.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.event.ActivityCategoryModel;
import com.jd.mallcoo.open.api.web.model.event.ActivityDetailModel;
import com.jd.mallcoo.open.api.web.model.event.ActivityModel;
import com.jd.mallcoo.open.api.web.model.event.GetActivityCategoryListParam;
import com.jd.mallcoo.open.api.web.model.event.GetActivityListParam;
import com.jd.mallcoo.open.api.web.model.event.GetActivityParam;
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
 * 活动接口
 */
@Api(tags = "活动接口")
@RestController
@RequestMapping("Event/Activity/V1")
public class ActivityController extends BaseController {

    @Autowired
    private PromotionService promotionService;

    @Value("${web.site-domain:https://m.mallcoo.cn/}")
    private String siteDomain;

    /**
     * 获取活动分类列表 一天100次
     * @param param 参数
     * @return 活动分类列表
     */
    @ApiOperation("获取活动分类列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetCategoryList")
    public APIResponse<List<ActivityCategoryModel>> getCategoryList(@RequestBody @Validated GetActivityCategoryListParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (List<ActivityCategoryModel>) null);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (List<ActivityCategoryModel>) null);
        }

        // 调用服务获取活动分类列表
        return promotionService.getActivityCategoryList(basicInfo.getMallID(), param.getParentID());
    }

    /**
     * 获取活动列表
     * @param param 参数
     * @return 活动列表
     */
    @ApiOperation("获取活动列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetList")
    public APIResponse<List<ActivityModel>> getList(@RequestBody @Validated GetActivityListParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (List<ActivityModel>) null);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (List<ActivityModel>) null);
        }

        // 调用服务获取活动列表
        return promotionService.getActivityList(basicInfo.getMallID(),
            param.getActivityCategoryID(), param.getActivitySubCategoryID(),
            param.getSortField(), param.getPageIndex(), param.getPageSize(), param.getState());
    }

    /**
     * 获取活动详情
     * @param param 参数
     * @return 活动详情
     */
    @ApiOperation("获取活动详情")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetDetail")
    public APIResponse<ActivityDetailModel> getDetail(@RequestBody @Validated GetActivityParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (ActivityDetailModel) null);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (ActivityDetailModel) null);
        }

        // 调用服务获取活动详情
        APIResponse<ActivityDetailModel> result = promotionService.getActivity(param.getActivityID(), basicInfo.getMallID());
        if (result.getCode() == ClientCode.SUCCESS.getCode() && result.getData() != null) {
            String pageUrl = String.format("%sa/home/%d/activity/detail?id=%d",
                siteDomain, basicInfo.getMallID(), param.getActivityID());
            result.getData().setPageUrl(pageUrl);
        }
        return result;
    }
}
