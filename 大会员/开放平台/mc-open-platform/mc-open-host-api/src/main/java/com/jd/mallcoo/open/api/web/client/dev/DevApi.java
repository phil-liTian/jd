package com.jd.mallcoo.open.api.web.client.dev;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.dev.request.GetAppListRequest;
import com.jd.mallcoo.open.api.web.client.dev.response.AppInfo;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 开发者服务API客户端
 */
@RetrofitClient(baseUrl = "${dev.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface DevApi {

    /**
     * 获取应用列表
     */
    @POST("dev/app/list")
    ResultVO<List<AppInfo>> getAppList(@Body GetAppListRequest request);
}