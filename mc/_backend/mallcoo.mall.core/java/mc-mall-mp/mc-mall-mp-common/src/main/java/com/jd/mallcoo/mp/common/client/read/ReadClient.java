package com.jd.mallcoo.mp.common.client.read;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.read.dto.request.GetLotteryListRequest;
import com.jd.mallcoo.mp.common.client.read.dto.response.LotteryItemModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 读取服务客户端
 * 对应 C#: Mc.Mall.MP.WebSite.Util.ReadApiClient
 */
@RetrofitClient(baseUrl = "${read.service.url:http://read.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ReadClient {

    /**
     * 获取商场抽奖列表
     * @param request 抽奖列表请求
     * @return 抽奖列表
     */
    @POST("Read/GetLotteryList")
    ClientResponse<List<LotteryItemModel>> getLotteryList(@Body GetLotteryListRequest request);
}