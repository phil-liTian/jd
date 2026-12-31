package com.jd.mallcoo.custom.mpcore.client.bi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.ChangeResult;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.ChangetagModel;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.ImportEventResponse;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.NTraceIDImportEventRequest;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${bi.service.url: http://dataapi.service.mallcoo.cn/}", retryOnConnectionFailure = false)
@Intercept(handler = TraceInterceptor.class)
public interface BIClient {
    @POST("api/userTag/delete")
    ChangeResult UserTag_Delete(@Body List<ChangetagModel> request);
    @POST("api/userTag/import")
    ChangeResult UserTag_Import(@Body List<ChangetagModel> request);
    @POST("api/ImportEvent")
    ImportEventResponse ImportEvent(@Body NTraceIDImportEventRequest request);
}
