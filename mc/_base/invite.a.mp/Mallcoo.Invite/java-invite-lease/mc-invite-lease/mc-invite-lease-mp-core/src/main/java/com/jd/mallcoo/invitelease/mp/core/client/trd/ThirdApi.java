package com.jd.mallcoo.invitelease.mp.core.client.trd;
import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;
import com.jd.mallcoo.invitelease.mp.core.client.trd.dto.StudentResult;
import com.jd.mallcoo.invitelease.mp.core.client.trd.dto.UpdateStudentParam;

/**
 * 调用其他项目接口示例，可自动映射
 *
 * @author mallcoo
 */
@RetrofitClient(baseUrl = "${3api.baseUrl:http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
public interface ThirdApi {
    @GET("student/get")
    String get(@Query("id") Long id);

    @POST("student/update")
    StudentResult update(@Body UpdateStudentParam param);
}
