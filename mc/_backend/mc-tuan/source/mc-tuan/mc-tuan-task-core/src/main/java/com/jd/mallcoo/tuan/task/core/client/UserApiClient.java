package com.jd.mallcoo.tuan.task.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.task.core.client.request.BonusPostRequest;
import com.jd.mallcoo.tuan.task.core.client.request.MallCardGetRequest;
import com.jd.mallcoo.tuan.task.core.client.response.BonusPostCModel;
import com.jd.mallcoo.tuan.task.core.client.response.MallCardCModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${userc.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface UserApiClient {

    /**
     * 用户批量查询接口
     */
    @POST("MallCard/GetMallCard")
    ResultVO<MallCardCModel> getMallCard(@Body MallCardGetRequest request);

    /**
     * 更改积分
     */
    @POST("Bonus/ModifyVipBonus")
    ResultVO<BonusPostCModel> modifyVipBonus(@Body BonusPostRequest request);
}
