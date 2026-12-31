package com.jd.mallcoo.mall.client.api;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mall.client.request.AuditingOrderCountRequest;
import com.jd.mallcoo.mall.client.response.AuditingOrderCountModel;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${tuan.service.url}", poolName = "tuan")
public interface TuanServiceApi {

    @POST("Refund/AdudingOrderCount")
    ResultVO<AuditingOrderCountModel> auditingOrderCount(@Body AuditingOrderCountRequest request);
}
