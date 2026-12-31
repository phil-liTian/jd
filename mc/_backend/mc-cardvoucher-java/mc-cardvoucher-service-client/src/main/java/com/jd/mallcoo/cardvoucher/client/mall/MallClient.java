package com.jd.mallcoo.cardvoucher.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.ConditionalClientOnProperty;
import com.jd.mallcoo.cardvoucher.client.mall.dto.request.*;
import com.jd.mallcoo.cardvoucher.client.mall.dto.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 商场信息服务客户端
 * 对应C#: Mc.Mall.Client.APIClient
 *
 * @deprecated 已废弃，改用出向代理客户端。
 */
@Deprecated
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${mall.service.url:http://mall.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@ConditionalClientOnProperty(name = "mall.service.url")
public interface MallClient {

    /**
     * 更新系统功能资源
     * @param request 请求参数
     * @return 更新结果
     */
    @POST("SysFunction/UpdateSysfunctionRes")
    ResultVO<List<Long>> updateSysfunctionRes(@Body UpdateSysfunctionResRequest request);

    /**
     * 根据ID获取店铺信息
     * @param request 请求参数
     * @return 店铺信息
     */
    @POST("Shop/GetShopInfoByID")
    ResultVO<GetShopInfoByIDResponse> getShopInfoByID(@Body GetShopInfoByIDRequest request);

    /**
     * 获取店铺信息
     * @param request 请求参数
     * @return 店铺信息
     */
    @POST("Shop/GetShopInfo")
    ResultVO<GetShopInfoResponse> getShopInfo(@Body GetShopInfoRequest request);

    /**
     * 获取商场信息
     * @param request 请求参数
     * @return 商场信息
     */
    @POST("Mall/GetMallInfo")
    ResultVO<GetMallInfoResponse> getMallInfo(@Body GetMallInfoRequest request);
}