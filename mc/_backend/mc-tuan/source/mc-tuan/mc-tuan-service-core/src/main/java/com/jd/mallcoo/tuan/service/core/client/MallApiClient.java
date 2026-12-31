package com.jd.mallcoo.tuan.service.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.service.core.client.dto.MallModel;
import com.jd.mallcoo.tuan.service.core.client.request.GetMallInfoListRequest;
import com.jd.mallcoo.tuan.service.core.client.request.GetMallInfoRequest;
import com.jd.mallcoo.tuan.service.core.client.request.GetShopGrouponIDListRequest;
import com.jd.mallcoo.tuan.service.core.client.response.MallInfoModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${mall.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface MallApiClient {

    @POST("/Mall/GetMallInfo")
    ResultVO<MallInfoModel> getMallInfo(@Body GetMallInfoRequest request);

    @POST("/Mall/GetMallInfoList")
    ResultVO<List<MallModel>> getMallInfoList(@Body GetMallInfoListRequest mallRequest);

    @POST("/ShopExt/GetShopGrouponIDList")
    ResultVO<List<Long>> getShopGrouponIDList(@Body GetShopGrouponIDListRequest request);
}
