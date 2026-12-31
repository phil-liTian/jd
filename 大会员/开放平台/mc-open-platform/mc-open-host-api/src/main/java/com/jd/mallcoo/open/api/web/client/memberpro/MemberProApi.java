package com.jd.mallcoo.open.api.web.client.memberpro;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.api.web.client.memberpro.request.*;
import com.jd.mallcoo.open.api.web.client.memberpro.response.*;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 付费会员服务API客户端
 */
@RetrofitClient(baseUrl = "${memberpro.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface MemberProApi {

    /**
     * 获取某个用户的付费会员信息
     */
    @POST("MemberPlus/info/v1/GetInfo/ByUID")
    ResultVO<GetInfoByUIDModel> getInfoByUID(@Body GetInfoByUIDRequest request);

    /**
     * 权益发放记录上传
     */
    @POST("Privilege/info/v1/UploadData")
    ResultVO<Void> privilegeRecordUploadData(@Body UploadDataRequest request);

    /**
     * 冻结/解冻 指定的一个付费会员
     */
    @POST("MemberPlus/Operate/v1/Freeze")
    ResultVO<Void> freeze(@Body FreezeRequest request);

    /**
     * 获取指定商场的付费会员相关配置信息
     */
    @POST("MemberPlus/Config/v1/GetConfig/ByMallID")
    ResultVO<GetConfigByMallIDModel> getConfigByMallID(@Body GetConfigByMallIDRequest request);
}