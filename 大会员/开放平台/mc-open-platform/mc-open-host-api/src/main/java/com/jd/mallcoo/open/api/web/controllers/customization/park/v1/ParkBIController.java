package com.jd.mallcoo.open.api.web.controllers.customization.park.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.customization.park.*;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.customization.ParkBIService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 吾悦车场BI接口
 */
@Api(tags = "吾悦车场BI接口")
@RestController
@RequestMapping("Customization/Park/V1")
public class ParkBIController extends BaseController {

    @Autowired
    private ParkBIService parkBIService;

    /**
     * 推送车场空车位、当日车流量
     * 单日16万次
     *
     * @param param 车场流量参数
     * @return 处理结果
     */
    @ApiOperation("推送车场空车位、当日车流量")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Traffic")
    public APIResponse<Void> traffic(@RequestBody TrafficParam param) {

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getParkCode() == null || param.getParkCode().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:车场编号为空");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return parkBIService.traffic(basicInfo.getMallID(), param);
    }

    /**
     * 历史车辆进出场明细
     * 一天2万次
     *
     * @param param 进出场参数
     * @return 处理结果
     */
    @ApiOperation("历史车辆进出场明细")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/EntryAndExit")
    public APIResponse<Void> entryAndExit(@RequestBody EntryAndExitParam param) {

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getParkCode() == null || param.getParkCode().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:车场编号为空");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return parkBIService.entryAndExit(basicInfo.getMallID(), param);
    }

    /**
     * 识别车牌修改
     * 一天1万次
     *
     * @param param 车牌修正参数
     * @return 处理结果
     */
    @ApiOperation("识别车牌修改")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/CarNoCorrect")
    public APIResponse<Void> carNoCorrect(@RequestBody CarNoCorrectParam param) {

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getParkCode() == null || param.getParkCode().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:车场编号为空");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return parkBIService.carNoCorrect(basicInfo.getMallID(), param);
    }

    /**
     * 车辆异常放行记录
     * 一天1000次
     *
     * @param param 异常放行参数
     * @return 处理结果
     */
    @ApiOperation("车辆异常放行记录")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/AbnormalRelease")
    public APIResponse<Void> abnormalRelease(@RequestBody AbnormalReleaseParam param) {

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getParkCode() == null || param.getParkCode().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:车场编号为空");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return parkBIService.abnormalRelease(basicInfo.getMallID(), param);
    }

    /**
     * 获取车位信息
     * 一天2万次
     *
     * @return 车位信息
     */
    @ApiOperation("获取车位信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetTraffic")
    public APIResponse<TrafficModel> getTraffic() {

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return parkBIService.getTraffic(basicInfo.getMallID());
    }
}
