package com.jd.mallcoo.custom.core.client.wechar;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.wechar.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;

@RetrofitClient(baseUrl = "${wechar.service.url:https://api.weixin.qq.com/}" )
public interface WeCharClient {
    @GET("sns/jscode2session")
    WecharCodeJsResponse wecharCodeJs(@Query("appid") String appid,@Query("secret") String secret,@Query("js_code") String js_code,@Query("grant_type") String grant_type);


    @POST("wxa/business/getuserphonenumber")
    PhoneResponse getuserphonenumber(@Query("access_token") String access_token, @Body PhoneRequest code  );


    @GET("cgi-bin/token")
    GetTokenResponse getToken(@Query("grant_type") String grant_type,@Query("appid") String appid,@Query("secret") String secret);


}
