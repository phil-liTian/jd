package com.jd.mallcoo.custom.mpcore.client.thirdApi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;
import com.jd.mallcoo.custom.mpcore.client.dto.StudentResult;
import com.jd.mallcoo.custom.mpcore.client.dto.UpdateStudentParam;

/**
 * 调用其他项目接口示例，可自动映射
 *
 * @author mallcoo
 */
@RetrofitClient(baseUrl = "${thirdMallCard.service.url:http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
public interface ThirdApi {
    @GET("student/get")
    String get(@Query("id") Long id);

    @POST("student/update")
    StudentResult update(@Body UpdateStudentParam param);

    @POST("Any/Invoke/V1")
    AnyResponse AnyMallCard(@Body AnyRequest request);
}
