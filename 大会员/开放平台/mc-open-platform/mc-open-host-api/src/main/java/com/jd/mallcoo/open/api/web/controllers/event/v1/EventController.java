package com.jd.mallcoo.open.api.web.controllers.event.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.event.EventDetailModel;
import com.jd.mallcoo.open.api.web.model.event.EventModel;
import com.jd.mallcoo.open.api.web.model.event.GetEventListParam;
import com.jd.mallcoo.open.api.web.model.event.GetEventParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.event.PromotionService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;
import java.util.List;

/**
 * 活动优惠接口
 */
@Api(tags = "活动优惠接口")
@RestController
@RequestMapping("Event/V1")
public class EventController extends BaseController {

    @Autowired
    private PromotionService promotionService;

    /**
     * 获取活动优惠列表
     * @param param 参数
     * @return 活动优惠列表
     */
    @ApiOperation("获取活动优惠列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetList")
    public APIResponse<List<EventModel>> getList(@RequestBody @Validated GetEventListParam param) {
        APIResponse<List<EventModel>> result = new APIResponse<>();
        result.setData(new ArrayList<>());

        if (param == null) {
            result.setCode(ClientCode.PARAMS_ERROR.getCode());
            result.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            return result;
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        // 调用服务获取活动优惠列表
        result = promotionService.getEventList(basicInfo.getMallID(), 1, param.getPageIndex(), param.getPageSize());
        if (result.getCode() != ClientCode.SUCCESS.getCode()) {
            result.setCode(ClientCode.FAIL.getCode());
            result.setMessage(ClientCode.FAIL.getDescription());
            return result;
        }

        return result;
    }

    /**
     * 获取活动优惠详情
     * @param param 参数
     * @return 活动优惠详情
     */
    @ApiOperation("获取活动优惠详情")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetDetail")
    public APIResponse<EventDetailModel> getDetail(@RequestBody @Validated GetEventParam param) {
        APIResponse<EventDetailModel> result = new APIResponse<>();

        if (param == null) {
            result.setCode(ClientCode.PARAMS_ERROR.getCode());
            result.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            return result;
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        // 调用服务获取活动优惠详情
        result = promotionService.getEvent(param.getId(), basicInfo.getMallID());
        if (result.getCode() != ClientCode.SUCCESS.getCode()) {
            result.setCode(ClientCode.FAIL.getCode());
            result.setMessage(ClientCode.FAIL.getDescription());
            return result;
        }

        return result;
    }
}
