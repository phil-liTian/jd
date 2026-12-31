package com.jd.mallcoo.open.api.web.controllers.sales;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.sales.SalesDataModel;
import com.jd.mallcoo.open.api.web.service.sales.SalesService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.Data;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.List;

/**
 * 销售数据
 */
@Slf4j
@RestController
@RequestMapping("/Sales/V1")
@Api(tags = "销售数据接口")
public class SalesController extends BaseController {

    @Autowired
    @JsonProperty("SalesService")
    private SalesService salesService;

    /**
     * 按时间获取销售数据
     * @param param 参数（包含StartTime和EndTime）
     * @return 销售数据列表
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetSalesData/ByTime")
    @ApiOperation(value = "按时间获取销售数据", notes = "按时间获取销售数据，只能查同一天内的数据")
    public APIResponse<List<SalesDataModel>> getSalesDataByTime(@RequestBody GetSalesDataParam param) {
        if (param == null || param.getStartTime() == null || param.getEndTime() == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 验证只能查同一天内的数据
        SimpleDateFormat dateFormat = new SimpleDateFormat("yyyyMMdd");
        String startDate = dateFormat.format(param.getStartTime());
        String endDate = dateFormat.format(param.getEndTime());
        if (!startDate.equals(endDate)) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "仅能查同一天内的数据");
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        long mallID = basicInfo.getMallID();
        return salesService.getSalesDataByTime(mallID, param.getStartTime(), param.getEndTime());
    }

    /**
     * 获取销售数据参数
     */
    @Data
    public static class GetSalesDataParam {
        /** 查询开始时间 */
        @JsonProperty("StartTime")
        private Date startTime;
        /** 查询结束时间 */
        @JsonProperty("EndTime")
        private Date endTime;
    }
}
