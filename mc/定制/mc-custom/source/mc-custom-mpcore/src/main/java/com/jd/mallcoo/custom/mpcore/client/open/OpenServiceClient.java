package com.jd.mallcoo.custom.mpcore.client.open;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMpAPIResponse;
import com.jd.mallcoo.custom.mpcore.client.open.dto.CouponPutInParam;
import com.jd.mallcoo.custom.mpcore.client.open.dto.CouponPutInResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${open.service.url:http://open.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface OpenServiceClient {

    @POST("Custom/CouponPutIn")
    BaseMpAPIResponse<CouponPutInResponse> customCouponPutIn(@Body CouponPutInParam param);

}
