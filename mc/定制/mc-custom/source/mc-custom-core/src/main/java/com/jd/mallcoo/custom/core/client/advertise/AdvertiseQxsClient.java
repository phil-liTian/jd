package com.jd.mallcoo.custom.core.client.advertise;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.advertise.dto.AdvertResponse;
import com.jd.mallcoo.custom.core.client.advertise.dto.AdvertiseRequest;
import com.jd.mallcoo.custom.core.client.advertise.dto.DailyDataResponse;
import com.jd.mallcoo.custom.core.client.advertise.dto.ResponseDTO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @Description 趣实现广告商对接
 * @Author qianbingshun.1
 * @Date 2026/1/6 11:42
 **/
@RetrofitClient(baseUrl = "${advertise.qushixian.url:https://api.yidianlingyi.cn}", retryOnConnectionFailure = true)
@Intercept(handler = TraceInterceptor.class)
public interface AdvertiseQxsClient {

    /**
     * 查询“趣实现”指定日期广告收益数据
     */
    @POST("/adpp/api/open/queryDailyData")
    ResponseDTO<List<DailyDataResponse>> queryDailyData(@Body AdvertiseRequest request);

    /**
     * 查询“趣实现”指定日期媒体广告位列表
     */
    @POST("/adpp/api/open/getAdvert")
    ResponseDTO<List<AdvertResponse>> getAdvert(@Body AdvertiseRequest request);

}
