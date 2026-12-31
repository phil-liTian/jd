package com.jd.mallcoo.custom.mpcore.client.bi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @author liuxiaoqing45
 * @date 2023-04-07
 */
@RetrofitClient(baseUrl = "${bi.open.api.url: http://biopenapi-service.middleware/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientBI {
    /**
     * 查询会员标签
     * @param request
     * @return
     */
    @POST("Query/GetUserTags")
    UserTagsResponse GetUserTags(@Body UserTagsRequest request);


    /**
     * 查询商场标签
     * @param request
     * @return
     */
    @POST("Query/GetMallTags")
    UserTagResponseModel GetMallTags(@Body UserTagsRequest request);

    /**
     * 事件分析接口
     * @param request
     * @return
     */
    @POST("v2/mall/analysis/behavior")
    BIAnalysisResponseModel AnalysisBehavior(@Body AnalysisBehaviorRequest request);

    /**
     * 属性分析接口
     * @param request
     * @return
     */
    @POST("v2/mall/analysis/attribute")
    BIAnalysisResponseModel AnalysisAttribute(@Body AnalysisAttributeRequest request);
}
