package com.jd.mallcoo.open.api.web.client.park;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import lombok.Data;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 车场服务API客户端
 */
@RetrofitClient(baseUrl = "${park.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface ParkApiClient {

    /**
     * 车辆入场通知
     */
    @POST("park/enter/notify")
    ApiResponse<Void> enterInfoNotify(@Body EnterOrExitRequest request);

    /**
     * 车辆出场通知
     */
    @POST("park/exit/notify")
    ApiResponse<Void> exitInfoNotify(@Body EnterOrExitRequest request);

    /**
     * 寻车
     */
    @POST("park/car/location")
    ApiResponse<List<CarLocationModel>> getCarLocation(@Body CarLocationRequest request);

    /**
     * 查询停车费
     */
    @POST("park/fee/query")
    ApiResponse<ParkFeeModel> getParkFee(@Body GetParkFeeRequest request);

    /**
     * 缴费代扣
     */
    @POST("park/pay/order")
    ApiResponse<PayOrderModel> payOrder(@Body PayOrderRequest request);

    /**
     * 获取会员信息(通过车牌)
     */
    @POST("park/member/info")
    ApiResponse<MemberInfoModel> getMemberInfo(@Body GetMemberInfoRequest request);

    /**
     * 获取会员卡号(通过车牌)
     */
    @POST("park/member/cardno")
    ApiResponse<MemberCardNoModel> getMemberCardNo(@Body GetMemberCardNoRequest request);

    /**
     * 获取会员权益
     */
    @POST("park/member/right")
    ApiResponse<MemberRightModel> getMemberRight(@Body GetMemberRightRequest request);

    /**
     * 核销会员权益
     */
    @POST("park/member/right/use")
    ApiResponse<Void> useMemberRight(@Body UseMemberRightRequest request);

    /**
     * 获取用户绑定车牌列表
     */
    @POST("park/user/bindcar/list")
    ApiResponse<List<String>> getUserBindCarList(@Body GetUserBindCarListRequest request);

    /**
     * 订单查询
     */
    @POST("park/order/query")
    ApiResponse<OrderQueryModel> orderQuery(@Body OrderQueryRequest request);

    /**
     * 获取大悦城会员权益
     */
    @POST("park/dzdiscount/member/right")
    ApiResponse<DzMemberRightModel> getDzMemberRight(@Body GetDzMemberRightRequest request);

    /**
     * 核销大悦城会员权益
     */
    @POST("park/dzdiscount/member/right/use")
    ApiResponse<Void> useDzMemberRight(@Body UseDzMemberRightRequest request);

    // ========== 请求/响应模型 ==========

    @Data
    public static class EnterOrExitRequest {
        private Long mallID;
        private String parkCode;
        private String plateNo;
        private String inTime;
        private String outTime;
        private String tradeID;
        private String inAttr1;
        private String outAttr1;
        private String brand;
    }

    @Data
    public static class CarLocationRequest {
        private Long mallID;
        private String plateNo;
        private Integer pageIndex = 1;
        private Integer pageSize = 20;
    }

    @Data
    public static class CarLocationModel {
        private String parkCode;
        private String parkName;
        private String areaCode;
        private String areaName;
        private String spaceNo;
        private String floor;
        private String imageUrl;
    }

    @Data
    public static class GetParkFeeRequest {
        private Long mallID;
        private String plateNo;
        private String barcode;
    }

    @Data
    public static class ParkFeeModel {
        private String plateNo;
        private String inTime;
        private Integer parkingMinutes;
        private Integer totalFee;
        private Integer paidFee;
        private Integer discountFee;
        private Integer needPayFee;
    }

    @Data
    public static class PayOrderRequest {
        private Long mallID;
        private String parkCode;
        private String plateNo;
        private String outOrderNo;
        private Integer parkingMinutes;
        private Integer parkingTotalFee;
        private Integer parkingFee;
        private Integer paidAmount;
        private Integer carType;
    }

    @Data
    public static class PayOrderModel {
        private String orderNo;
        private String tradeNo;
        private Integer status;
    }

    @Data
    public static class GetMemberInfoRequest {
        private Long mallID;
        private String parkCode;
        private String plateNo;
    }

    @Data
    public static class MemberInfoModel {
        private String mobile;
        private String cardNo;
        private String cardLevel;
        private Double bonus;
    }

    @Data
    public static class GetMemberCardNoRequest {
        private Long mallID;
        private String parkCode;
        private String plateNo;
    }

    @Data
    public static class MemberCardNoModel {
        private String cardNo;
        private String mobile;
    }

    @Data
    public static class GetMemberRightRequest {
        private Long mallID;
        private String cardNo;
        private String mobile;
    }

    @Data
    public static class MemberRightModel {
        private String rightID;
        private String rightName;
        private Integer rightType;
        private Integer freeMinutes;
        private Integer freeAmount;
        private Integer usedCount;
        private Integer totalCount;
    }

    @Data
    public static class UseMemberRightRequest {
        private Long mallID;
        private String cardNo;
        private String mobile;
        private String rightID;
    }

    @Data
    public static class GetUserBindCarListRequest {
        private Long mallID;
        private String mobile;
        private String cardNo;
    }

    @Data
    public static class OrderQueryRequest {
        private Long mallID;
        private String orderTradeNo;
    }

    @Data
    public static class OrderQueryModel {
        private String orderNo;
        private String plateNo;
        private String inTime;
        private String outTime;
        private Integer parkingMinutes;
        private Integer totalFee;
        private Integer paidFee;
        private Integer status;
    }

    @Data
    public static class GetDzMemberRightRequest {
        private Long mallID;
        private String parkCode;
        private String cardNo;
        private String mobile;
        private String plateNo;
    }

    @Data
    public static class DzMemberRightModel {
        private String rightID;
        private Integer rightType;
        private Double rightTime;
        private Double rightAmount;
    }

    @Data
    public static class UseDzMemberRightRequest {
        private Long mallID;
        private String parkCode;
        private String cardNo;
        private String mobile;
        private String rightID;
    }
}