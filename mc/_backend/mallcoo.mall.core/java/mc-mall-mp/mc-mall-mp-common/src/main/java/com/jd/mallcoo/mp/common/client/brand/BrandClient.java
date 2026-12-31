package com.jd.mallcoo.mp.common.client.brand;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.brand.dto.request.GetBrandListRequest;
import com.jd.mallcoo.mp.common.client.brand.dto.response.BrandListModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 品牌服务客户端
 * 对应 C#: Mc.Brand.Client.APIClient
 */
@RetrofitClient(baseUrl = "${brand.service.url:http://brand.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface BrandClient {

    /**
     * 获取品牌列表
     * @param request 品牌列表请求
     * @return 品牌列表
     */
    @POST("Brand/GetBrandList")
    ClientResponse<BrandListModel> getBrandList(@Body GetBrandListRequest request);
}