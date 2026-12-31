package com.jd.mallcoo.open.api.web.client.incentive;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.incentive.request.GetForRelationRequest;
import com.jd.mallcoo.open.api.web.client.incentive.request.SaveForRelationRequest;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 满赠服务API客户端
 * 对应C#中的 Mc.Incentive.Service.Client.APIClient
 */
@RetrofitClient(baseUrl = "${incentive.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface IncentiveApi {

    /**
     * 保存消费与满赠关系数据
     */
    @POST("Consume/SaveForRelation")
    ResultVO<Void> saveForRelation(@Body SaveForRelationRequest request);

    /**
     * 查询消费数据是否参与过满赠
     */
    @POST("Consume/GetForRelation")
    ResultVO<Boolean> getForRelation(@Body GetForRelationRequest request);
}