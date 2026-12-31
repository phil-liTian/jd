package com.jd.mallcoo.invoicecenter.api.core.client.op;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.invoicecenter.api.core.client.base.*;
import com.jd.mallcoo.invoicecenter.api.core.client.op.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 11:32
 * @desc : 文件描述
 */
@RetrofitClient(baseUrl = "${op.service.url:http://op.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface OpServiceClient {
    @POST("WX/WXAPI/GetBaseUserInfo")
    BaseWXAPIResponse<GetBaseUserInfoResponse> GetBaseUserInfo(@Body GetBaseUserInfoRequest param);

    /**
     * 支付宝发票抬头查询
     * @param param
     * @return
     */
    @POST("ali/invoice/InvoiceTitleDynamicGet")
    BaseWXAPIResponse<InvoiceTitleDynamicDto> InvoiceTitleDynamicGet(@Body InvoiceTitleDynamicGetRequest param);

    /**
     * 获取微信token
     * @param param
     * @return
     */
    @POST("WX/WXAPI/GetAccessToken")
    BaseWXAPIResponse<String> GetAccessToken(@Body AccessTokenRequest param);

    /**
     * 获取微信卡券jsapi签名等参数值
     * @param param
     * @return
     */
    @POST("WX/WXAPI/GetCardSign")
    BaseWXAPIResponse<CardSignModel> GetCardSign(@Body CardSignPostRequest param);
}
