package com.jd.mallcoo.custom.core.client.medal;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.medal.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${medal.service.url:http://medal.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface MedalClient {
    /**
     * 获取勋章列表
     *
     * @param request
     * @return
     */
    @POST("Medal/getMedalList")
    MedalBaseResponse<MedalPager<MedalDTO>> getMedalList(@Body MedalRequest request);

    /**
     * 获取商场用户任务列表
     *
     * @param request
     * @return
     */

    @POST("mission/getUserMissionList")
    MedalBaseResponse<List<UserMissionListResponse>> getUserMissionList(@Body GetUserMissionListRequest request);

    /**
     * 根据用户ID获取用户已经获得的勋章列表
     *
     * @param request
     * @return
     */
    @POST("Medal/getUserMedalListByUserID")
    MedalBaseResponse<List<UserMedalSimpleDto>> getUserMedalListByUserID(@Body UserMedalRequest request);

    /**
     * 查询商场勋章列表
     *
     * @param request
     * @return
     */
    @POST("Medal/getMedalListByMallID")
    MedalBaseResponse<List<getMedalListByMallIDResponse>> getMedalListByMallID(@Body getMedalListByMallIDRequest request);

    /**
     * 根据手机号颁发指定勋章（开放平台调用）
     *
     * @param request
     * @return
     */
    @POST("Medal/grantMedalByMobileForOpen")
    MedalBaseResponse<List<grantMedalByMobileForOpenResponse>> grantMedalByMobileForOpen(@Body grantMedalByMobileForOpenRequest request);

    /**
     * 获取用户勋章详情
     *
     * @param request
     * @return
     */
    @POST("Medal/getUserMedal")
    MedalBaseResponse<GetUserMedalResponse> getUserMedal(@Body GetUserMedalRequest request);
}
