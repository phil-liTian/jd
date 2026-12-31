package com.jd.mallcoo.open.api.web.client.tuan;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.tuan.request.GetShopTuanListRequest;
import com.jd.mallcoo.open.api.web.client.tuan.response.TuanListResultModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 团购服务API客户端
 * 对应C#中的 Mc.Tuan.Service.Client.APIClient
 */
@RetrofitClient(baseUrl = "${tuan.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface TuanApi {

    /**
     * 获取商户团购列表
     */
    @POST("Tuan/GetShopTuanList")
    ResultVO<TuanListResultModel> getShopTuanList(@Body GetShopTuanListRequest request);
}