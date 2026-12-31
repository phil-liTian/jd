package com.jd.mallcoo.custom.core.client.thirdapi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.custom.core.client.thirdapi.request.*;
import com.jd.mallcoo.custom.core.client.thirdapi.response.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;
import com.jd.mallcoo.custom.core.client.dto.StudentResult;
import com.jd.mallcoo.custom.core.client.dto.UpdateStudentParam;

/**
 * 调用其他项目接口示例，可自动映射
 *
 * @author mallcoo
 */
@RetrofitClient(baseUrl = "${thirdMallCard.service.url:http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface ThirdApi {
    @GET("student/get")
    String get(@Query("id") Long id);

    @POST("student/update")
    StudentResult update(@Body UpdateStudentParam param);

    @POST("Any/Invoke/V1")
    AnyResponse AnyMallCard(@Body AnyRequest request);


    @POST("MallCard/QueryUser/V1")
    AnyObjectResponse<MemberInfoModel> QueryUser(@Body QueryMemberParam request);

    @POST("MallCardBonus/QueryBonusList/V1")
    AnyObjectResponse<GetBonusListModel> QueryBonusListV1(@Body GetBonusListParam request);


    @POST("MallCardBonus/QRCodeBonus/V1")
    AnyObjectResponse<QrCodeBonusModel> QRCodeBonus(@Body QrCodeBonusParam request);

    @POST("MallCard/ReturnConsume")
    AnyObjectResponse<ReturnConsumeModel> ReturnConsume(@Body ReturnConsumeParam request);

    @POST("MallCardBonus/ModifyUserBonus/V2")
    AnyObjectResponse ModifyUserBonusV2(@Body ModifyUserBonusParam request);

}
