package com.jd.mallcoo.custom.mpcore.client.custom;

import cn.hutool.core.lang.Tuple;
import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.*;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigDto;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallNameRequest;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${custom.api.url: http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
public interface CustomClient {

    @POST("/api/custom/MallExtentionConfig/GetMallExtentionConfig")
    CustomBaseResponse<GetMallExtentionConfigDto> GetMallExtentionConfig(@Body GetMallExtentionConfigRequest request);


    @POST("/api/custom/Mall/GetMallName")
    CustomBaseResponse<String> GetMallName(@Body GetMallNameRequest request);



    /**
     * 获取物品租借列表
     * @param request
     * @return
     */
    @POST("/api/custom/Lease/LeaseItemList")
    CustomBaseResponse<LeaseItemModelResponse> GetLeaseItemList(@Body GetLeaseItemRequest request);



    @POST("/api/custom/MallExtentionConfig/AddMallExtentionConfig")
    CustomBaseResponse AddMallExtentionConfig(@Body AddMallExtentionConfigRequest request);



    /**
     * 编辑事件
     * @param request
     * @return
     */
    @POST("/api/custom/MQEvent/EditEventConfig")
    CustomBaseResponse<Boolean> EditEventConfig(@Body EditEventConfigRequest request);


    /**
     * 事件列表
     * @param request
     * @return
     */
    @POST("/api/custom/MQEvent/SearchAutoEventConfig")
    CustomBaseResponse<SearchAutoEventConfigResponse> SearchAutoEventConfig(@Body SearchAutoEventConfigRequest request);


}
