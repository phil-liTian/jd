package com.jd.mallcoo.custom.mpcore.client.park;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.McBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.park.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-04-11
 */
@RetrofitClient(baseUrl = "${park.service.url:http://park.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ParkClient {

    @POST("ParkUser/GetPlateNoByUID")
    McBaseResponse<List<PlateNoByUIDModel>> GetPlateNoByUID(@Body PlateNoByUIDRequest request);


    /**
     * 绑定车牌
     * @param request
     * @return
     */
    @POST("BindCar/UnBindCar")
    McBaseResponse UnBindCar(@Body UnBindCarRequest request);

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
    @POST("BindCar/BindCar")
    CustomBaseResponse BindCar(@Body BindCarRequest request);

    /**
     * 绑定车牌
     * @param request
     * @return
     */
    @POST("BindCar/BindCarCustomV1")
    CustomBaseResponse BindCarCustomV1(@Body BindCarRequest request);
}
