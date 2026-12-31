package com.jd.mallcoo.open.api.web.controllers.park.v2;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.park.param.PayOrderParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.park.ParkService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 停车场接口 V2
 */
@Api(tags = "停车场接口 V2")
@RestController
@RequestMapping("/Parking/V2")
public class ParkingV2Controller extends BaseController {

    @Autowired
    private ParkService parkService;

    /**
     * 缴费代扣2.0
     * 一天8万次
     *
     * @param param 缴费代扣参数
     * @return 支付停车费信息
     */
    @ApiOperation("缴费代扣2.0")
    @PostMapping("/PayOrder")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<ParkService.PayParkFee> payOrder(@RequestBody PayOrderParam param) {
        BasicInfo basicInfo = getBasicInfo();

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isBlank(param.getParkCode())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:车场编号");
        }

        if (StringUtils.isBlank(param.getPlateNo())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:车牌号");
        }

        if (StringUtils.isBlank(param.getOutOrderNo())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:订单编号");
        }

        Integer parkingMinutes = parseInteger(param.getParkingMinutes());
        if (parkingMinutes == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:停车时长");
        }

        Integer parkingTotalFee = parseInteger(param.getParkingTotalFee());
        if (parkingTotalFee == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:停车总费用");
        }

        Integer parkingFee = parseInteger(param.getParkingFee());
        if (parkingFee == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:本次应付费用");
        }

        Integer paidAmount = parseInteger(param.getPaidAmount());
        if (paidAmount == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:已经支付费用");
        }

        return parkService.payParkFee(basicInfo.getMallID(), param.getParkCode(), param.getPlateNo(),
                param.getOutOrderNo(), parkingMinutes, parkingTotalFee, parkingFee, paidAmount, param.getCarType());
    }

    /**
     * 解析整数
     *
     * @param value 字符串值
     * @return 整数值，解析失败返回null
     */
    private Integer parseInteger(String value) {
        if (StringUtils.isBlank(value)) {
            return null;
        }
        try {
            return Integer.parseInt(value);
        } catch (NumberFormatException e) {
            return null;
        }
    }
}
