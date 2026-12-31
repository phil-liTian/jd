package com.jd.mallcoo.mp.common.client.hui;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.hui.dto.request.GetCategoryTypeListRequest;
import com.jd.mallcoo.mp.common.client.hui.dto.response.CategoryTypeModel;
import com.jd.mallcoo.mp.common.client.hui.dto.response.HuiResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * Hui服务客户端
 * 对应 .NET: Site_API_Home (https://m.mallcoo.cn/api/hui/)
 */
@RetrofitClient(baseUrl = "${hui.service.url:http://hui-service/}")
@Intercept(handler = TraceInterceptor.class)
public interface HuiClient {

    /**
     * 获取活动分类列表
     */
    @POST("PromotionCategory/GetList")
    HuiResponse<List<CategoryTypeModel>> getCategoryTypeList(@Body GetCategoryTypeListRequest request);
}
