package com.jd.mallcoo.open.api.web.client.lottery;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.lottery.request.AddUserChanceRequest;
import com.jd.mallcoo.open.api.web.client.lottery.request.GetUserChanceRequest;
import com.jd.mallcoo.open.api.web.client.lottery.request.ReduceUserChanceRequest;
import com.jd.mallcoo.open.api.web.client.lottery.response.GetUserChanceModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 抽奖服务API客户端
 * 对应C#中的 Mc.Lottery.Service.Client.APIClient
 */
@RetrofitClient(baseUrl = "${lottery.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface LotteryApi {

    /**
     * 增加用户抽奖机会
     */
    @POST("Lottery/AddUserChanceV2")
    ResultVO<Void> addUserChance(@Body AddUserChanceRequest request);

    /**
     * 扣减用户抽奖机会
     */
    @POST("Lottery/ReduceUserChance")
    ResultVO<Void> reduceUserChance(@Body ReduceUserChanceRequest request);

    /**
     * 查询用户抽奖机会
     */
    @POST("Lottery/GetUserChance")
    ResultVO<GetUserChanceModel> getUserChance(@Body GetUserChanceRequest request);
}