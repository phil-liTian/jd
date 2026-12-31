package com.jd.mallcoo.tuan.mp.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.mp.core.client.request.BonusPostRequest;
import com.jd.mallcoo.tuan.mp.core.client.request.GetByMallIdRequest;
import com.jd.mallcoo.tuan.mp.core.client.response.BonusPostCModel;
import com.jd.mallcoo.tuan.mp.core.client.response.GetConfigByMallIDModel;
import com.jd.mallcoo.tuan.mp.core.client.response.MemberCardConfigModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${userc.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface UserApiClient {

    /**
     * 更改积分
     */
    @POST("Bonus/ModifyVipBonus")
    ResultVO<BonusPostCModel> modifyVipBonus(@Body BonusPostRequest request);

    /**
     * 查询商场会员卡集合
     */
    @POST("MemberCardConfig/GetMemberCardConfig")
    ResultVO<List<MemberCardConfigModel>> getMemberCardConfig(@Body GetByMallIdRequest request);


}
