package com.jd.mallcoo.custom.core.client.discount;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.discount.dto.GetTagsInfoByTGLRequest;
import com.jd.mallcoo.custom.core.client.dto.BaseResponseModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${discount.service.url:http://discount.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface DiscountClient {

    @POST("/Discount/GetTagsInfoByTGL")
    BaseResponseModel<List<String>> GetTagsInfoByTGL(@Body GetTagsInfoByTGLRequest request);
}
