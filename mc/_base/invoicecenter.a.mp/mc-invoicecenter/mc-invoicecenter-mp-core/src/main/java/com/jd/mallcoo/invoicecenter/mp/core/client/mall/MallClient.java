package com.jd.mallcoo.invoicecenter.mp.core.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.invoicecenter.mp.core.client.mall.dto.BaseResponse;
import com.jd.mallcoo.invoicecenter.mp.core.client.mall.dto.GetMallListRequest;
import com.jd.mallcoo.invoicecenter.mp.core.client.mall.dto.MallInfoModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/16 17:43
 * @desc : 文件描述
 */
@RetrofitClient(baseUrl = "${mall.service.url:http://mall.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface MallClient {

    @POST("Mall/GetMallList")
    BaseResponse<List<MallInfoModel>> GetMallList(@Body GetMallListRequest request);
}
