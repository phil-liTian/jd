package com.jd.mallcoo.mp.common.client.discountcore;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.discountcore.dto.request.*;
import com.jd.mallcoo.mp.common.client.discountcore.dto.response.*;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;

/**
 * 停车优惠核心服务客户端
 * 对应 C#: Mc.Park.DiscountCore.Client.ServiceClient
 */
@RetrofitClient(baseUrl = "${discount.core.service.url:http://discount.core.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface DiscountCoreClient {

    /**
     * 获取优惠设置信息
     * @param request 请求参数
     * @return 优惠设置列表响应
     */
    @retrofit2.http.POST("api/DiscountSetting/GetDSInfo")
    ClientResponse<GetDiscountSettingListResponse> getDSInfo(@Body GetDiscountSettingListRequest request);

    /**
     * 获取优惠设置列表
     * @param request 请求参数
     * @return 优惠设置列表响应
     */
    @retrofit2.http.POST("api/DiscountSetting/GetList")
    ClientResponse<GetDiscountSettingListResponse> getDiscountSettingList(@Body GetDiscountSettingListRequest request);

    /**
     * 设置优惠设置信息
     * @param request 请求参数
     * @return 响应结果
     */
    @retrofit2.http.POST("api/DiscountSetting/SetDSInfo")
    ClientResponse<SetDSInfoResponse> setDSInfo(@Body SetDSInfoRequest request);
}