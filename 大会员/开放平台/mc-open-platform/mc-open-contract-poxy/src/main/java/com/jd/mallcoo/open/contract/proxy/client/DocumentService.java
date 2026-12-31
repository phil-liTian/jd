package com.jd.mallcoo.open.contract.proxy.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.request.DocumentRequest;
import com.jd.mallcoo.open.contract.proxy.response.DocumentResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${docs.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface DocumentService {

    /**
     * 向文档中心推送生成的markdown文档
     */
    @POST("/api/docs/docinfos/synchrodoc")
    ResultVO<DocumentResponse> generateDoc(@Body DocumentRequest request);
}
