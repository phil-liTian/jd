package com.jd.mallcoo.mp.common.client.fun;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.fun.dto.request.*;
import com.jd.mallcoo.mp.common.client.fun.dto.response.*;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 娱乐服务客户端
 * 对应 C#: Mallcoo.Fun.Service.Client.APIClient
 */
@RetrofitClient(baseUrl = "${fun.service.url:http://fun.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface FunClient {

    /**
     * 根据ID列表获取抽奖信息
     * @param request 抽奖信息请求
     * @return 抽奖信息列表
     */
    @POST("Lottery/V1/Lottery/GetLotteryInfoByIDList")
    ClientResponse<List<FunInfoModel>> getLotteryInfoByIDList(@Body GetLotteryInfoByIDListRequest request);

    /**
     * 获取抽奖列表
     * @param request 抽奖列表请求
     * @return 抽奖列表
     */
    @POST("Lottery/V1/Lottery/GetLotteryList")
    ClientResponse<LotteryListModel> getLotteryList(@Body GetLotteryListRequest request);
}