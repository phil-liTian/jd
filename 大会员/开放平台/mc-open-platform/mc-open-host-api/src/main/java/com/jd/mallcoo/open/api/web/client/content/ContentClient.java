package com.jd.mallcoo.open.api.web.client.content;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.content.request.GetSalesDataRequest;
import com.jd.mallcoo.open.api.web.client.content.response.SalesData;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 内容服务客户端
 * 转换自 C# Mc.Content.Service.Client.APIClient
 */
@RetrofitClient(baseUrl = "${content.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface ContentClient {

    /**
     * 按时间获取销售数据
     */
    @POST("Sales/GetSalesDataByTime")
    ResultVO<List<SalesData>> getSalesDataByTime(@Body GetSalesDataRequest request);
}