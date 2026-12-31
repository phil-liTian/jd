package com.jd.mallcoo.custom.core.client.custom;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.custom.core.client.custom.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;
import retrofit2.http.Query;

import java.time.LocalDateTime;
import java.util.List;

@RetrofitClient(baseUrl = "${invoicecenter.service.url: https://m.mallcoo.cn/}", retryOnConnectionFailure = false)
@Retry(maxRetries = 0)
@Intercept(handler = TraceInterceptor.class)
public interface CustomClient {

    @POST("/api/custom/MallExtentionConfig/GetMallExtentionConfig")
    CustomBaseResponse<GetMallExtentionConfigDto> GetMallExtentionConfig(@Body GetMallExtentionConfigRequest request);



    @POST("/api/custom/MallExtentionConfig/AddMallExtentionConfig")
    CustomBaseResponse AddMallExtentionConfig(@Body AddMallExtentionConfigRequest request);


    @POST("/api/custom/TaikooLi/AddMemberTag")
    CustomBaseResponse AddMemberTag(@Body AddMemberTagRequest request);



    @POST("/api/custom/Mall/GetMallName")
    CustomBaseResponse<String> GetMallName(@Body GetMallNameRequest request);


    /**
     * 查询物品租借列表（调用 .NET 项目 LeaseController.LeaseItemsByUID 接口）
     * 该接口为内部服务调用，无需用户 Token 校验，UID 由入参传入
     * @param request 请求参数（MallID / UID / PageIndex / PageSize）
     * @return 物品列表
     */
    @POST("/api/custom/Lease/LeaseItemsByUID")
    CustomBaseResponse<List<LeaseItemModel>> LeaseItemsByUID(@Body LeaseItemsByUIDRequest request);



    //region 前滩报表专用接口
    @POST("/api/custom/Report/TryUpdateQTMonthlyMemberReport")
    CustomBaseResponse<Integer> TryUpdateQTMonthlyMemberReport(@Query("mallId") Long mallId, @Query("date") LocalDateTime date, @Query("isSkipAttribute") Boolean isSkipAttribute);
    //endregion

}
