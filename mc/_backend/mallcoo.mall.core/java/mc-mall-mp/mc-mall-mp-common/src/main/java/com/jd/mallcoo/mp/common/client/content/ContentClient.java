package com.jd.mallcoo.mp.common.client.content;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.content.dto.request.GetCategoryListRequest;
import com.jd.mallcoo.mp.common.client.content.dto.response.GetCategoryListModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 内容服务客户端
 * 对应 C#: Mc.Content.Client.APIClient
 */
@RetrofitClient(baseUrl = "${content.service.url:http://content.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ContentClient {

    /**
     * 获取分类列表
     * @param request 分类列表请求
     * @return 分类列表响应
     */
    @POST("Content/GetCategoryList")
    ClientResponse<GetCategoryListModel> getCategoryList(@Body GetCategoryListRequest request);
}