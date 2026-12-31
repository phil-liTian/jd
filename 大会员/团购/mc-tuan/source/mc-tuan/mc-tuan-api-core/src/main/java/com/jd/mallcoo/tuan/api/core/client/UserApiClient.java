package com.jd.mallcoo.tuan.api.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.api.core.client.request.GetMallInfoRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetUserBatchRequest;
import com.jd.mallcoo.tuan.api.core.client.request.MallCardGetRequest;
import com.jd.mallcoo.tuan.api.core.client.request.UserGetRequest;
import com.jd.mallcoo.tuan.api.core.client.response.MallCardCModel;
import com.jd.mallcoo.tuan.api.core.client.response.MemberCardConfigModel;
import com.jd.mallcoo.tuan.api.core.client.response.UserBatchDicCModel;
import com.jd.mallcoo.tuan.api.core.client.response.UserCModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${userc.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface UserApiClient {

    /**
     * 用户批量查询接口
     */
    @POST("MallCard/GetMallCard")
    ResultVO<MallCardCModel> getMallCard(@Body MallCardGetRequest request);

    /**
     * 查询商场会员卡集合
     */
    @POST("MemberCardConfig/GetMemberCardConfig")
    ResultVO<List<MemberCardConfigModel>> getMemberCardConfig(@Body GetMallInfoRequest request);

    /**
     * Get用户
     */
    @POST("User/GetUser")
    ResultVO<UserCModel> getUser(@Body UserGetRequest request);
}
