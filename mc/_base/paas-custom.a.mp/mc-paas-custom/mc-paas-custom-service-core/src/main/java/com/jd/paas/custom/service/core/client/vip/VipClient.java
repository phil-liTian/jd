package com.jd.paas.custom.service.core.client.vip;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.service.core.client.user.dto.UserBaseResponse;
import com.jd.paas.custom.service.core.client.vip.dto.GetConfigByMallIDModel;
import com.jd.paas.custom.service.core.client.vip.dto.GetConfigByMallIDRequest;
import com.jd.paas.custom.service.core.client.vip.dto.GetInfoByUIDModel;
import com.jd.paas.custom.service.core.client.vip.dto.GetInfoByUIDRequest;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 15:35
 * @Desc 用户中心客户端
 */
@RetrofitClient(baseUrl = "${vip.service.url:http://vip.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface VipClient {

    /**
     * 查询项目付费会员配置
     */
    @POST("MemberPlus/Config/v1/GetConfig/ByMallID")
    UserBaseResponse<GetConfigByMallIDModel> getConfigByMallID(@Body GetConfigByMallIDRequest request);

    /**
     * 查询用户付费会员信息
     */
    @POST("MemberPlus/info/v1/GetInfo/ByUID")
    UserBaseResponse<GetInfoByUIDModel> getInfoByUID(@Body GetInfoByUIDRequest request);


}
