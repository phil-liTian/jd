package com.jd.mallcoo.custom.mpcore.client.medal;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.medal.dto.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-04
 */
@RetrofitClient(baseUrl = "${medal.service.url:http://medal.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface MedalClient {

    @POST("Medal/getMedalList")
    ResultVO<MedalPager<MedalDTO>> getMedalList(@Body MedalRequest request);
    /**
     * 查询商场勋章列表
     *
     * @param request
     * @return
     */
    @POST("Medal/getMedalListByMallID")
    ResultVO<List<getMedalListByMallIDResponse>> getMedalListByMallID(@Body getMedalListByMallIDRequest request);

    /**
     * 根据手机号颁发指定勋章（开放平台调用）
     *
     * @param request
     * @return
     */
    @POST("Medal/grantMedalByMobileForOpen")
    ResultVO<List<grantMedalByMobileForOpenResponse>> grantMedalByMobileForOpen(@Body grantMedalByMobileForOpenRequest request);

    /**
     * 根据 手机号/用户ID 移除指定勋章（开放平台调用）
     *
     * @param request
     * @return
     */
    @POST("Medal/delUserMedalForOpen")
    ResultVO<Boolean> delUserMedalForOpen(@Body DelUserMedalForOpenRequest request);

}
