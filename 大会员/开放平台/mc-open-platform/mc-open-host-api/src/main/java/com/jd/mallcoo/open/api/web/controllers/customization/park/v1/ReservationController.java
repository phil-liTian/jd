package com.jd.mallcoo.open.api.web.controllers.customization.park.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.customization.park.EnterExitNotifyParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.customization.ParkingReservationService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 车场预约接口
 */
@Api(tags = "车场预约接口")
@RestController
@RequestMapping("Customization/Park/Reservation/V1")
public class ReservationController extends BaseController {

    @Autowired
    private ParkingReservationService parkingReservationService;

    /**
     * 车辆进出通知
     * 一天1000次
     *
     * @param param 进出通知参数
     * @return 处理结果
     */
    @ApiOperation("车辆进出通知")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/EnterExitNotify")
    public APIResponse<Void> enterExitNotify(@RequestBody EnterExitNotifyParam param) {

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getParkAreaCode() == null || param.getParkAreaCode().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:预约区域编号为空");
        }

        if (param.getPlateNo() == null || param.getPlateNo().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:车牌号为空");
        }

        if (param.getTime() == null || param.getTime().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:时间为空");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return parkingReservationService.enterExitNotify(basicInfo.getMallID(), param);
    }
}
