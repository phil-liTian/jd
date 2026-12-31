package com.jd.mallcoo.custom.core.client.park;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.core.client.park.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${park.service.url:http://park.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientPark {
    @POST("ParkOrder/GetOrderInfo")
    CustomBaseResponse<GetOrderInfoResponse> GetOrderInfo(@Body GetOrderInfoRequest request);

    /**
     * 根据车牌号查询绑定的会员信息
     * @param request
     * @return
     */
    @POST("BindCar/GetUserInfoByPlateNo")
    CustomBaseResponse<GetUserInfoByPlateNoResponse> getUserInfoByPlateNo(@Body GetUserInfoByPlateNoRequest request);
    //
    @POST("park/GetFreeSpaceNumByMallID")
    CustomBaseResponse<List<GetFreeSpaceNumByMallIDResponse>> GetFreeSpaceNumByMallID(@Body GetFreeSpaceNumByMallIDRequest request);

    /**
     * 查询 车牌是否有停车费
     * @param request
     * @return
     */
    @POST("ParkFee/GetParkFeeV2")
    CustomBaseResponse<GetParkFeeV2Response> GetParkFeeV2(@Body GetParkFeeV2Request request);

    /**
     * 根据uid获取绑定的车牌号
     */
    @POST("ParkUser/GetPlateNoByUID")
    CustomBaseResponse<List<PlateNoUserModel>> GetPlateNoByUID(@Body GetPlateNoByUIDRequest request);
    /**
     * 绑定车牌
     * @param request
     * @return
     */
    @POST("BindCar/BindCar")
    CustomBaseResponse  BindCar(@Body BindCarRequest request);
    /**
     * 绑定车牌
     * @param request
     * @return
     */
    @POST("BindCar/UnBindCar")
    CustomBaseResponse  UnBindCar(@Body UnBindCarRequest request);

    /**
     * 获取绑定车牌配置
     * @param request
     * @return
     */
    @POST("/bindcar/GetBindCarConfig")
    CustomBaseResponse<BindCarConfigResponse>  getBindCarConfig(@Body GetBindCarConfigRequest request );

    /**
     * 绑定车牌
     * @param request
     * @return
     */
    @POST("BindCar/BindCarCustomV1")
    CustomBaseResponse  BindCarCustomV1(@Body BindCarRequest request);

    /**
     * 根据商场ID查询车场空余车位列表
     * @param request 请求参数，包含商场ID
     * @return 车场空余车位列表
     */
    @POST("Park/GetParkFreeSpaceListByMallID")
    CustomBaseResponse<List<GetParkFreeSpaceListByMallIDResponse>> getParkFreeSpaceListByMallID(@Body GetParkFreeSpaceListByMallIDRequest request);
}
