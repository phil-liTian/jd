package com.jd.mallcoo.custom.core.client.invoice;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.invoice.dto.CreateInvoiceOrderRequest;
import com.jd.mallcoo.custom.core.client.invoice.dto.CreateInvoiceOrderResponse;
import com.jd.mallcoo.custom.core.client.invoice.dto.OpenInvoiceRequest;
import com.jd.mallcoo.custom.core.client.invoice.dto.OpenInvoiceResponse;
import com.jd.mallcoo.custom.core.client.invoice.dto.QueryInvoiceOrderRequest;
import com.jd.mallcoo.custom.core.client.invoice.dto.QueryInvoiceOrderResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;

import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${invoicecenter.service.url:https://m.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface InvoiceClient {

    @POST("/api/invoicecenter/InvoiceOrder/CreateInvoiceOrder")
    ResponseModel<CreateInvoiceOrderResponse> createInvoiceOrder(@Body CreateInvoiceOrderRequest param);

    @POST("/api/invoicecenter/InvoiceOrder/OpenInvoice")
    ResponseModel<OpenInvoiceResponse> openInvoice(@Body OpenInvoiceRequest param);

    
    @POST("/api/invoicecenter/InvoiceOrder/QueryInvoiceOrder")
    ResponseModel<QueryInvoiceOrderResponse> queryInvoiceOrder(@Body QueryInvoiceOrderRequest param);
}
