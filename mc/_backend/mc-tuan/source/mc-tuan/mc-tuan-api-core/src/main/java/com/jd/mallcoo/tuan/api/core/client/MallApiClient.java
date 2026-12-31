package com.jd.mallcoo.tuan.api.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.api.core.client.dto.MallModel;
import com.jd.mallcoo.tuan.api.core.client.request.GetMallInfoListRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetMallInfoRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetProjectConfigIDRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetShopGrouponIDListRequest;
import com.jd.mallcoo.tuan.api.core.client.response.MallInfoModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${mall.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface MallApiClient {

    @POST("/Mall/GetMallInfo")
    ResultVO<MallInfoModel> getMallInfo(@Body GetMallInfoRequest request);

    @POST("/Mall/GetProjectConfigID")
    ResultVO<Long> getProjectConfigID(@Body GetProjectConfigIDRequest request);
}
