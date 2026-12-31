package com.jd.mallcoo.mp.common.client.lottery;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.lottery.dto.request.GetBasicInfoLotteryRequest;
import com.jd.mallcoo.mp.common.client.lottery.dto.response.BasicInfoLotteryResponse;
import com.jd.mallcoo.mp.common.client.lottery.dto.response.LotteryBasicInfoModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 抽奖服务客户端
 * 对应 C#: Mc.Lottery.Service.Client.APIClient
 */
@RetrofitClient(baseUrl = "${lottery.service.url:http://lottery.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface LotteryClient {

    /**
     * 获取抽奖基本信息
     * @param request 抽奖信息请求
     * @return 抽奖基本信息列表和总数
     */
    @POST("Lottery/GetBasicInfoLottery")
    ClientResponse<BasicInfoLotteryResponse<List<LotteryBasicInfoModel>, Long>> getBasicInfoLottery(@Body GetBasicInfoLotteryRequest request);
}