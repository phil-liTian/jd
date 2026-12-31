package com.jd.mallcoo.open.api.web.controllers.customization.bi.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.customization.bi.FXBIRequestParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.customization.CustomService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 复星BI接口
 */
@Api(tags = "复星BI接口")
@RestController
@RequestMapping("Customization/BI/V1/FX")
public class FXBIController extends BaseController {

    @Autowired
    private CustomService customService;

    /**
     * 本年度各项目关键指标
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @ApiOperation("本年度各项目关键指标")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/AnnualMallKeyIndicator")
    public APIResponse<Object> annualMallKeyIndicator(@RequestBody @Validated FXBIRequestParam request) {
        return fxBIAPI(request, "AnnualMallKeyIndicator");
    }

    /**
     * 会员关键指标
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @ApiOperation("会员关键指标")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/MallcardKeyIndicator")
    public APIResponse<Object> mallcardKeyIndicator(@RequestBody @Validated FXBIRequestParam request) {
        return fxBIAPI(request, "MallcardKeyIndicator");
    }

    /**
     * 微信粉丝日关注/取关人数
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @ApiOperation("微信粉丝日关注/取关人数")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/WXFansStatisticsDay")
    public APIResponse<Object> wxFansStatisticsDay(@RequestBody @Validated FXBIRequestParam request) {
        return fxBIAPI(request, "WXFansStatisticsDay");
    }

    /**
     * 各项目微信粉丝关注/取关人数
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @ApiOperation("各项目微信粉丝关注/取关人数")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/WXFansMallStatisticsDay")
    public APIResponse<Object> wxFansMallStatisticsDay(@RequestBody @Validated FXBIRequestParam request) {
        return fxBIAPI(request, "WXFansMallStatisticsDay");
    }

    /**
     * 会员新增渠道来源
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @ApiOperation("会员新增渠道来源")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/MallcardDataSource")
    public APIResponse<Object> mallcardDataSource(@RequestBody @Validated FXBIRequestParam request) {
        return fxBIAPI(request, "MallcardDataSource");
    }

    /**
     * 会员新增(各项目)
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @ApiOperation("会员新增(各项目)")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/MallcardMallNew")
    public APIResponse<Object> mallcardMallNew(@RequestBody @Validated FXBIRequestParam request) {
        return fxBIAPI(request, "MallcardMallNew");
    }

    /**
     * 会员活跃(各项目)
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @ApiOperation("会员活跃(各项目)")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/MallcardMallActive")
    public APIResponse<Object> mallcardMallActive(@RequestBody @Validated FXBIRequestParam request) {
        return fxBIAPI(request, "MallcardMallActive");
    }

    /**
     * 会员新增(总量)
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @ApiOperation("会员新增(总量)")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/MallcardNew")
    public APIResponse<Object> mallcardNew(@RequestBody @Validated FXBIRequestParam request) {
        return fxBIAPI(request, "MallcardNew");
    }

    /**
     * 会员活跃(总量)
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @ApiOperation("会员活跃(总量)")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/MallcardActive")
    public APIResponse<Object> mallcardActive(@RequestBody @Validated FXBIRequestParam request) {
        return fxBIAPI(request, "MallcardActive");
    }

    /**
     * 复星BI接口通用方法
     *
     * @param request 请求参数
     * @param action  操作名称
     * @return 响应结果
     */
    private APIResponse<Object> fxBIAPI(FXBIRequestParam request, String action) {
        try {
            if (request == null) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (Object) null);
            }

            if (StringUtils.isBlank(request.getStartDate())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (Object) null);
            }

            if (StringUtils.isBlank(request.getEndDate())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (Object) null);
            }

            if (StringUtils.isBlank(request.getDateType())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (Object) null);
            }

            return customService.fxBIAPI(request, action);

        } catch (Exception ex) {
            logger.error("复星BI接口调用异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, (Object) null, "接口异常:" + ex.getMessage());
        }
    }
}
