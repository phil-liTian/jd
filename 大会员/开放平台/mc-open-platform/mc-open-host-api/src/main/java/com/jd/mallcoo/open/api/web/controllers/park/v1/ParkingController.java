package com.jd.mallcoo.open.api.web.controllers.park.v1;

import com.jd.mallcoo.open.api.web.client.park.ParkApiClient;
import com.jd.mallcoo.open.api.web.client.park.response.OrderQueryModel;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.park.model.*;
import com.jd.mallcoo.open.api.web.model.park.param.*;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.park.ParkService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.util.List;

/**
 * 停车场接口 V1
 */
@Api(tags = "停车场接口 V1")
@RestController
@RequestMapping("/Parking/V1")
public class ParkingController extends BaseController {

    @Autowired
    private ParkService parkService;

    /**
     * 车辆入场
     *
     * @param param 入场信息参数
     * @return 响应结果
     */
    @ApiOperation("车辆入场")
    @PostMapping("/EnterInfoNotify")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<Void> enterInfoNotify(@RequestBody EnterInfoParam param) {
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

        // 验证时间格式
        if (StringUtils.isBlank(param.getInTime()) || !isValidDateTime(param.getInTime())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:入场时间");
        }

        // 调用parkService.enterInfoNotify
        return parkService.enterInfoNotify(basicInfo.getMallID(), param.getParkCode(),
                param.getPlateNo(), param.getInTime(), param.getTradeID(), param.getInAttr1(), param.getBrand());
    }

    /**
     * 找车
     *
     * @param param 找车参数
     * @return 车辆位置列表
     */
    @ApiOperation("找车")
    @PostMapping("/GetCarLocation")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<List<ParkService.CarLocation>> getCarLocation(@RequestBody GetCarLocationParam param) {
        BasicInfo basicInfo = getBasicInfo();

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isBlank(param.getPlateNo())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:车牌号");
        }

        if (param.getPlateNo().length() < 4) {
            return ResponseBuilder.create(ClientCode.CAR_LOCATION_IS_NULL_BY_PLATE_NO);
        }

        Long mallID = param.getMallID() != null && param.getMallID() > 0 ? param.getMallID() : basicInfo.getMallID();

        try {
            String decodedPlateNo = URLDecoder.decode(param.getPlateNo(), StandardCharsets.UTF_8.name());
            return parkService.getCarLocation(mallID, decodedPlateNo);
        } catch (UnsupportedEncodingException e) {
            logger.error("URL decode error", e);
            return ResponseBuilder.create(ClientCode.ERROR, "URL解码失败");
        }
    }

    /**
     * 缴费查询
     *
     * @param param 缴费查询参数
     * @return 停车费信息
     */
    @ApiOperation("缴费查询")
    @PostMapping("/GetParkFee")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<ParkService.ParkFee> getParkFee(@RequestBody GetParkFeeParam param) {
        BasicInfo basicInfo = getBasicInfo();

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isBlank(param.getPlateNo()) && StringUtils.isBlank(param.getBarcode())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:车牌号和小票号必须选传一个");
        }

        Long mallID = param.getMallID() != null && param.getMallID() > 0 ? param.getMallID() : basicInfo.getMallID();

        try {
            String decodedPlateNo = StringUtils.isNotBlank(param.getPlateNo()) ?
                    URLDecoder.decode(param.getPlateNo(), StandardCharsets.UTF_8.name()) : null;

            APIResponse<ParkService.ParkFee> result = parkService.getParkFee(mallID, decodedPlateNo, param.getBarcode());

            // 设置返回URL（如果需要）
            // if (result.getData() != null) {
            //     String url = String.format("%sa/park/%d/ParkFee/FeeDetails?pid=%d&plate=%s",
            //             webConfig.getSiteDomainWebSite(), basicInfo.getMallID(), result.getData().getParkID(),
            //             URLEncoder.encode(result.getData().getPlateNo(), StandardCharsets.UTF_8.name()));
            //     result.getData().setUrl(url);
            // }
            return result;
        } catch (UnsupportedEncodingException e) {
            logger.error("URL encode/decode error", e);
            return ResponseBuilder.create(ClientCode.ERROR, "URL编解码失败");
        }
    }

    /**
     * 缴费代扣
     *
     * @param param 缴费代扣参数
     * @return 支付订单信息
     */
    @ApiOperation("缴费代扣")
    @PostMapping("/PayOrder")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<ParkService.PayOrder> payOrder(@RequestBody PayOrderParam param) {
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

        return parkService.payOrder(basicInfo.getMallID(), param.getParkCode(), param.getPlateNo(),
                param.getOutOrderNo(), parkingMinutes, parkingTotalFee, parkingFee, paidAmount, param.getCarType());
    }

    /**
     * 车辆出场
     *
     * @param param 出场信息参数
     * @return 响应结果
     */
    @ApiOperation("车辆出场")
    @PostMapping("/ExitInfoNotify")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<Void> exitInfoNotify(@RequestBody ExitInfoParam param) {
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

        if (StringUtils.isBlank(param.getOutTime()) || !isValidDateTime(param.getOutTime())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:出场时间");
        }

        return parkService.exitInfoNotify(basicInfo.getMallID(), param.getParkCode(),
                param.getPlateNo(), param.getOutTime(), param.getTradeID(), param.getOutAttr1(), param.getBrand());
    }

    /**
     * 通过车牌获取会员信息
     *
     * @param param 会员信息参数
     * @return 会员信息
     */
    @ApiOperation("通过车牌获取会员信息")
    @PostMapping("/GetMemberInfo")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<ParkService.MemberInfo> getMemberInfo(@RequestBody MemberInfoParam param) {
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

        return parkService.getMemberInfo(basicInfo.getMallID(), param.getParkCode(), param.getPlateNo());
    }

    /**
     * 通过车牌获取会员卡号
     *
     * @param param 会员信息参数
     * @return 会员卡号
     */
    @ApiOperation("通过车牌获取会员卡号")
    @PostMapping("/GetMemberCardNo")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<ParkService.MemberCardNo> getMemberCardNo(@RequestBody MemberInfoParam param) {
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

        return parkService.getMemberCardNo(basicInfo.getMallID(), param.getParkCode(), param.getPlateNo());
    }

    /**
     * 获取会员权益
     *
     * @param param 会员权益参数
     * @return 会员权益信息
     */
    @ApiOperation("获取会员权益")
    @PostMapping("/GetMemberRight")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<ParkService.MemberRight> getMemberRight(@RequestBody MemberRightsParam param) {
        BasicInfo basicInfo = getBasicInfo();

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isBlank(param.getCardNo()) && StringUtils.isBlank(param.getMobile())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:会员卡号和手机号必须二选一");
        }

        return parkService.getMemberRight(basicInfo.getMallID(), param.getCardNo(), param.getMobile());
    }

    /**
     * 核销会员权益
     *
     * @param param 核销会员权益参数
     * @return 响应结果
     */
    @ApiOperation("核销会员权益")
    @PostMapping("/UseMemberRight")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<Void> useMemberRight(@RequestBody UseMemberRightParam param) {
        BasicInfo basicInfo = getBasicInfo();

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isBlank(param.getRightID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:权益ID");
        }

        if (StringUtils.isBlank(param.getCardNo()) && StringUtils.isBlank(param.getMobile())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:会员卡号和手机号必须二选一");
        }

        return parkService.useMemberRight(basicInfo.getMallID(), param.getCardNo(), param.getMobile(), param.getRightID());
    }

    /**
     * 检查用户绑定的车牌
     *
     * @param param 检查用户绑定车辆参数
     * @return 检查结果
     */
    @ApiOperation("检查用户绑定的车牌")
    @PostMapping("/CheckUserBindCar")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<CheckUserBindCarModel> checkUserBindCar(@RequestBody CheckUserBindCarParam param) {
        if (param == null || StringUtils.isBlank(param.getMobile()) || StringUtils.isBlank(param.getPlateNo())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        try {
            param.setPlateNo(URLDecoder.decode(param.getPlateNo(), StandardCharsets.UTF_8.name()));
        } catch (UnsupportedEncodingException e) {
            logger.error("URL decode error", e);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 暂返回成功，需要实现checkUserBindCar方法
        return ResponseBuilder.success(null);
    }

    /**
     * 获取用户绑定的车牌列表
     *
     * @param param 获取用户绑定车辆列表参数
     * @return 车牌号列表
     */
    @ApiOperation("获取用户绑定的车牌列表")
    @PostMapping("/GetUserBindCarList")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<List<String>> getUserBindCarList(@RequestBody GetUserBindCarListParam param) {
        if (param == null || (StringUtils.isBlank(param.getMobile()) && StringUtils.isBlank(param.getMallCardNo()))) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return parkService.getUserBindCarList(basicInfo.getMallID(), param.getMobile(), param.getMallCardNo());
    }

    /**
     * 猫酷方停车场订单详情查询
     *
     * @param param 订单查询参数
     * @return 订单详情
     */
    @ApiOperation("猫酷方停车场订单详情查询")
    @PostMapping("/OrderQuery")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<OrderQueryModel> orderQuery(@RequestBody OrderQueryParam param) {
        if (param == null || StringUtils.isBlank(param.getOrderTradeNo())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return parkService.orderQuery(basicInfo.getMallID(), param.getOrderTradeNo());
    }

    /**
     * 验证日期时间格式
     *
     * @param dateTime 日期时间字符串
     * @return 是否有效
     */
    private boolean isValidDateTime(String dateTime) {
        try {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            LocalDateTime.parse(dateTime, formatter);
            return true;
        } catch (DateTimeParseException e) {
            return false;
        }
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
