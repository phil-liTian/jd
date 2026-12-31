package com.jd.mallcoo.cardvoucher.client.uniquecode;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.ConditionalClientOnProperty;
import com.jd.mallcoo.cardvoucher.client.uniquecode.dto.request.*;
import com.jd.mallcoo.cardvoucher.client.uniquecode.dto.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;

import java.util.Map;

/**
 * 唯一码服务客户端
 * 对应C#: Mc.UniqueCode.Client.UniqueCodeAPIClient
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${uniquecode.service.url:http://uniquecode.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@ConditionalClientOnProperty(name = "uniquecode.service.url")
public interface UniqueCodeClient {

    /**
     * 根据ID列表获取唯一码
     * @return 唯一码列表
     */
    @GET("UniqueCode/GetUniqueCodeByIDs")
    ResultVO<Map<Long,String>> getUniqueCodeByIDs(@Query("ucType")int uCodeType, @Query("ids") String ids, @Query("category") String category);

    /**
     * 根据ID获取10位数字码
     * @param ucType 请求参数
     * @param id 请求参数
     * @return 10位数字码
     */
    @GET("UniqueCode/GetNum10ByID")
    ResultVO<GetNum10ByIDResponse> getNum10ByID(@Query("ucType")int ucType, @Query("id") long id);
}