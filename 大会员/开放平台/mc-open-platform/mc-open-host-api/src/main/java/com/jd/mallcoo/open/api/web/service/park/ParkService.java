package com.jd.mallcoo.open.api.web.service.park;

import com.jd.mallcoo.open.api.web.client.park.ParkClient;
import com.jd.mallcoo.open.api.web.client.park.request.*;
import com.jd.mallcoo.open.api.web.client.park.response.*;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 车场服务
 * 转换自 C# ParkService
 */
@Slf4j
@Service
public class ParkService {

    @Autowired
    private ParkClient parkClient;

    /**
     * 车辆入场通知
     * 一天200万次
     */
    public APIResponse<Void> enterInfoNotify(Long mallID, String parkCode, String plateNo,
            String inTime, String tradeID, String inAttr1, String brand) {
        try {
            EnterOrExitRequest request = new EnterOrExitRequest();
            request.setMallID(mallID);
            request.setParkCode(parkCode);
            request.setPlateNo(decodeUrl(plateNo));
            request.setInTime(inTime);
            request.setTradeID(tradeID);
            request.setInAttr1(decodeUrl(inAttr1));
            request.setBrand(decodeUrl(brand));

            parkClient.enterInfoNotify(request);

            return ResponseBuilder.success();
        } catch (Exception ex) {
            log.error("车辆入场通知异常: mallID={}, plateNo={}", mallID, plateNo, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 车辆出场通知
     * 一天300万次
     */
    public APIResponse<Void> exitInfoNotify(Long mallID, String parkCode, String plateNo,
            String outTime, String tradeID, String outAttr1, String brand) {
        try {
            EnterOrExitRequest request = new EnterOrExitRequest();
            request.setMallID(mallID);
            request.setParkCode(parkCode);
            request.setPlateNo(decodeUrl(plateNo));
            request.setOutTime(outTime);
            request.setTradeID(tradeID);
            request.setOutAttr1(decodeUrl(outAttr1));
            request.setBrand(decodeUrl(brand));

            parkClient.exitInfoNotify(request);

            return ResponseBuilder.success();
        } catch (Exception ex) {
            log.error("车辆出场通知异常: mallID={}, plateNo={}", mallID, plateNo, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 寻车
     * 一天200次
     */
    public APIResponse<List<CarLocation>> getCarLocation(Long mallID, String plateNo) {
        try {
            CarLocationRequest request = new CarLocationRequest();
            request.setMallID(mallID);
            request.setPlateNo(plateNo);
            request.setPageIndex(1);
            request.setPageSize(20);

            List<CarLocationModel> response = parkClient.getCarLocation(request);

            if (response == null || response.isEmpty()) {
                return ResponseBuilder.create(ClientCode.CAR_LOCATION_IS_NULL_BY_PLATE_NO);
            }

            List<CarLocation> result = response.stream()
                    .map(this::convertToCarLocation)
                    .collect(Collectors.toList());

            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("寻车异常: mallID={}, plateNo={}", mallID, plateNo, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 缴费查询
     */
    public APIResponse<ParkFee> getParkFee(Long mallID, String plateNo, String barcode) {
        try {
            GetParkFeeRequest request = new GetParkFeeRequest();
            request.setMallID(mallID);
            request.setPlateNo(plateNo);
            request.setBarcode(barcode);

            ParkFeeModel response = parkClient.getParkFee(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.PARK_FEE_IS_NULL_BY_PLATE_NO);
            }

            ParkFee result = convertToParkFee(response);
            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("缴费查询异常: mallID={}, plateNo={}", mallID, plateNo, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 缴费代扣
     * 一天15万次
     */
    public APIResponse<PayOrder> payOrder(Long mallID, String parkCode, String plateNo,
            String outOrderNo, Integer parkingMinutes, Integer parkingTotalFee, Integer parkingFee,
            Integer paidAmount, Integer carType) {
        try {
            PayOrderRequest request = new PayOrderRequest();
            request.setMallID(mallID);
            request.setParkCode(parkCode);
            request.setPlateNo(decodeUrl(plateNo));
            request.setOutOrderNo(decodeUrl(outOrderNo));
            request.setParkingMinutes(parkingMinutes);
            request.setParkingTotalFee(parkingTotalFee);
            request.setParkingFee(parkingFee);
            request.setPaidAmount(paidAmount);
            request.setCarType(carType != null ? carType : 0);

            PayOrderModel response = parkClient.payOrder(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.WAIT_PAY_ORDER_EXIST, "调用支付服务失败");
            }

            PayOrder result = convertToPayOrder(response);
            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("缴费代扣异常: mallID={}, plateNo={}", mallID, plateNo, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 缴费代扣2.0
     * 一天8万次
     */
    public APIResponse<PayParkFee> payParkFee(Long mallID, String parkCode, String plateNo,
            String outOrderNo, Integer parkingMinutes, Integer parkingTotalFee, Integer parkingFee,
            Integer paidAmount, Integer carType) {
        try {
            PayOrderRequest request = new PayOrderRequest();
            request.setMallID(mallID);
            request.setParkCode(parkCode);
            request.setPlateNo(decodeUrl(plateNo));
            request.setOutOrderNo(decodeUrl(outOrderNo));
            request.setParkingMinutes(parkingMinutes);
            request.setParkingTotalFee(parkingTotalFee);
            request.setParkingFee(parkingFee);
            request.setPaidAmount(paidAmount);
            request.setCarType(carType != null ? carType : 0);

            PayOrderModel response = parkClient.payOrder(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "调用支付服务失败");
            }

            PayParkFee result = convertToPayParkFee(response);
            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("缴费代扣2.0异常: mallID={}, plateNo={}", mallID, plateNo, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 通过车牌获取会员信息
     * 一天2万次
     */
    public APIResponse<MemberInfo> getMemberInfo(Long mallID, String parkCode, String plateNo) {
        try {
            GetMemberInfoRequest request = new GetMemberInfoRequest();
            request.setMallID(mallID);
            request.setParkCode(parkCode);
            request.setPlateNo(decodeUrl(plateNo));

            MemberInfoModel response = parkClient.getMemberInfo(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "获取会员信息失败");
            }

            MemberInfo result = convertToMemberInfo(response);
            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("获取会员信息异常: mallID={}, plateNo={}", mallID, plateNo, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 通过车牌获取会员卡号
     * 一天21万次
     */
    public APIResponse<MemberCardNo> getMemberCardNo(Long mallID, String parkCode, String plateNo) {
        try {
            GetMemberCardNoRequest request = new GetMemberCardNoRequest();
            request.setMallID(mallID);
            request.setParkCode(parkCode);
            request.setPlateNo(decodeUrl(plateNo));

            MemberCardNoModel response = parkClient.getMemberCardNo(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "获取会员卡号失败");
            }

            MemberCardNo result = new MemberCardNo();
            result.setCardNo(response.getCardNo());
            result.setMobile(response.getMobile());
            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("获取会员卡号异常: mallID={}, plateNo={}", mallID, plateNo, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 获取会员权益
     * 一天1000次
     */
    public APIResponse<MemberRight> getMemberRight(Long mallID, String cardNo, String mobile) {
        try {
            GetMemberRightRequest request = new GetMemberRightRequest();
            request.setMallID(mallID);
            request.setCardNo(cardNo);
            request.setMobile(mobile);

            MemberRightModel response = parkClient.getMemberRight(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "获取会员权益失败");
            }

            MemberRight result = convertToMemberRight(response);
            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("获取会员权益异常: mallID={}, cardNo={}", mallID, cardNo, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 核销会员权益
     * 一天200次
     */
    public APIResponse<Void> useMemberRight(Long mallID, String cardNo, String mobile, String rightID) {
        try {
            UseMemberRightRequest request = new UseMemberRightRequest();
            request.setMallID(mallID);
            request.setCardNo(cardNo);
            request.setMobile(mobile);
            request.setRightID(rightID);

            parkClient.useMemberRight(request);

            return ResponseBuilder.success();
        } catch (Exception ex) {
            log.error("核销会员权益异常: mallID={}, rightID={}", mallID, rightID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 获取用户绑定的车牌列表
     */
    public APIResponse<List<String>> getUserBindCarList(Long mallID, String mobile, String mallCardNo) {
        try {
            GetUserBindCarListRequest request = new GetUserBindCarListRequest();
            request.setMallID(mallID);
            request.setMobile(mobile);
            request.setCardNo(mallCardNo);

            List<String> response = parkClient.getUserBindCarList(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "获取绑定车牌列表失败");
            }

            return ResponseBuilder.success(response);
        } catch (Exception ex) {
            log.error("获取用户绑定车牌列表异常: mallID={}, mobile={}", mallID, mobile, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 猫酷方停车场订单详情查询
     * 一天300次
     */
    public APIResponse<OrderQueryModel> orderQuery(Long mallID, String orderTradeNo) {
        try {
            OrderQueryRequest request = new OrderQueryRequest();
            request.setMallID(mallID);
            request.setOrderTradeNo(orderTradeNo);

            OrderQueryModel response = parkClient.orderQuery(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.ORDER_NOT_EXIST, "订单不存在");
            }

            OrderQueryModel result = convertToOrderQueryModel(response);
            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("订单查询异常: mallID={}, orderTradeNo={}", mallID, orderTradeNo, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    // ========== 辅助方法 ==========

    private String decodeUrl(String value) {
        if (StringUtils.isBlank(value)) {
            return value;
        }
        try {
            return URLDecoder.decode(value, StandardCharsets.UTF_8.name());
        } catch (Exception e) {
            return value;
        }
    }

    private CarLocation convertToCarLocation(CarLocationModel model) {
        CarLocation result = new CarLocation();
        result.setParkCode(model.getParkCode());
        result.setParkName(model.getParkName());
        result.setAreaCode(model.getAreaCode());
        result.setAreaName(model.getAreaName());
        result.setSpaceNo(model.getSpaceNo());
        result.setFloor(model.getFloor());
        result.setImageUrl(model.getImageUrl());
        return result;
    }

    private ParkFee convertToParkFee(ParkFeeModel model) {
        ParkFee result = new ParkFee();
        result.setPlateNo(model.getPlateNo());
        result.setInTime(model.getInTime());
        result.setParkingMinutes(model.getParkingMinutes());
        result.setTotalFee(model.getTotalFee());
        result.setPaidFee(model.getPaidFee());
        result.setDiscountFee(model.getDiscountFee());
        result.setNeedPayFee(model.getNeedPayFee());
        return result;
    }

    private PayOrder convertToPayOrder(PayOrderModel model) {
        PayOrder result = new PayOrder();
        result.setOrderNo(model.getOrderNo());
        result.setTradeNo(model.getTradeNo());
        result.setStatus(model.getStatus());
        return result;
    }

    private PayParkFee convertToPayParkFee(PayOrderModel model) {
        PayParkFee result = new PayParkFee();
        result.setOrderNo(model.getOrderNo());
        result.setTradeNo(model.getTradeNo());
        result.setStatus(model.getStatus());
        return result;
    }

    private MemberInfo convertToMemberInfo(MemberInfoModel model) {
        MemberInfo result = new MemberInfo();
        result.setMobile(model.getMobile());
        result.setCardNo(model.getCardNo());
        result.setCardLevel(model.getCardLevel());
        result.setBonus(model.getBonus());
        return result;
    }

    private MemberRight convertToMemberRight(MemberRightModel model) {
        MemberRight result = new MemberRight();
        result.setRightID(model.getRightID());
        result.setRightName(model.getRightName());
        result.setRightType(model.getRightType());
        result.setFreeMinutes(model.getFreeMinutes());
        result.setFreeAmount(model.getFreeAmount());
        result.setUsedCount(model.getUsedCount());
        result.setTotalCount(model.getTotalCount());
        return result;
    }

    private OrderQueryModel convertToOrderQueryModel(OrderQueryModel model) {
        OrderQueryModel result = new OrderQueryModel();
        result.setOrderNo(model.getOrderNo());
        result.setPlateNo(model.getPlateNo());
        result.setInTime(model.getInTime());
        result.setOutTime(model.getOutTime());
        result.setParkingMinutes(model.getParkingMinutes());
        result.setTotalFee(model.getTotalFee());
        result.setPaidFee(model.getPaidFee());
        result.setStatus(model.getStatus());
        return result;
    }

    // ========== 内部模型类 ==========

    @lombok.Data
    public static class CarLocation {
        private String parkCode;
        private String parkName;
        private String areaCode;
        private String areaName;
        private String spaceNo;
        private String floor;
        private String imageUrl;
    }

    @lombok.Data
    public static class ParkFee {
        private String plateNo;
        private String inTime;
        private Integer parkingMinutes;
        private Integer totalFee;
        private Integer paidFee;
        private Integer discountFee;
        private Integer needPayFee;
    }

    @lombok.Data
    public static class PayOrder {
        private String orderNo;
        private String tradeNo;
        private Integer status;
    }

    @lombok.Data
    public static class PayParkFee {
        private String orderNo;
        private String tradeNo;
        private Integer status;
    }

    @lombok.Data
    public static class MemberInfo {
        private String mobile;
        private String cardNo;
        private String cardLevel;
        private Double bonus;
    }

    @lombok.Data
    public static class MemberCardNo {
        private String cardNo;
        private String mobile;
    }

    @lombok.Data
    public static class MemberRight {
        private String rightID;
        private String rightName;
        private Integer rightType;
        private Integer freeMinutes;
        private Integer freeAmount;
        private Integer usedCount;
        private Integer totalCount;
    }
}