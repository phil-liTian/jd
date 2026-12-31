package com.jd.mallcoo.open.contract.proxy.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.open.contract.proxy.request.ReactionRequest;
import com.jd.mallcoo.open.contract.proxy.response.ReactionResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;
import retrofit2.http.Url;

/**
 * @author zhangzhiheng19
 */
@RetrofitClient(baseUrl = "http://openApi/", poolName = "reactionService")
@Intercept(handler = OpenApiSignInterceptor.class)
public interface CallbackClient {

    /**
     * 回调接口
     *
     * @param url     第三方地址
     * @param request 请求参数
     * @return 第三方响应结果
     * @Url 动态url参数，当指定@Url时，baseUrl无效
     */
    @POST
    ReactionResponse callback(@Url String url, @Body ReactionRequest request);
}
