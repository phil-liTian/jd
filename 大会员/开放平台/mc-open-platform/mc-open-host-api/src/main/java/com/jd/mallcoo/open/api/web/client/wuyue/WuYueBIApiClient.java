package com.jd.mallcoo.open.api.web.client.wuyue;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import lombok.Data;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.Date;
import java.util.List;

/**
 * 吾悦BI API客户端
 */
@RetrofitClient(baseUrl = "${wuyue-bi.service.url}")
@Intercept(handler = OpenApiSignInterceptor.class)
@Intercept(handler = TraceInterceptor.class)
public interface WuYueBIApiClient {

    /**
     * 推送车场空车位、当日车流量
     */
    @POST("wuyue/bi/traffic")
    ApiResponse<Void> traffic(@Body TrafficRequest request);

    /**
     * 历史车辆进出场明细
     */
    @POST("wuyue/bi/entry-exit")
    ApiResponse<Void> entryAndExit(@Body EntryAndExitRequest request);

    /**
     * 车牌修改
     */
    @POST("wuyue/bi/car-no-correct")
    ApiResponse<Void> carNoCorrect(@Body CarNoCorrectRequest request);

    /**
     * 车辆异常放行记录
     */
    @POST("wuyue/bi/abnormal-release")
    ApiResponse<Void> abnormalRelease(@Body AbnormalReleaseRequest request);

    /**
     * 获取车位信息
     */
    @POST("wuyue/bi/get-traffic")
    ApiResponse<TrafficResult> getTraffic(@Body GetTrafficRequest request);

    // ========== 请求/响应模型 ==========

    @Data
    public static class TrafficRequest {
        private Long mallID;
        private String parkCode;
        private Date date;
        private Integer emptyCount;
        private Integer inCount;
        private Integer outCount;
    }

    @Data
    public static class EntryAndExitRequest {
        private Long mallID;
        private String parkCode;
        private List<EntryAndExitModel> entryAndExits;
    }

    @Data
    public static class EntryAndExitModel {
        private String plateNo;
        private Date entryTime;
        private Date exitTime;
        private Integer stayMinutes;
        private Double fee;
        private Integer payType;
    }

    @Data
    public static class CarNoCorrectRequest {
        private Long mallID;
        private String parkCode;
        private List<CarNoCorrectModel> carNoCorrects;
    }

    @Data
    public static class CarNoCorrectModel {
        private String oldPlateNo;
        private String newPlateNo;
        private Date correctTime;
        private String operator;
    }

    @Data
    public static class AbnormalReleaseRequest {
        private Long mallID;
        private String parkCode;
        private List<AbnormalReleaseModel> abnormalReleases;
    }

    @Data
    public static class AbnormalReleaseModel {
        private String plateNo;
        private Date releaseTime;
        private String reason;
        private String operator;
    }

    @Data
    public static class GetTrafficRequest {
        private Long mallID;
    }

    @Data
    public static class TrafficResult {
        private String supplier;
        private Integer emptyCount;
        private Integer totalCount;
        private Integer inCount;
        private Integer outCount;
    }
}
