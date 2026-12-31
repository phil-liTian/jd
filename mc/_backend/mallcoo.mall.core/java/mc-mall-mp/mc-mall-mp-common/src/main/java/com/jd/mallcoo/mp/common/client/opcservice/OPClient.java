package com.jd.mallcoo.mp.common.client.opcservice;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.opcservice.request.AliRequest;
import com.jd.mallcoo.mp.common.client.opcservice.response.AliResponseModel;
import com.jd.mallcoo.mp.common.client.opcservice.response.AppAuthDTO;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.GetAppAuthListRequest;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * OPClient
 * 对应 C# 客户端: APIClient
 */
@RetrofitClient(baseUrl = "${op.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface OPClient {

    @POST("/ALI/KbMallTrade/TradeInfoSubscribe")
    ResultVO<AliResponseModel> tradeInfoSubscribe(@Body AliRequest request);

    @POST("/ALI/AliApi/GetAppAuthList")
    ResultVO<List<AppAuthDTO>> getAppAuthList(@Body GetAppAuthListRequest request);

}