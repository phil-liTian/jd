package com.jd.mallcoo.sms.center.mp.core.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.sms.center.common.headerContext.CustomHeaderInterceptor;
import com.jd.mallcoo.sms.center.mp.core.client.dto.BaseResponse;
import com.jd.mallcoo.sms.center.mp.core.client.mall.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-11-28
 */
@RetrofitClient(baseUrl = "${mall.service.url:http://mall.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@Intercept(handler = CustomHeaderInterceptor.class)
public interface MallClient {

    /**
     * 获取商户列表
     * @param request
     * @return
     */
    @POST("/Mall/GetAllMallList")
    BaseResponse<List<AllMallListModel>> getAllMallList(@Body GetAllMallListRequest request);

    /**
     * 获取所有商场（按集团分组）
     * @return
     */
    @POST("/Mall/GetAllGroupMallList")
    AllGroupMallModel GetAllGroupMallList(@Body AllGroupMallRequest request);

    /**
     * 获取所有商场（按集团分组）
     * @return
     */
    @POST("/Mall/GetAllMallGroup")
    BaseResponse<List<MallGroupBriefModel>> getAllMallGroup();

}
