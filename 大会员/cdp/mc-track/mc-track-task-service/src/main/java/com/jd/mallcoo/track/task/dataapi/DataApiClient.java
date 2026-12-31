package com.jd.mallcoo.track.task.dataapi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 数据接入 API 客户端接口，定义与数据接入服务交互的接口。
 */
@RetrofitClient(baseUrl = "${sdk.dataapi.service.url}")
public interface DataApiClient {

    /**
     * 导入事件
     *
     * @param request 请求参数
     * @return API 响应结果
     */
    @POST("cloud/import/event")
    DataApiResponse importEvent(@Body DataApiRequest request);
}