package com.jd.mallcoo.open.contract.proxy.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.response.SwaggerResponse;
import retrofit2.http.GET;
import retrofit2.http.Url;

@RetrofitClient(baseUrl = "http://swagger/")
public interface SwaggerService {

    /**
     * @Url 动态url参数，当指定@Url时，baseUrl无效
     */
    @GET
    SwaggerResponse getSwaggerApi(@Url String url);
}
