package com.jd.mallcoo.open.contract.proxy.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;
import retrofit2.http.Url;

import java.util.Map;

@RetrofitClient(baseUrl = "http://openApi/")
@Intercept(handler = OpenApiInterceptor.class)
public interface OpenApiService {

    /**
     * @Url 动态url参数，当指定@Url时，baseUrl无效
     */
    @POST
    Map debugOpenApi(@Url String url, @Body Map map);
}
