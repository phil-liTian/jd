package com.jd.mallcoo.mp.common.client.tuan;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.tuan.dto.request.*;
import com.jd.mallcoo.mp.common.client.tuan.dto.response.*;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 团购服务客户端
 * 对应 C#: Mc.Tuan.Service.Client.APIClient
 */
@RetrofitClient(baseUrl = "${tuan.service.url:http://tuan.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface TuanClient {

    /**
     * 获取分类列表
     */
    @POST("Tuan/GetCategorys")
    ResultVO<List<CategoryModel>> getCategorys(@Body GetCategorysRequest request);

    /**
     * 获取团购列表
     */
    @POST("Tuan/GetList")
    ResultVO<TuanListModel> getList(@Body GetTuanListRequest request);

    /**
     * 审核订单计数
     */
    @POST("Refund/AdudingOrderCount")
    ResultVO<AuditingOrderCountModel> auditingOrderCount(@Body AuditingOrderCountRequest request);
}