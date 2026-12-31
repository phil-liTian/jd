package com.jd.mallcoo.open.contract.proxy.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.open.contract.proxy.request.ReactionRequest;
import com.jd.mallcoo.open.contract.proxy.response.MallCubeReactionResponse;
import com.jd.mallcoo.open.contract.proxy.response.ReactionResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;
import retrofit2.http.Url;

import java.util.Map;

/**
 * @author zhangzhiheng19
 */
@RetrofitClient(baseUrl = "http://openApi/", poolName = "reactionService")
@Intercept(handler = OpenApiSignInterceptor.class)
public interface NotifyClient {

    /**
     * 通知接口
     *
     * @param url     第三方地址
     * @param request 请求参数
     * @return
     * @Url 动态url参数，当指定@Url时，baseUrl无效
     */
    @POST
    ReactionResponse notify(@Url String url, @Body ReactionRequest request);

    @POST
    MallCubeReactionResponse mallcubeNotify(@Url String url, @Body Map request);
}
