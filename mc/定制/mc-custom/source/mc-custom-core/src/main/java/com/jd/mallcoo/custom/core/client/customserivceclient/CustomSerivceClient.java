package com.jd.mallcoo.custom.core.client.customserivceclient;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.invoice.ResponseModel;
import com.jd.mallcoo.custom.core.client.invoice.dto.OpenInvoiceRequest;
import com.jd.mallcoo.custom.core.client.invoice.dto.OpenInvoiceResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${customv3.service.url:http://customv3.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface CustomSerivceClient {
    @POST("/WuYue/noticeReviewer")
    ResponseModel<Boolean> noticeReviewer();
}
